using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Outil d'éditeur (codé avec l'aide de l'IA) : Tools > Créer prefab Dracula
// Copie le prefab Zombie, remplace son modèle par character-vampire, lui remet des hitbox
// et règle ses stats de boss. À relancer si on modifie le Zombie : le Dracula est recréé.
public static class DraculaBuilder
{
    private const string ZombiePath = "Assets/Prefabs/Zombie.prefab";
    private const string DraculaPath = "Assets/Prefabs/Dracula.prefab";
    private const string VampireModel = "Assets/model/Halloween/character-vampire.fbx";

    // Stats du boss (modifiables ensuite dans le prefab)
    private const int BossHp = 600;
    private const int BossDamage = 30;
    private const float BossSpeed = 3f;
    private const float BossScale = 1.6f;

    [MenuItem("Tools/Créer prefab Dracula")]
    private static void Build()
    {
        GameObject vampire = AssetDatabase.LoadAssetAtPath<GameObject>(VampireModel);
        if (vampire == null || AssetDatabase.LoadAssetAtPath<GameObject>(ZombiePath) == null)
        {
            EditorUtility.DisplayDialog("Dracula", "Il faut " + ZombiePath + " et " + VampireModel, "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<GameObject>(DraculaPath) != null)
        {
            AssetDatabase.DeleteAsset(DraculaPath);
        }
        AssetDatabase.CopyAsset(ZombiePath, DraculaPath);

        GameObject root = PrefabUtility.LoadPrefabContents(DraculaPath);
        try
        {
            root.name = "Dracula";

            // 1. Retrouver le modèle du zombie (le prefab imbriqué character-zombie)
            Transform zombieModel = null;
            foreach (Transform child in root.transform)
            {
                GameObject source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(child.gameObject);
                string path = source != null ? AssetDatabase.GetAssetPath(source) : "";
                if (path.EndsWith(".fbx"))
                {
                    zombieModel = child;
                    break;
                }
            }

            // Multiplicateurs de dégâts du zombie, par nom de pièce (tête x2, etc.)
            Dictionary<string, float> multipliers = new Dictionary<string, float>();
            if (zombieModel != null)
            {
                foreach (Hitbox h in zombieModel.GetComponentsInChildren<Hitbox>(true))
                {
                    multipliers[h.gameObject.name] = new SerializedObject(h).FindProperty("damageMultiplier").floatValue;
                }
            }

            // 2. Poser le modèle vampire à la même place
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(vampire, root.transform);
            if (zombieModel != null)
            {
                model.transform.localPosition = zombieModel.localPosition;
                model.transform.localRotation = zombieModel.localRotation;
                model.transform.localScale = zombieModel.localScale;
                model.transform.SetSiblingIndex(zombieModel.GetSiblingIndex());
                Object.DestroyImmediate(zombieModel.gameObject);
            }

            // 3. Une Box Collider + Hitbox sur chaque pièce du modèle (pour que le tir le touche)
            foreach (MeshFilter part in model.GetComponentsInChildren<MeshFilter>(true))
            {
                GameObject go = part.gameObject;
                if (go.GetComponent<Collider>() == null)
                {
                    go.AddComponent<BoxCollider>(); // Unity l'ajuste à la taille de la pièce
                }
                Hitbox hitbox = go.GetComponent<Hitbox>();
                if (hitbox == null)
                {
                    hitbox = go.AddComponent<Hitbox>();
                }
                float m = multipliers.TryGetValue(go.name, out float found) ? found : (go.name.ToLower().Contains("head") ? 2f : 1f);
                SerializedObject hs = new SerializedObject(hitbox);
                hs.FindProperty("damageMultiplier").floatValue = m;
                hs.ApplyModifiedPropertiesWithoutUndo();
            }

            // 4. Animations du vampire
            AnimationClip walk = null, attack = null;
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(VampireModel))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    string n = clip.name.ToLower();
                    if (n == "walk" || n.EndsWith("|walk")) walk = clip;
                    if (n == "attack-melee-right") attack = clip;
                }
            }
            EnemyVisuals visuals = root.GetComponent<EnemyVisuals>();
            if (visuals != null)
            {
                SerializedObject vs = new SerializedObject(visuals);
                if (walk != null) vs.FindProperty("walkClip").objectReferenceValue = walk;
                if (attack != null) vs.FindProperty("attackClip").objectReferenceValue = attack;
                vs.ApplyModifiedPropertiesWithoutUndo();
            }

            // 5. Stats de boss
            Health health = root.GetComponent<Health>();
            if (health != null)
            {
                SerializedObject s = new SerializedObject(health);
                s.FindProperty("HPmax").intValue = BossHp;
                s.ApplyModifiedPropertiesWithoutUndo();
            }
            EnemyController controller = root.GetComponent<EnemyController>();
            if (controller != null)
            {
                SerializedObject s = new SerializedObject(controller);
                s.FindProperty("attackMeleeDamage").intValue = BossDamage;
                s.FindProperty("targetsAltar").boolValue = false; // Dracula vient pour le joueur
                s.ApplyModifiedPropertiesWithoutUndo();
            }
            NavMeshAgent agent = root.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.speed = BossSpeed;
            }
            root.transform.localScale = Vector3.one * BossScale;

            // 6. Une lumière rouge qui le suit, pour qu'on le repère de loin
            GameObject glow = new GameObject("AuraRouge");
            glow.transform.SetParent(root.transform, false);
            glow.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            Light light = glow.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.1f, 0.05f);
            light.range = 6f;
            light.intensity = 3f;
            light.shadows = LightShadows.None;

            PrefabUtility.SaveAsPrefabAsset(root, DraculaPath);
            Debug.Log("Prefab Dracula créé : " + DraculaPath + " (" + BossHp + " PV). Glisse-le dans la case Dracula Prefab du VictoryManager.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(DraculaPath);
    }
}
