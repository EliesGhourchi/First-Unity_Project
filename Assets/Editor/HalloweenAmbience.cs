using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Outil d'éditeur (n'existe pas dans le jeu final) : applique une ambiance Halloween de nuit
// à la scène ouverte. Menu : Tools > Ambiance Halloween.
// On peut le relancer sans risque : il ne rajoute pas de lumières là où il y en a déjà.
public static class HalloweenAmbience
{
    private const string LightName = "AmbianceLight";
    private const string Folder = "Assets/model/Halloween";
    private const string FlameName = "AmbianceFlame";
    private static readonly Color Orange = new Color(1f, 0.58f, 0.25f);

    // Début du nom de l'objet -> portée (m), intensité, hauteur de secours (0 = pied, 1 = sommet),
    // warm = les cases orange de la palette brillent aussi (pas pour les citrouilles, sinon tout le fruit brillerait)
    private static readonly (string prefix, float range, float intensity, float height, bool warm)[] LightSources =
    {
        ("lightpost", 9f, 3f, 0.85f, true),
        ("lantern", 4f, 1.5f, 0.6f, true),
        ("fire-basket", 7f, 3f, 0.9f, true),
        ("candle", 3f, 1.2f, 0.9f, true),
        ("pumpkin-carved", 3f, 1.5f, 0.5f, false),
        ("pumpkin-tall-carved", 3f, 1.5f, 0.5f, false),
    };

