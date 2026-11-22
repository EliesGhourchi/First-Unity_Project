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
                attackTimer+=Time.deltaTime;
                if(attackTimer >= attackMeleeCooldown)
                {
                    PlayerHealth player = target.GetComponent<PlayerHealth>();
                    if (target.GetComponent<PlayerHealth>() != null)
                    {
                        
                        player.TakeDamage(attackMeleeDamage);
                        attackTimer =0f;
                    }
                }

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

        if (target && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position); //cible le joueur a chaque frame
        }
    }
}
