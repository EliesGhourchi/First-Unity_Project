using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // ajoute automatiquement un NavMeshAgent s'il n'y en a pas
public class EnemyController : MonoBehaviour
{
    [Header("Target")] [SerializeField] private Transform target; // cible à suivre (le joueur)

    private NavMeshAgent agent; // référence vers le NavMeshAgent du cube
    [SerializeField] private int hp = 100;

 
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning($"{name} n'est pas posé sur le NavMesh !"); // affiche un avertissement si le cube n'est pas sur la zone bleue
        }
    }
    public void pd()
    {
        hp-=100;
    }

    void Update()
    {
        if (target && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position); //cible le joueur a chaque frame
        }
        if (0)
        {
            gameObject.transform.GetComponent.translate.destroy=true;
        }
    }
}
