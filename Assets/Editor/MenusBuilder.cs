using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Outil d'éditeur (codé avec l'aide de l'IA) : Tools > Créer menus
// Crée le menu de départ et l'écran de victoire dans le Canvas, ajoute Rejouer / Menu au GameOverPanel,
// et relie tous les boutons au script GameMenus. Relancer l'outil recrée les menus (les textes modifiés à la main sont perdus).
public static class MenusBuilder
{
    private static readonly Color Dark = new Color(0.03f, 0.02f, 0.06f, 0.92f);
    private static readonly Color ButtonColor = new Color(0.16f, 0.08f, 0.22f, 1f);
    private static readonly Color ButtonHover = new Color(0.32f, 0.15f, 0.38f, 1f);
    private static readonly Color Orange = new Color(1f, 0.62f, 0.15f);
    private static readonly Color TextColor = new Color(0.92f, 0.9f, 0.95f);

    [MenuItem("Tools/Créer menus")]
    private static void Build()
    {
        Canvas canvas = null;
        foreach (Canvas c in Resources.FindObjectsOfTypeAll<Canvas>())
        {
            if (c.gameObject.scene.IsValid() && c.isRootCanvas && c.renderMode != RenderMode.WorldSpace)
            {
                canvas = c;
                break;
            }
        }
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Menus", "Aucun Canvas d'écran trouvé dans la scène.", "OK");
            return;
        }
        foreach (string old in new[] { "Menus", "StartPanel", "VictoryPanel" })
        {
            Transform t = canvas.transform.Find(old);
            if (t != null)
            {
                Undo.DestroyObjectImmediate(t.gameObject);
            }
        }

        GameObject menusGo = NewUI("Menus", canvas.transform);
        GameMenus menus = menusGo.AddComponent<GameMenus>();

        // --- Menu de départ ---
        GameObject start = Panel("StartPanel", canvas.transform);
        MakeText(start.transform, "Titre", "La Nuit de Dracula", 84, Orange, FontStyles.Bold, new Vector2(0f, 230f), new Vector2(1400f, 120f));
        MakeText(start.transform, "But", "Défends l'autel de la crypte jusqu'à l'arrivée de Dracula, puis abats-le.",
            34, TextColor, FontStyles.Italic, new Vector2(0f, 120f), new Vector2(1300f, 80f));
        MakeText(start.transform, "Commandes",
            "ZQSD : se déplacer     Espace : sauter\nClic gauche : tirer     Clic droit : ralentir un ennemi\nTous les quelques kills : choisis un augment",
            28, TextColor, FontStyles.Normal, new Vector2(0f, 10f), new Vector2(1300f, 140f));
        Button play = MakeButton(start.transform, "Jouer", new Vector2(0f, -140f));
        Button quitStart = MakeButton(start.transform, "Quitter", new Vector2(0f, -240f));

        // --- Écran de victoire ---
        GameObject victory = Panel("VictoryPanel", canvas.transform);
        MakeText(victory.transform, "Titre", "Victoire !", 96, Orange, FontStyles.Bold, new Vector2(0f, 200f), new Vector2(1200f, 130f));
        MakeText(victory.transform, "SousTitre", "Dracula est vaincu, la crypte est sauvée.", 38, TextColor, FontStyles.Italic, new Vector2(0f, 90f), new Vector2(1200f, 70f));
        TMP_Text stats = MakeText(victory.transform, "Stats", "Ennemis éliminés : 0", 32, TextColor, FontStyles.Normal, new Vector2(0f, 20f), new Vector2(1000f, 60f));
        Button replayWin = MakeButton(victory.transform, "Rejouer", new Vector2(0f, -100f));
        Button menuWin = MakeButton(victory.transform, "Menu", new Vector2(0f, -200f));
        victory.SetActive(false);

        // --- Boutons ajoutés au Game Over existant ---
        Transform gameOver = canvas.transform.Find("GameOverPanel");
        Button replayLose = null, menuLose = null;
        if (gameOver != null)
        {
            Transform oldButtons = gameOver.Find("Boutons");
            if (oldButtons != null)
            {
                Undo.DestroyObjectImmediate(oldButtons.gameObject);
            }
            GameObject buttons = NewUI("Boutons", gameOver);
            RectTransform br = (RectTransform)buttons.transform;
            br.anchorMin = br.anchorMax = br.pivot = new Vector2(0.5f, 0.5f);
            br.sizeDelta = Vector2.zero;
            replayLose = MakeButton(buttons.transform, "Rejouer", new Vector2(0f, -120f));
            menuLose = MakeButton(buttons.transform, "Menu", new Vector2(0f, -220f));
        }

        // Ordre d'affichage : le menu de départ par-dessus tout
        victory.transform.SetAsLastSibling();
        start.transform.SetAsLastSibling();

        // --- Liens boutons -> GameMenus ---
        Link(play, menus.Play);
        Link(quitStart, menus.Quit);
        Link(replayWin, menus.Restart);
        Link(menuWin, menus.BackToMenu);
        if (replayLose != null) Link(replayLose, menus.Restart);
        if (menuLose != null) Link(menuLose, menus.BackToMenu);

        SerializedObject so = new SerializedObject(menus);
        so.FindProperty("startPanel").objectReferenceValue = start;
        so.FindProperty("victoryPanel").objectReferenceValue = victory;
        so.FindProperty("gameOverPanel").objectReferenceValue = gameOver != null ? gameOver.gameObject : null;
        so.FindProperty("victoryStats").objectReferenceValue = stats;
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            SerializedObject ps = new SerializedObject(player);
            so.FindProperty("fire").objectReferenceValue = ps.FindProperty("fire").objectReferenceValue;
            so.FindProperty("ability").objectReferenceValue = ps.FindProperty("ability").objectReferenceValue;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        Undo.RegisterCreatedObjectUndo(menusGo, "Créer menus");
        Undo.RegisterCreatedObjectUndo(start, "Créer menus");
        Undo.RegisterCreatedObjectUndo(victory, "Créer menus");
        Selection.activeGameObject = victory;
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("Menus créés. Glisse 'VictoryPanel' dans la case Victory Panel du VictoryManager, puis Ctrl + S."
            + (gameOver == null ? " (GameOverPanel introuvable : pas de boutons ajoutés au Game Over)" : ""));
    }

    private static void Link(Button button, UnityAction action)
    {
        UnityEventTools.AddPersistentListener(button.onClick, action);
    }

    private static GameObject NewUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go;
    }

    private static GameObject Panel(string name, Transform parent)
    {
        GameObject go = NewUI(name, parent);
        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        go.AddComponent<Image>().color = Dark; // bloque aussi les clics vers le jeu derrière
        return go;
    }

    private static TMP_Text MakeText(Transform parent, string name, string text, float size, Color color, FontStyles style, Vector2 pos, Vector2 boxSize)
    {
        GameObject go = NewUI(name, parent);
        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = boxSize;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 pos)
    {
        GameObject go = NewUI("Bouton" + label, parent);
        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(360f, 80f);
        Image img = go.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        Button b = go.AddComponent<Button>();
        ColorBlock colors = b.colors;
        colors.normalColor = ButtonColor;
        colors.highlightedColor = ButtonHover;
        colors.selectedColor = ButtonColor;
        colors.pressedColor = Orange;
        b.colors = colors;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = Orange;
        outline.effectDistance = new Vector2(2f, -2f);
        MakeText(go.transform, "Texte", label, 38, Orange, FontStyles.Bold, Vector2.zero, new Vector2(340f, 70f));
        return b;
    }
}
