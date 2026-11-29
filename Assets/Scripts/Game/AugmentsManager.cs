using UnityEngine;
using System.Collections.Generic;
public class AugmentsManager : MonoBehaviour
{
    [SerializeField] private AugmentUI augmentUI;
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerHealth altar;
    private int score=0;
    public enum AugmentType { Damage, MoveSpeed, MaxHp, Regen, HealAltar}

    [System.Serializable]
    public class Augment
    {
        public string titre;
        public string description;
        public AugmentType type;
        public float valeur;
    }

    [SerializeField] private Augment[] augments;

    public int GetNextAugmentAt()
    {
        return nextAugmentAt;
    }

    public int GetScore()
    {
        return score;
    }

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

            List<int> sac = new List<int>();
            for (int i = 0; i < augments.Length; i++)
            {
                sac.Add(i);
            }

            for (int i = 0; i < 3; i++)
            {
                int pos = Random.Range(0, sac.Count);
                tirage[i] = sac[pos];
                sac.RemoveAt(pos);
                titres[i] = augments[tirage[i]].titre;
                descriptions[i] = augments[tirage[i]].description;
            }

            augmentUI.Show(titres, descriptions, ChooseAugment);
            killsPerAugment += Mathf.RoundToInt(killsPerAugment * 0.2f);
            nextAugmentAt += killsPerAugment;
            score++;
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
