using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int HPmax = 100;
    [SerializeField] private int Hp;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Slider hpBar;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private float regenDelay = 4.0f;
    [SerializeField] private int regenAmount = 1;
    private float timeSinceLastHit = 0.0f;
    private float regenTimer = 0.0f;
    public void AddMaxHp(float percent)
    {
        HPmax = Mathf.RoundToInt(HPmax * (1f + percent / 100f));
        hpBar.maxValue = HPmax;
        UpdateHp();
    }
    public void Heal(int value)
    {
        Hp = Mathf.Min(Hp + value, HPmax);
        UpdateHp();
    }
    public void AddRegen(int amount)
    {
        regenAmount+=amount;
    }
        public void TakeDamage(int amount)
    {
        timeSinceLastHit = 0.0f;
        if (Hp <= 0)
        {
            return;
        }
        Hp -= amount;
        UpdateHp();
        if (Hp <= 0)
        {
            HitEffects.Burst(transform.position + Vector3.up, Vector3.up, new Color(1f, 0.55f, 0.1f), 40, 6f, 0.15f); // explosion à la mort
            Debug.Log("Mort");
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
    public void UpdateHp(){
        hpBar.value=Hp;
        if(hpText != null)
        {
            hpText.text=Mathf.Max(Hp, 0) + " / " + HPmax;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hpBar.maxValue = HPmax;
        Hp = HPmax;
        UpdateHp();
    }   
    void Update()
    {
        timeSinceLastHit +=Time.deltaTime;
        if (timeSinceLastHit >= regenDelay && Hp<HPmax && Hp > 0)
        {
            regenTimer+= Time.deltaTime;
            if(regenTimer>= 1.0f)
            {
                Heal(regenAmount);
                regenTimer =0.0f;
            }
        }
    }
}
