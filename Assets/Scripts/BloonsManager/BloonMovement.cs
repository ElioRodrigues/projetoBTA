using UnityEngine;

public class BloonMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    private Transform[] pathPoints;
    private int currentPointIndex = 0;

    public void SetPath(Transform[] points)
    {
        pathPoints = points;
        currentPointIndex = 0;

        if (pathPoints != null && pathPoints.Length > 0)
        {
            transform.position = pathPoints[0].position;
        }
    }

    private void Start()
    {
        gameObject.tag = "Bloon";
    }

    private void Update()
    {
        if (pathPoints == null || pathPoints.Length == 0)
            return;

        if (currentPointIndex >= pathPoints.Length)
        {
            ReachEnd();
            return;
        }

        Transform target = pathPoints[currentPointIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentPointIndex++;
        }
    }

    private void ReachEnd()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(20); 
            Debug.Log("Balão passou! +20 Dinheiro");
        }
        Destroy(gameObject);
    }
}
