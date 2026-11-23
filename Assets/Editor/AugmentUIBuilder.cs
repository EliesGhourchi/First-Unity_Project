using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Outil d'éditeur (codé avec l'aide de l'IA) : Tools > Créer panneau augments
// Construit dans le Canvas de l'écran un panneau avec 3 cartes cliquables et le relie au script AugmentUI.
public static class AugmentUIBuilder
{
    private static readonly Color PanelColor = new Color(0.03f, 0.02f, 0.06f, 0.82f);
    private static readonly Color CardColor = new Color(0.16f, 0.08f, 0.22f, 1f);
    private static readonly Color CardHover = new Color(0.32f, 0.15f, 0.38f, 1f);
    private static readonly Color Orange = new Color(1f, 0.62f, 0.15f);

    [MenuItem("Tools/Créer panneau augments")]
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
            EditorUtility.DisplayDialog("Augments", "Aucun Canvas d'écran trouvé dans la scène.", "OK");
            return;
        }
        Transform old = canvas.transform.Find("Augments");
        if (old != null)
        {
            Undo.DestroyObjectImmediate(old.gameObject);
        }

        Sprite rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        GameObject root = NewUI("Augments", canvas.transform);
        Stretch(root);
        root.transform.SetAsLastSibling(); // dessiné par-dessus le reste de l'interface
        AugmentUI ui = root.AddComponent<AugmentUI>();

        GameObject panel = NewUI("Panel", root.transform);
        Stretch(panel);
        panel.AddComponent<Image>().color = PanelColor;

        TMP_Text header = NewText("Titre", panel.transform, "Choisis un augment", 56, Orange, FontStyles.Bold);
        RectTransform hr = header.rectTransform;
        hr.anchorMin = new Vector2(0f, 1f);
        hr.anchorMax = new Vector2(1f, 1f);
        hr.pivot = new Vector2(0.5f, 1f);
        hr.anchoredPosition = new Vector2(0f, -90f);
        hr.sizeDelta = new Vector2(0f, 90f);

        GameObject row = NewUI("Cartes", panel.transform);
        RectTransform rr = (RectTransform)row.transform;
        rr.anchorMin = rr.anchorMax = rr.pivot = new Vector2(0.5f, 0.5f);
        rr.sizeDelta = new Vector2(1100f, 420f);
        rr.anchoredPosition = new Vector2(0f, -30f);
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 40f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;

        Button[] buttons = new Button[3];
        TMP_Text[] titles = new TMP_Text[3];
        TMP_Text[] descriptions = new TMP_Text[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject card = NewUI("Carte" + (i + 1), row.transform);
            Image img = card.AddComponent<Image>();
            img.sprite = rounded;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            Button b = card.AddComponent<Button>();
            ColorBlock colors = b.colors;
            colors.normalColor = CardColor;
            colors.highlightedColor = CardHover;
            colors.selectedColor = CardColor;
            colors.pressedColor = Orange;
            b.colors = colors;
            Outline outline = card.AddComponent<Outline>();
            outline.effectColor = Orange;
            outline.effectDistance = new Vector2(3f, -3f);

            TMP_Text t = NewText("Nom", card.transform, "Augment " + (i + 1), 36, Orange, FontStyles.Bold);
            RectTransform tr = t.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.anchoredPosition = new Vector2(0f, -40f);
            tr.sizeDelta = new Vector2(-40f, 110f);

            TMP_Text d = NewText("Description", card.transform, "Description du bonus", 28, new Color(0.92f, 0.9f, 0.95f), FontStyles.Normal);
            RectTransform dr = d.rectTransform;
            dr.anchorMin = new Vector2(0f, 0f);
            dr.anchorMax = new Vector2(1f, 1f);
            dr.offsetMin = new Vector2(30f, 40f);
            dr.offsetMax = new Vector2(-30f, -170f);
            d.alignment = TextAlignmentOptions.Top;

            buttons[i] = b;
            titles[i] = t;
            descriptions[i] = d;
        }

        SerializedObject so = new SerializedObject(ui);
        so.FindProperty("panel").objectReferenceValue = panel;
        for (int i = 0; i < 3; i++)
        {
            so.FindProperty("cards").GetArrayElementAtIndex(i).objectReferenceValue = buttons[i];
            so.FindProperty("titles").GetArrayElementAtIndex(i).objectReferenceValue = titles[i];
            so.FindProperty("descriptions").GetArrayElementAtIndex(i).objectReferenceValue = descriptions[i];
        }
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            SerializedObject ps = new SerializedObject(player);
            so.FindProperty("fire").objectReferenceValue = ps.FindProperty("fire").objectReferenceValue;
            so.FindProperty("ability").objectReferenceValue = ps.FindProperty("ability").objectReferenceValue;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        Undo.RegisterCreatedObjectUndo(root, "Créer panneau augments");
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Panneau d'augments créé dans " + canvas.name + ". Pense à enregistrer la scène (Ctrl + S).");
    }

    private static GameObject NewUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(GameObject go)
    {
        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    private static TMP_Text NewText(string name, Transform parent, string text, float size, Color color, FontStyles style)
    {
        GameObject go = NewUI(name, parent);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false; // le clic doit arriver au bouton, pas au texte
        return t;
    }
}
