using UnityEngine;

public class PathVisualizer : MonoBehaviour
{
    [Header("Configurações de Visualização")]
    [SerializeField] private Color pathColor = Color.yellow;
    [SerializeField] private float sphereSize = 0.2f;

    private void OnDrawGizmos()
    {
        // Se tiver menos de 2 filhos, não tem caminho para desenhar
        if (transform.childCount < 2) return;

        Gizmos.color = pathColor;
        
        // Desenha as linhas entre os filhos (Waypoints)
        for (int i = 0; i < transform.childCount - 1; i++)
        {
            Transform current = transform.GetChild(i);
            Transform next = transform.GetChild(i + 1);

            if (current != null && next != null)
            {
                Gizmos.DrawLine(current.position, next.position);
                Gizmos.DrawSphere(current.position, sphereSize);
            }
        }

        // Desenha o último ponto
        Transform last = transform.GetChild(transform.childCount - 1);
        if (last != null)
        {
            Gizmos.DrawSphere(last.position, sphereSize);
        }
    }
}
