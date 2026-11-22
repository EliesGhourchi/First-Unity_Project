using UnityEditor;
using UnityEngine;

// Outil d'éditeur (codé avec l'aide de l'IA) pour poser les waypoints vite :
//  - Tools > Nouveau chemin : crée un chemin vide sous l'objet "Chemins"
//  - chemin sélectionné : Shift + clic gauche sur le terrain = ajoute un waypoint à cet endroit (Ctrl+Z pour annuler)
[CustomEditor(typeof(Chemin))]
public class CheminEditor : Editor
{
    [MenuItem("Tools/Nouveau chemin")]
    private static void NouveauChemin()
    {
        GameObject parent = GameObject.Find("Chemins");
        if (parent == null)
        {
            parent = new GameObject("Chemins");
            Undo.RegisterCreatedObjectUndo(parent, "Créer Chemins");
        }
        GameObject chemin = new GameObject("Chemin" + (parent.transform.childCount + 1));
        Undo.RegisterCreatedObjectUndo(chemin, "Nouveau chemin");
        chemin.transform.SetParent(parent.transform, false);
        chemin.AddComponent<Chemin>();
        Selection.activeGameObject = chemin;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("Shift + clic gauche dans la vue Scene : ajoute un waypoint.\n"
            + "Commence au bord de la carte (apparition), finis près de la crypte.\n"
            + "L'ordre des enfants dans la Hierarchy = l'ordre du chemin.", MessageType.Info);
    }

    private void OnSceneGUI()
    {
        Event e = Event.current;
        if (!e.shift)
        {
            return;
        }

        // Tant que Shift est enfoncé, le clic sert à poser un point (et pas à sélectionner un autre objet)
        int id = GUIUtility.GetControlID(FocusType.Passive);
        if (e.type == EventType.Layout)
        {
            HandleUtility.AddDefaultControl(id);
        }

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 5000f))
            {
                Chemin chemin = (Chemin)target;
                GameObject point = new GameObject("Waypoint" + (chemin.transform.childCount + 1));
                Undo.RegisterCreatedObjectUndo(point, "Ajouter waypoint");
                point.transform.SetParent(chemin.transform, true);
                point.transform.position = hit.point;
            }
            e.Use();
        }
    }
}
