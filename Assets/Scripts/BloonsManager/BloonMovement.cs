using UnityEngine;

public class BloonMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private int moneyReward = 20;
    [SerializeField] private int scoreReward = 5;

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
            GameManager.Instance.AddMoney(moneyReward);
            GameManager.Instance.AddScore(scoreReward);
            Debug.Log($"Balão passou! +{moneyReward} dinheiro | +{scoreReward} pontos");
        }
        Destroy(gameObject);
    }
}
