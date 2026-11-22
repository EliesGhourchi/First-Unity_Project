using UnityEngine;

// Outil (codé avec l'aide de l'IA) : un chemin = cet objet + ses enfants (les waypoints, dans l'ordre de la Hierarchy).
// Dessine le chemin dans la vue Scene pour voir où passent les ennemis. N'a aucun effet en jeu.
public class Chemin : MonoBehaviour
{
    [SerializeField] private Color couleur = new Color(1f, 0.6f, 0.1f);

    private void OnDrawGizmos()
    {
        Gizmos.color = couleur;
        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 point = transform.GetChild(i).position;
            Gizmos.DrawSphere(point, i == 0 ? 0.8f : 0.4f); // le premier point (apparition) est plus gros
            if (i > 0)
            {
                Gizmos.DrawLine(transform.GetChild(i - 1).position, point);
            }
        }
    }
}
