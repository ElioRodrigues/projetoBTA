using UnityEngine;

public class TowerTargeting : MonoBehaviour
{
    [SerializeField] private float range = 2.5f;

    public Transform CurrentTarget { get; private set; }

    private void Update()
    {
        FindTarget();
    }

    private void FindTarget()
    {
        GameObject[] bloons = GameObject.FindGameObjectsWithTag("Bloon");

        Transform nearest = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject bloon in bloons)
        {
            float distance = Vector3.Distance(transform.position, bloon.transform.position);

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