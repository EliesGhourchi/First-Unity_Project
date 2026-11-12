using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // ajoute automatiquement un NavMeshAgent s'il n'y en a pas
public class EnemyController : MonoBehaviour
{
    [Header("Target")] [SerializeField] private Transform target; // cible à suivre (le joueur)

    private NavMeshAgent agent; // référence vers le NavMeshAgent du cube

    public void Immobilize()
    {
                    agent.speed=0.5f;
    }
    public void SetTarget(Transform newTarget)
    {
        target=newTarget;
    }
 
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning($"{name} n'est pas posé sur le NavMesh !"); // affiche un avertissement si le cube n'est pas sur la zone bleue
        }
    }

    void Update()
    {
        if (target && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position); //cible le joueur a chaque frame
        }
    }
}
