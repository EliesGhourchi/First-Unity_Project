using UnityEngine;
using System.Collections.Generic;
public class AugmentsManager : MonoBehaviour
{
    [SerializeField] private AugmentUI augmentUI;
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerHealth altar;
    public enum AugmentType { Damage, MoveSpeed, MaxHp, Regen, HealAltar}

    [System.Serializable]
    public class Augment
    {
        public string titre;        // "Damage"
        public string description;  // "+10% attack damage"
        public AugmentType type;    // quel effet appliquer
        public float valeur;        // 10
    }

    [SerializeField] private Augment[] augments;



    [SerializeField] private int killsPerAugment = 5;
    private int nextAugmentAt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextAugmentAt = killsPerAugment;
    }

    // Update is called once per frame
    private int[] tirage = new int[3];
    string[] titres = new string[3];
    string[] descriptions = new string[3];
    void Update()
    {
        if (Health.kill >= nextAugmentAt)
        {
            Time.timeScale = 0;

            // Boucle 1 : le sac contient tous les numéros d'augments : 0, 1, 2, 3, 4
            List<int> sac = new List<int>();
            for (int i = 0; i < augments.Length; i++)
            {
                sac.Add(i);
            }

            // Boucle 2 : on pioche 3 numéros, en les retirant du sac pour ne jamais tomber 2 fois sur le même
            for (int i = 0; i < 3; i++)
            {
                int pos = Random.Range(0, sac.Count);   // une position au hasard dans le sac
                tirage[i] = sac[pos];                   // le numéro d'augment à cette position
                sac.RemoveAt(pos);                      // on le retire du sac
                titres[i] = augments[tirage[i]].titre;
                descriptions[i] = augments[tirage[i]].description;
            }

            augmentUI.Show(titres, descriptions, ChooseAugment);
            killsPerAugment += Mathf.RoundToInt(killsPerAugment * 0.2f);
            nextAugmentAt += killsPerAugment;
        }
    }

    public void ChooseAugment(int index)
    {
        Augment a = augments[tirage[index]];   // l'augment de la carte cliquée
        if (a.type == AugmentType.Damage) player.AddDamage(a.valeur);
        if (a.type == AugmentType.MoveSpeed) player.AddSpeed(a.valeur);
        if (a.type == AugmentType.MaxHp) playerHealth.AddMaxHp(a.valeur);
        if (a.type == AugmentType.Regen) playerHealth.AddRegen(Mathf.RoundToInt(a.valeur));
        if (a.type == AugmentType.HealAltar)altar.Heal(Mathf.RoundToInt(a.valeur));

        Time.timeScale = 1;                     // on reprend le jeu seulement après le choix
    }
}
