using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Interface des augments (codée avec l'aide de l'IA) : affiche 3 cartes et prévient le jeu de la carte cliquée.
// Utilisation depuis un autre script :
//     augmentUI.Show(titres, descriptions, MaMethode);
// MaMethode(int index) sera appelée avec 0, 1 ou 2 selon la carte choisie.
// La pause (Time.timeScale) n'est pas gérée ici : c'est au jeu de la mettre et de l'enlever.
public class AugmentUI : MonoBehaviour
{

    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] cards = new Button[3];
    [SerializeField] private TMP_Text[] titles = new TMP_Text[3];
    [SerializeField] private TMP_Text[] descriptions = new TMP_Text[3];

    [Header("Désactivées pendant le choix (sinon cliquer une carte tire aussi)")]
    [SerializeField] private InputActionReference fire;
    [SerializeField] private InputActionReference ability;

    private Action<int> onChoice;

    void Awake()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            int index = i; // copie locale : chaque bouton garde son propre numéro
            cards[i].onClick.AddListener(() => Pick(index));
        }
        panel.SetActive(false);
    }

    public bool IsOpen()
    {
        return panel.activeSelf;
    }

    public void Show(string[] titres, string[] textes, Action<int> callback)
    {
        onChoice = callback;
        for (int i = 0; i < cards.Length; i++)
        {
            bool used = i < titres.Length;
            cards[i].gameObject.SetActive(used);
            if (used)
            {
                titles[i].text = titres[i];
                descriptions[i].text = i < textes.Length ? textes[i] : "";
            }
        }
        panel.SetActive(true);
        SetGameplayInput(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Pick(int index)
    {
        panel.SetActive(false);
        SetGameplayInput(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Action<int> callback = onChoice;
        onChoice = null;
        callback?.Invoke(index);
    }

    private void SetGameplayInput(bool enabled)
    {
        foreach (InputActionReference action in new[] { fire, ability })
        {
            if (action == null)
            {
                continue;
            }
            if (enabled)
            {
                action.action.Enable();
            }
            else
            {
                action.action.Disable();
            }
        }
    }
}
