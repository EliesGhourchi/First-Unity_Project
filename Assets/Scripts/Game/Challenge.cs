using UnityEngine;
using TMPro;

public class Challenge : MonoBehaviour
{
    [SerializeField] private TMP_Text affichage;
    private int objectif=3;
    private int score=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health.kill = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(Health.kill >= objectif)
        {
            score+=1;
            objectif+=3;
        }
        affichage.text = "Score : " + score + " | Objectif : " + objectif + " | Kills : " + Health.kill + " | Next Augment : " ;
    }
}
