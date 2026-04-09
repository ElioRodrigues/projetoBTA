using UnityEngine;

public class TowerTargeting : MonoBehaviour
{
    [SerializeField] private float range = 2.5f;
    [SerializeField] private float rotationOffset = 0f; // Ajuste isso se o macaco olhar pro lado errado

    public Transform CurrentTarget { get; private set; }

    private void Update()
    {
        FindTarget();
        RotateTowardsTarget();
    }

    private void RotateTowardsTarget()
    {
        if (CurrentTarget == null) return;

        // Calcula a direção para o alvo
        Vector3 direction = CurrentTarget.position - transform.position;
        direction.z = 0; // Garante que não haja inclinação 3D

        // Calcula o ângulo em graus (Atan2 retorna o ângulo em radianos)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Aplica a rotação no eixo Z com o offset necessário
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + rotationOffset));
    }

    private void FindTarget()
    {
        GameObject[] bloons = GameObject.FindGameObjectsWithTag("Bloon");

        Transform nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject bloon in bloons)
        {
            if (bloon == null) continue;

            float distance = Vector2.Distance(transform.position, bloon.transform.position);

            if (distance <= range && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = bloon.transform;
            }
        }

        CurrentTarget = nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
