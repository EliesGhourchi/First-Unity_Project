using UnityEngine;

public class Health : MonoBehaviour
{
    public static int kill =0;
    [SerializeField] private int HPmax = 100;
    [SerializeField] private int Hp;
    public void TakeDamage(int amount)
    {
         if (Hp <= 0)
        {return;}
        Hp-=amount;
        if (Hp <= 0)
        {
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
