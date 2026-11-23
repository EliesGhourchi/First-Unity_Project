using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // ajoute automatiquement un NavMeshAgent s'il n'y en a pas
public class EnemyController : MonoBehaviour
{
    [Header("Target")] [SerializeField] private Transform target; // cible à suivre (le joueur)

    [Header("Ralentissement")]
    [SerializeField] private float slowSpeed = 0.5f;    // vitesse pendant le ralentissement
    [SerializeField] private float slowDuration = 3f;   // durée du ralentissement en secondes
    [Header("Attaque")]
    [SerializeField] private float attackRangeMelee = 2f;
    [SerializeField] private int attackMeleeDamage = 15;
    [SerializeField] private float attackMeleeCooldown = 1;
    [SerializeField] private bool targetsAltar;
    private float attackTimer=0;

    // --- Chemin (waypoints) : partie codée avec l'aide de l'IA ---
    [Header("Chemin")]
    [SerializeField] private float waypointReachDistance = 1.5f; // distance à partir de laquelle un point est considéré comme atteint
    private Transform[] waypoints;   // points du chemin à suivre, dans l'ordre (donnés par le spawner)
    private int waypointIndex = 0;   // numéro du prochain point à atteindre
    private NavMeshAgent agent; // référence vers le NavMeshAgent du cube
    private EnemyVisuals visuals;
    private float normalSpeed;
    private float slowTimer = 0f;

    public bool TargetsAltar()
    {
        return targetsAltar;
    }
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        normalSpeed = agent.speed;
        TryGetComponent(out visuals);
    }

    public void Immobilize()
    {
        agent.speed = slowSpeed;
        slowTimer = slowDuration; // un nouveau clic droit relance la durée
        if (visuals != null)
        {
            visuals.SetSlowed(true);
        }
    }
    public void SetTarget(Transform newTarget)
    {
        target=newTarget;
    }

    // Donne à l'ennemi le chemin à suivre avant d'aller vers sa cible (null = pas de chemin)
    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
        waypointIndex = 0;
    }
 
    void Start()
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning($"{name} n'est pas posé sur le NavMesh !"); // affiche un avertissement si le cube n'est pas sur la zone bleue
        }
    }

    void Update()
    {
        if (target != null)
        {
            if(Vector3.Distance(transform.position,target.position) <= attackRangeMelee)
            {
                agent.isStopped=true;
                if(visuals!=null){visuals.SetAttacking(true,attackMeleeCooldown);}
                attackTimer+=Time.deltaTime;
                if(attackTimer >= attackMeleeCooldown)
                {
                    PlayerHealth player = target.GetComponent<PlayerHealth>();
                    if (player != null)
                    {
                        
                        player.TakeDamage(attackMeleeDamage);
                        attackTimer =0f;
                    }
                }

            }
            else
            {
                attackTimer = 0f;
                agent.isStopped=false;
                if(visuals!=null){visuals.SetAttacking(false,attackMeleeCooldown);}
            }
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                agent.speed = normalSpeed; // fin du ralentissement
                if (visuals != null)
                {
                    visuals.SetSlowed(false);
                }
            }
        }

        if (!agent.isOnNavMesh)
        {
            return;
        }

        // Tant qu'il reste des points sur le chemin, on va au prochain point
        if (waypoints != null && waypointIndex < waypoints.Length)
        {
            Transform next = waypoints[waypointIndex];
            agent.SetDestination(next.position);

            // Distance à plat (sans la hauteur) : un point posé un peu au-dessus du sol compte quand même
            Vector3 diff = next.position - transform.position;
            diff.y = 0f;
            if (diff.magnitude <= waypointReachDistance)
            {
                waypointIndex++; // point atteint : on passe au suivant
            }
        }
        else if (target)
        {
            agent.SetDestination(target.position); //cible le joueur a chaque frame
        }
    }
}
