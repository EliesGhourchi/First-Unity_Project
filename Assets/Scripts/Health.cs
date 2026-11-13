using UnityEngine;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    public static int kill = 0;
    [SerializeField] private int HPmax = 100;
    [SerializeField] private int Hp;
    [SerializeField] private Slider hpBar;
    public void UpdateHp(){
        hpBar.value=Hp;
    }
    public void TakeDamage(int amount)
    {
        if (Hp <= 0)
        {
            return;
        }
        Hp -= amount;
        UpdateHp();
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
        hpBar.maxValue=HPmax;
        Hp = HPmax;
        UpdateHp();

    }

}
