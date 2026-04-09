using UnityEngine;
using UnityEngine.InputSystem;

public class BloonsManager : MonoBehaviour
{
    [Header("Prefab do balão")]
    [SerializeField] private GameObject bloonPrefab;

    [Header("Pontos do caminho em ordem")]
    [SerializeField] private Transform[] pathPoints;

    [Header("Controle de spawn")]
    [SerializeField] private float spawnCooldown = 0.5f;
    [SerializeField] private int bloonCost = 10;

    private float lastSpawnTime = -999f;

    private void Update()
    {
        // Só permite spawnar se o round estiver ativo e o jogador apertar Espaço
        if (GameManager.Instance != null && GameManager.Instance.IsRoundActive)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TrySpawnBloon();
            }
        }
    }

    private void TrySpawnBloon()
    {
        if (Time.time < lastSpawnTime + spawnCooldown)
            return;

        // Verifica se tem dinheiro antes de spawnar
        if (GameManager.Instance.SpendMoney(bloonCost))
        {
            SpawnBloon();
            lastSpawnTime = Time.time;
        }
        else
        {
            Debug.Log("Dinheiro insuficiente!");
        }
    }

    public void SpawnBloon()
    {
        if (bloonPrefab == null)
        {
            Debug.LogWarning("Bloon prefab não foi definido.");
            return;
        }

        if (pathPoints == null || pathPoints.Length == 0)
        {
            Debug.LogWarning("PathPoints não foi definido.");
            return;
        }

        GameObject bloonInstance = Instantiate(
            bloonPrefab,
            pathPoints[0].position,
            Quaternion.identity
        );

        BloonMovement movement = bloonInstance.GetComponent<BloonMovement>();

        if (movement == null)
        {
            Debug.LogWarning("O prefab do balão não possui BloonMovement.");
            return;
        }

        movement.SetPath(pathPoints);
    }
}