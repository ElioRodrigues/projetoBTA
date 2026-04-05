using UnityEngine;

public class TowerShooting : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float fireRate = 1f;

    private float nextFireTime;

    private TowerTargeting targeting;

    private void Awake()
    {
        targeting = GetComponent<TowerTargeting>();
    }

    private void Update()
    {
        if (targeting == null || targeting.CurrentTarget == null)
            return;

        if (Time.time >= nextFireTime)
        {
            Shoot(targeting.CurrentTarget);
            nextFireTime = Time.time + (1f / fireRate);
        }
    }

    private void Shoot(Transform target)
    {
        if (projectilePrefab == null || shootPoint == null)
            return;

        GameObject projectileInstance = Instantiate(
            projectilePrefab,
            shootPoint.position,
            Quaternion.identity
        );

        Projectile projectile = projectileInstance.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.SetTarget(target);
        }
    }
}