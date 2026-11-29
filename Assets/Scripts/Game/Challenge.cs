using UnityEngine;
using TMPro;

public class Challenge : MonoBehaviour
{
    [SerializeField] private TMP_Text affichage;
    [SerializeField] private AugmentsManager augmentsManager;
    private int objectif=3;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health.kill = 0;
    }

    // Update is called once per frame
    void Update()
    {
        affichage.text =  " Next Augment in " + (augmentsManager.GetNextAugmentAt() - Health.kill) + " kills | Score : " + augmentsManager.GetScore()    ;
    }
}
