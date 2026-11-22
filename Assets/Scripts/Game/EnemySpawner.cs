using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private float timer=0;
    private float cooldown = 3;
    public GameObject enemy;
    public Transform Player;
    public Transform SpawnPoint;
    public Transform altar;

    // --- Chemins : partie codée avec l'aide de l'IA ---
    // Objet parent "Chemins" : chaque enfant est un chemin, et les enfants d'un chemin sont ses waypoints dans l'ordre.
    // Si vide, l'ennemi apparaît sur SpawnPoint et va tout droit vers sa cible.
    public Transform chemins;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (Player == null && altar == null)
        {
            return;
        }
        if (timer >= cooldown)
        {
            Vector3 spawnPosition = SpawnPoint != null ? SpawnPoint.position : transform.position;
            Transform[] waypoints = null;
            if (chemins != null && chemins.childCount > 0)
            {
                // On tire un chemin au hasard (avec des entiers, le max est exclu : 0 à childCount-1)
                Transform chemin = chemins.GetChild(Random.Range(0, chemins.childCount));
                waypoints = new Transform[chemin.childCount];
                for (int i = 0; i < chemin.childCount; i++)
                {
                    waypoints[i] = chemin.GetChild(i);
                }
                if (waypoints.Length > 0)
                {
                    spawnPosition = waypoints[0].position; // l'ennemi apparaît au début du chemin
                }
            }

            GameObject copie = Instantiate(enemy, spawnPosition, Quaternion.identity);
            EnemyController controller = copie.GetComponent<EnemyController>();
            controller.SetWaypoints(waypoints);
            if (controller.TargetsAltar())
            {
                controller.SetTarget(altar);
            }
            else
            {
                controller.SetTarget(Player);
            }

            timer = 0;
        }

    }
}
