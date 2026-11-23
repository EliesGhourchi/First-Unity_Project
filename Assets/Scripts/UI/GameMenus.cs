using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menus du jeu (codé avec l'aide de l'IA) : menu de départ, écran de victoire, boutons Rejouer / Menu / Quitter.
// Tant qu'un de ces écrans est affiché : souris libre et tir désactivé (pour pouvoir cliquer les boutons).
// Le jeu, lui, affiche les écrans : PlayerHealth active le GameOverPanel, VictoryManager active le VictoryPanel.
public class GameMenus : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text victoryStats;

    [Header("Désactivées quand un menu est ouvert")]
    [SerializeField] private InputActionReference fire;
    [SerializeField] private InputActionReference ability;

    private static bool skipStartMenu; // "Rejouer" relance directement la partie, sans repasser par le menu
    private bool menuWasOpen;
    private bool statsWritten;

    void Start()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        bool showStart = startPanel != null && !skipStartMenu;
        skipStartMenu = false;
        if (startPanel != null)
        {
            startPanel.SetActive(showStart);
        }
        Time.timeScale = showStart ? 0f : 1f; // le jeu attend le clic sur "Jouer"
    }

    void Update()
    {
        bool open = IsActive(startPanel) || IsActive(victoryPanel) || IsActive(gameOverPanel);
        if (open)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetGameplayInput(false);
            menuWasOpen = true;
        }
        else if (menuWasOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SetGameplayInput(true);
            menuWasOpen = false;
        }

        if (!statsWritten && IsActive(victoryPanel) && victoryStats != null)
        {
            victoryStats.text = "Ennemis éliminés : " + Health.kill;
            statsWritten = true;
        }
    }

    // --- Boutons ---
    public void Play()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        skipStartMenu = true;
        ReloadScene();
    }

    public void BackToMenu()
    {
        skipStartMenu = false;
        ReloadScene();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private static bool IsActive(GameObject panel)
    {
        return panel != null && panel.activeInHierarchy;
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
