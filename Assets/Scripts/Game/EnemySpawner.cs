using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private float timer=0;
    private float cooldown = 3;
    public GameObject enemy;
    public Transform Player;
    public Transform SpawnPoint;
    public Transform altar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (Player == null)
        {
            return;
        }
        if (timer >= cooldown)
        {
            GameObject copie = Instantiate(enemy, SpawnPoint.position, Quaternion.identity);
            EnemyController controller = copie.GetComponent<EnemyController>();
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
