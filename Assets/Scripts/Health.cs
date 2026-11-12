using UnityEngine;

public class Health : MonoBehaviour
{
    public static int kill = 0;
    [SerializeField] private int HPmax = 100;
    [SerializeField] private int Hp;
    public void TakeDamage(int amount)
    {
        if (Hp <= 0)
        {
            return;
        }
        Hp -= amount;
        if (TryGetComponent(out EnemyVisuals visuals))
        {
            visuals.FlashHit(); // flash rouge
        }
        if (Hp <= 0)
        {
            HitEffects.Burst(transform.position + Vector3.up, Vector3.up, new Color(1f, 0.55f, 0.1f), 40, 6f, 0.15f); // explosion à la mort
            Destroy(gameObject);
            kill++;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hp = HPmax;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
