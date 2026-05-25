using UnityEngine;

public class TowerTargeting : MonoBehaviour
{
    [SerializeField] private float range = 2.5f;
    [SerializeField] private float rotationOffset = 0f; // Ajuste isso se o macaco olhar pro lado errado
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private Transform aimOrigin;
    [SerializeField] private Transform rotateTransform;

    public Transform CurrentTarget { get; private set; }

    private void Awake()
    {
        if (aimOrigin == null)
            aimOrigin = transform;

        if (rotateTransform == null)
        {
            Transform spriteChild = transform.Find("Sprite");
            rotateTransform = spriteChild != null ? spriteChild : transform;
        }
    }

    private void Update()
    {
        UpdateTargetLock();
        RotateTowardsTarget();
    }

    private void RotateTowardsTarget()
    {
        if (CurrentTarget == null) return;

        // Calcula a direção para o alvo
        Vector3 direction = CurrentTarget.position - aimOrigin.position;
        direction.z = 0; // Garante que não haja inclinação 3D

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        // Calcula o ângulo em graus (Atan2 retorna o ângulo em radianos)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Aplica a rotação no eixo Z com o offset necessário
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        rotateTransform.rotation = Quaternion.RotateTowards(
            rotateTransform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void UpdateTargetLock()
    {
        // Mantem o alvo atual travado enquanto ele estiver vivo e dentro do alcance.
        if (IsTargetValid(CurrentTarget))
            return;

        CurrentTarget = FindNearestTargetInRange();
    }

    private bool IsTargetValid(Transform target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(aimOrigin.position, target.position);
        return distance <= range;
    }

    private Transform FindNearestTargetInRange()
    {
        GameObject[] bloons = GameObject.FindGameObjectsWithTag("Bloon");

        Transform nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject bloon in bloons)
        {
            if (bloon == null) continue;

            float distance = Vector2.Distance(aimOrigin.position, bloon.transform.position);

            if (distance <= range && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = bloon.transform;
            }
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = aimOrigin != null ? aimOrigin.position : transform.position;
        Gizmos.DrawWireSphere(center, range);
    }
}
