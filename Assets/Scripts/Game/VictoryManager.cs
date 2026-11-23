using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    [SerializeField] float bossTime = 10f;
    [SerializeField] EnemySpawner spawner;
    [SerializeField] GameObject draculaPrefab;
    private float timer;
    private GameObject boss;
    private bool bossSpawned;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (!bossSpawned && timer >= bossTime)
        {
            boss = spawner.Spawn(draculaPrefab);
            bossSpawned = true;
        }
        if(bossSpawned && boss == null)
        {
            Debug.Log("Victoire !");
            Time.timeScale = 0;
            enabled = false;
        }
    }
}
