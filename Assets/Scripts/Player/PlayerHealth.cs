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
    public void TakeDamage(int amount)
    {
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
}