    [MenuItem("Tools/Ambiance Halloween")]
    public static void Apply()
    {
        ApplySkyFogAmbient();
        ApplyMoonLight();
        int lights = AddPropLights();
        ApplyPostProcessing();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"Ambiance Halloween appliquée : {lights} lumière(s) ajoutée(s). Enregistre la scène avec Ctrl + S.");
    }

    // Ciel de nuit, lumière ambiante froide et brouillard
    private static void ApplySkyFogAmbient()
    {
        const string skyPath = "Assets/Settings/NightSky.mat";
        Material sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
        if (sky == null)
        {
            sky = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(sky, skyPath);
        }
        sky.SetFloat("_SunSize", 0.03f);                                  // petit disque = la lune
        sky.SetFloat("_AtmosphereThickness", 0.35f);
        sky.SetColor("_SkyTint", new Color(0.30f, 0.30f, 0.45f));
        sky.SetColor("_GroundColor", new Color(0.04f, 0.04f, 0.06f));
        sky.SetFloat("_Exposure", 0.35f);                                 // ciel sombre
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;

        // Lumière ambiante en 3 couleurs : ciel / horizon / sol
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.20f, 0.22f, 0.36f);
        RenderSettings.ambientEquatorColor = new Color(0.12f, 0.12f, 0.20f);
        RenderSettings.ambientGroundColor = new Color(0.05f, 0.05f, 0.08f);

        // Brouillard : densité 0.03 -> les objets à ~30 m sont presque noyés
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.09f, 0.10f, 0.16f);
        RenderSettings.fogDensity = 0.03f;
    }

    // La Directional Light devient un clair de lune : bleutée et faible
    private static void ApplyMoonLight()
    {
        foreach (Light light in Object.FindObjectsByType<Light>())
        {
            if (light.type != LightType.Directional)
            {
                continue;
            }
            Undo.RecordObject(light, "Ambiance Halloween");
            Undo.RecordObject(light.transform, "Ambiance Halloween");
            light.color = new Color(0.60f, 0.68f, 0.95f);
            light.intensity = 0.35f;
            light.shadowStrength = 0.6f;
            light.transform.rotation = Quaternion.Euler(35f, -40f, 0f);
            RenderSettings.sun = light;
        }
    }

    // Pour chaque lampadaire, lanterne, bougie, citrouille... :
    //  1. les parties jaunes/orange du modèle (verre, flamme) deviennent lumineuses (matériau émissif),
    //  2. une Point Light orange qui vacille est placée au centre de ces parties.
    private static int AddPropLights()
    {
        Texture2D warmMask = LoadMask("colormap_glow_warm.png");
        Texture2D yellowMask = LoadMask("colormap_glow_yellow.png");
        int count = 0;

        List<Transform> targets = new List<Transform>();
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (TryGetSource(t.name, out _) && !(t.parent != null && TryGetSource(t.parent.name, out _)))
                {
                    targets.Add(t);
                }
            }
        }

        foreach (Transform t in targets)
        {
            TryGetSource(t.name, out var source);
            RemoveOldLights(t);

            List<Vector3> glowPoints = FindGlowPoints(t, source.warm ? warmMask : yellowMask);
            ApplyGlowMaterial(t, source.warm);

            List<Vector3> centers = Cluster(glowPoints, 0.6f);
            if (source.prefix == "candle")
            {
                // Les bougies Kenney n'ont qu'une mèche : on ajoute une flamme sur chaque mèche,
                // et la lumière se place sur les flammes
                List<Vector3> flames = AddFlames(t);
                if (flames.Count > 0)
                {
                    centers = Cluster(flames, 0.6f);
                }
            }
            if (centers.Count == 0 && TryGetBounds(t, out Bounds bounds))
            {
                centers.Add(new Vector3(bounds.center.x, Mathf.Lerp(bounds.min.y, bounds.max.y, source.height), bounds.center.z));
            }
            for (int i = 0; i < centers.Count && i < 4; i++)
            {
                CreateLight(t, centers[i], source.range, source.intensity);
                count++;
            }
        }
        return count;
    }

    private static void CreateLight(Transform parent, Vector3 position, float range, float intensity)
    {
        GameObject go = new GameObject(LightName);
        Undo.RegisterCreatedObjectUndo(go, "Ambiance Halloween");
        go.transform.SetParent(parent, false);
        go.transform.position = position;

        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Orange;
        light.range = range;
        light.intensity = intensity;
        light.shadows = LightShadows.None; // pas d'ombres : beaucoup moins coûteux
        go.AddComponent<LightFlicker>();
    }

    private static void RemoveOldLights(Transform t)
    {
        List<GameObject> old = new List<GameObject>();
        foreach (Transform child in t.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == LightName || child.name == FlameName)
            {
                old.Add(child.gameObject);
            }
        }
        foreach (GameObject go in old)
        {
            Undo.DestroyObjectImmediate(go);
        }
    }

    // Les mèches des bougies Kenney ont une couleur précise dans la palette (brun-orangé).
    // On repère les sommets de cette couleur, on les regroupe (un groupe = une mèche),
    // et on pose une petite flamme lumineuse au-dessus de chaque mèche. Renvoie la position des flammes.
    private static List<Vector3> AddFlames(Transform t)
    {
        List<Vector3> flamePositions = new List<Vector3>();
        if (!TryGetBounds(t, out Bounds b))
        {
            return flamePositions;
        }

        List<Vector3> wickPoints = FindGlowPoints(t, LoadMask("colormap_wick.png"));
        float flameHeight = b.size.y * 0.12f;
        foreach (Vector3 tip in Cluster(wickPoints, b.size.y * 0.25f))
        {
            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(flame.GetComponent<Collider>()); // une flamme ne bloque rien
            Undo.RegisterCreatedObjectUndo(flame, "Ambiance Halloween");
            flame.name = FlameName;
            flame.transform.SetParent(t, true);
            flame.transform.position = tip + Vector3.up * flameHeight * 0.45f;
            SetWorldScale(flame.transform, new Vector3(flameHeight * 0.45f, flameHeight, flameHeight * 0.45f)); // sphère étirée = goutte

            MeshRenderer mr = flame.GetComponent<MeshRenderer>();
            mr.sharedMaterial = GetFlameMaterial();
            mr.shadowCastingMode = ShadowCastingMode.Off;
            flamePositions.Add(flame.transform.position);
        }
        return flamePositions;
    }

    private static void SetWorldScale(Transform t, Vector3 worldScale)
    {
        Vector3 parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(worldScale.x / parent.x, worldScale.y / parent.y, worldScale.z / parent.z);
    }

    private static Material GetFlameMaterial()
    {
        string path = $"{Folder}/Flame_Glow.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", new Color(1f, 0.75f, 0.3f));
        m.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.2f) * 6f); // très lumineux -> bloom
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(m);
        return m;
    }

    // Positions (dans le monde) des sommets du modèle dont la couleur est jaune/orange dans la palette Kenney
    private static List<Vector3> FindGlowPoints(Transform t, Texture2D mask)
    {
        List<Vector3> points = new List<Vector3>();
        if (mask == null)
        {
            return points;
        }
        foreach (MeshFilter mf in t.GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = mf.sharedMesh;
            if (mesh == null)
            {
                continue;
            }
            try
            {
                Vector3[] vertices = mesh.vertices;
                Vector2[] uvs = mesh.uv;
                for (int i = 0; i < vertices.Length && i < uvs.Length; i++)
                {
                    if (mask.GetPixelBilinear(uvs[i].x, uvs[i].y).maxColorComponent > 0.1f)
                    {
                        points.Add(mf.transform.TransformPoint(vertices[i]));
                    }
                }
            }
            catch (System.Exception)
            {
                // maillage illisible : on se rabattra sur la boîte englobante
            }
        }
        return points;
    }

    // Regroupe les points proches (ex. les 2 lanternes d'un lampadaire double = 2 groupes)
    private static List<Vector3> Cluster(List<Vector3> points, float radius)
    {
        List<Vector3> firsts = new List<Vector3>();
        List<Vector3> sums = new List<Vector3>();
        List<int> counts = new List<int>();
        foreach (Vector3 p in points)
        {
            int found = -1;
            for (int g = 0; g < firsts.Count; g++)
            {
                if (Vector3.Distance(firsts[g], p) <= radius)
                {
                    found = g;
                    break;
                }
            }
            if (found < 0)
            {
                firsts.Add(p);
                sums.Add(Vector3.zero);
                counts.Add(0);
                found = firsts.Count - 1;
            }
            sums[found] += p;
            counts[found]++;
        }
        List<Vector3> centers = new List<Vector3>();
        for (int g = 0; g < sums.Count; g++)
        {
            centers.Add(sums[g] / counts[g]);
        }
        return centers;
    }

    // Remplace le matériau par une copie émissive : seules les cases jaunes/orange de la palette brillent
    private static void ApplyGlowMaterial(Transform t, bool warm)
    {
        foreach (Renderer r in t.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = r.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null && !mats[i].name.EndsWith("_Glow"))
                {
                    mats[i] = GetGlowMaterial(mats[i], warm);
                    changed = true;
                }
            }
            if (changed)
            {
                Undo.RecordObject(r, "Ambiance Halloween");
                r.sharedMaterials = mats;
            }
        }
    }

    private static Material GetGlowMaterial(Material source, bool warm)
    {
        string suffix = warm ? "Warm" : "Yellow";
        string path = $"{Folder}/{source.name}_{suffix}_Glow.mat";
        Material glow = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (glow == null)
        {
            glow = new Material(source);
            AssetDatabase.CreateAsset(glow, path);
        }
        glow.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Folder}/Textures/colormap_glow_{(warm ? "warm" : "yellow")}.png"));
        glow.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.55f) * 4f); // couleur HDR (> 1) : déclenche le bloom
        glow.EnableKeyword("_EMISSION");
        glow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(glow);
        return glow;
    }

    // Lit le masque directement depuis le fichier, pour pouvoir lire ses pixels
    private static Texture2D LoadMask(string fileName)
    {
        string path = $"{Folder}/Textures/{fileName}";
        if (!System.IO.File.Exists(path))
        {
            Debug.LogWarning($"Masque introuvable : {path}");
            return null;
        }
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(System.IO.File.ReadAllBytes(path));
        return tex;
    }

    // Post-traitement : bloom (les lumières « bavent »), vignettage, couleurs un peu désaturées
    private static void ApplyPostProcessing()
    {
        foreach (Volume volume in Object.FindObjectsByType<Volume>())
        {
            if (!volume.isGlobal || volume.sharedProfile == null)
            {
                continue;
            }
            VolumeProfile profile = volume.sharedProfile;
            Undo.RecordObject(profile, "Ambiance Halloween");

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(0.9f);
            bloom.intensity.Override(0.8f);

            Vignette vignette = GetOrAdd<Vignette>(profile);
            vignette.intensity.Override(0.35f);
            vignette.smoothness.Override(0.45f);

            ColorAdjustments colors = GetOrAdd<ColorAdjustments>(profile);
            colors.saturation.Override(-15f);

            EditorUtility.SetDirty(profile);
        }

        // Le post-traitement doit aussi être activé sur la caméra
        foreach (Camera cam in Object.FindObjectsByType<Camera>())
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            Undo.RecordObject(data, "Ambiance Halloween");
            data.renderPostProcessing = true;
        }
        AssetDatabase.SaveAssets();
    }

    private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (!profile.TryGet(out T component))
        {
            component = profile.Add<T>(true);
            if (AssetDatabase.Contains(profile))
            {
                AssetDatabase.AddObjectToAsset(component, profile); // sinon l'effet est perdu à la réouverture
            }
        }
        component.active = true;
        return component;
    }

    private static bool TryGetSource(string objectName, out (string prefix, float range, float intensity, float height, bool warm) source)
    {
        foreach (var s in LightSources)
        {
            if (objectName.StartsWith(s.prefix))
            {
                source = s;
                return true;
            }
        }
        source = default;
        return false;
    }

    private static bool TryGetBounds(Transform t, out Bounds bounds)
    {
        bounds = default;
        bool found = false;
        foreach (Renderer r in t.GetComponentsInChildren<Renderer>())
        {
            if (!found)
            {
                bounds = r.bounds;
                found = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }
        return found;
    }
}
