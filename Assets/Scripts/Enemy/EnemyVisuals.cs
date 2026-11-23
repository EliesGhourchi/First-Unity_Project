using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Retours visuels d'un ennemi : animation de marche, flash rouge quand il est touché,
// teinte bleue et animation ralentie quand il est ralenti par la capacité.
public class EnemyVisuals : MonoBehaviour
{
    [Header("Animation")]
    [Tooltip("Clip joué en boucle. Rempli automatiquement avec le clip 'Walk' du modèle quand on ajoute le composant.")]
    [SerializeField] private AnimationClip walkClip;
    [Tooltip("Clip joué en boucle quand l'ennemi attaque (ex. 'attack-melee-right'). Optionnel.")]
    [SerializeField] private AnimationClip attackClip;
    [SerializeField] private float slowedAnimSpeed = 0.3f;

    [Header("Couleurs")]
    [Tooltip("Optionnel : texture appliquée au modèle si son matériau importé est tout blanc.")]
    [SerializeField] private Texture2D baseTexture;
    [SerializeField] private Color hitColor = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Color slowColor = new Color(0.45f, 0.7f, 1f);
    [SerializeField] private float hitFlashDuration = 0.12f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private PlayableGraph graph;
    private AnimationClipPlayable clipPlayable;   // marche
    private AnimationClipPlayable attackPlayable; // attaque
    private AnimationMixerPlayable mixer;         // mélange marche / attaque (poids 0 ou 1)
    private bool attacking;
    private double attackSpeed = 1.0;             // vitesse de l'animation d'attaque pour qu'un coup dure le cooldown
    private bool slowed;
    private float flashTimer;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        block = new MaterialPropertyBlock();
        ApplyColor();
        StartWalkAnimation();
    }

    void Update()
    {
        // Boucle manuelle : on revient au début quand le clip est fini
        LoopClip(clipPlayable, walkClip);
        LoopClip(attackPlayable, attackClip);

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                ApplyColor();
            }
        }
    }

    void OnDestroy()
    {
        if (graph.IsValid())
        {
            graph.Destroy();
        }
    }

    // Appelé par Health quand l'ennemi prend des dégâts
    public void FlashHit()
    {
        flashTimer = hitFlashDuration;
        ApplyColor();
    }

    // Appelé par EnemyController au début et à la fin du ralentissement
    public void SetSlowed(bool value)
    {
        slowed = value;
        double speed = slowed ? slowedAnimSpeed : 1.0;
        if (clipPlayable.IsValid())
        {
            clipPlayable.SetSpeed(speed);
        }
        if (attackPlayable.IsValid())
        {
            attackPlayable.SetSpeed(speed * attackSpeed);
        }
        ApplyColor();
    }

    // À appeler par EnemyController : true quand l'ennemi est à portée et frappe, false quand il repart.
    // attackDuration = temps entre deux coups (le cooldown) : l'animation est accélérée ou ralentie
    // pour qu'un coup dure exactement ce temps. Ex. clip de 0,5 s et cooldown de 1 s -> vitesse 0,5.
    public void SetAttacking(bool value, float attackDuration = 0f)
    {
        if (value == attacking || !mixer.IsValid() || !attackPlayable.IsValid())
        {
            return;
        }
        attacking = value;
        if (attacking)
        {
            attackSpeed = (attackDuration > 0f && attackClip.length > 0f) ? attackClip.length / attackDuration : 1.0;
            attackPlayable.SetSpeed((slowed ? slowedAnimSpeed : 1.0) * attackSpeed);
            attackPlayable.SetTime(0); // le coup recommence depuis le début
        }
        mixer.SetInputWeight(0, attacking ? 0f : 1f);
        mixer.SetInputWeight(1, attacking ? 1f : 0f);
    }

    private static void LoopClip(AnimationClipPlayable playable, AnimationClip clip)
    {
        if (playable.IsValid() && clip != null && clip.length > 0f)
        {
            double time = playable.GetTime();
            if (time >= clip.length)
            {
                playable.SetTime(time % clip.length);
            }
        }
    }

    private void StartWalkAnimation()
    {
        if (walkClip == null)
        {
            return;
        }

        Animator animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            // Le modèle est importé sans Avatar, Unity ne lui a donc pas mis d'Animator : on l'ajoute
            Transform modelRoot = FindModelRoot();
            if (modelRoot == null)
            {
                Debug.LogWarning($"{name} : aucun modèle animable trouvé, pas d'animation.");
                return;
            }
            animator = modelRoot.gameObject.AddComponent<Animator>();
        }

        animator.applyRootMotion = false; // c'est le NavMeshAgent qui déplace l'ennemi, pas l'animation

        graph = PlayableGraph.Create(name + "_Animation");
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        AnimationPlayableOutput output = AnimationPlayableOutput.Create(graph, "Animation", animator);
        clipPlayable = AnimationClipPlayable.Create(graph, walkClip);
        if (attackClip != null)
        {
            // Mixer à 2 entrées : 0 = marche, 1 = attaque. On passe de l'une à l'autre avec les poids.
            attackPlayable = AnimationClipPlayable.Create(graph, attackClip);
            mixer = AnimationMixerPlayable.Create(graph, 2);
            graph.Connect(clipPlayable, 0, mixer, 0);
            graph.Connect(attackPlayable, 0, mixer, 1);
            mixer.SetInputWeight(0, 1f);
            mixer.SetInputWeight(1, 0f);
            output.SetSourcePlayable(mixer);
        }
        else
        {
            output.SetSourcePlayable(clipPlayable);
        }
        graph.Play();
    }

    // Racine du modèle 3D : l'enfant direct de l'ennemi qui contient le maillage.
    // Marche pour un modèle skinné (astronaute) comme pour un modèle en pièces séparées (Kenney).
    private Transform FindModelRoot()
    {
        Renderer mesh = GetComponentInChildren<SkinnedMeshRenderer>(true);
        if (mesh == null)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            {
                if (r.transform != transform) // on ignore le cube invisible de la racine
                {
                    mesh = r;
                    break;
                }
            }
        }
        Transform current = mesh != null ? mesh.transform : null;
        while (current != null && current.parent != transform)
        {
            current = current.parent;
        }
        return current;
    }

    private void ApplyColor()
    {
        Color color = Color.white;
        if (flashTimer > 0f)
        {
            color = hitColor;
        }
        else if (slowed)
        {
            color = slowColor;
        }

        foreach (Renderer r in renderers)
        {
            if (r == null)
            {
                continue;
            }
            r.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            block.SetColor(ColorId, color);
            if (baseTexture != null)
            {
                block.SetTexture(BaseMapId, baseTexture);
                block.SetTexture(MainTexId, baseTexture);
            }
            r.SetPropertyBlock(block);
        }
    }

#if UNITY_EDITOR
    // Appelé par l'éditeur quand on ajoute le composant : remplit le clip de marche tout seul
    void Reset()
    {
        Transform modelRoot = FindModelRoot();
        if (modelRoot == null)
        {
            return;
        }
        GameObject source = UnityEditor.PrefabUtility.GetCorrespondingObjectFromOriginalSource(modelRoot.gameObject);
        string path = source != null ? UnityEditor.AssetDatabase.GetAssetPath(source) : null;
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        foreach (Object asset in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__"))
            {
                string clipName = clip.name.ToLower();
                if (clipName.EndsWith("|walk") || clipName == "walk")
                {
                    walkClip = clip;
                }
                else if (clipName == "attack-melee-right")
                {
                    attackClip = clip;
                }
            }
        }
        string texturePath = System.IO.Path.GetDirectoryName(path).Replace('\\', '/') + "/Atlas.png";
        baseTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
    }
#endif
}
