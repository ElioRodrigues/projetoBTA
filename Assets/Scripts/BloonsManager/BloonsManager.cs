using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[System.Serializable]
public class BloonSpawnOption
{
    public string displayName;
    public GameObject prefab;
    public int cost = 10;
    public float cooldown = 0.5f;
}

public class BloonsManager : MonoBehaviour
{
    [Header("Prefab do balão legado")]
    [SerializeField] private GameObject bloonPrefab;

    [Header("Pontos do caminho em ordem")]
    [SerializeField] private Transform[] pathPoints;

    [Header("Controle de spawn legado")]
    [SerializeField] private float spawnCooldown = 0.5f;
    [SerializeField] private int bloonCost = 10;

    [Header("Tipos de balões")]
    [SerializeField] private List<BloonSpawnOption> bloonTypes = new List<BloonSpawnOption>();
    [SerializeField] private int keyboardSpawnIndex = 0;

    private float lastSpawnTime = -999f;

    private void Update()
    {
        // Só permite spawnar se o round estiver ativo e o jogador apertar Espaço
        if (GameManager.Instance != null && GameManager.Instance.IsRoundActive)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TrySpawnBloon(keyboardSpawnIndex);
            }
        }
    }

    public bool TrySpawnBloon(int bloonTypeIndex)
    {
        BloonSpawnOption option = GetBloonOption(bloonTypeIndex);

        if (option == null)
        {
            if (bloonTypes == null || bloonTypes.Count == 0)
                return TrySpawnLegacyBloon();

            return false;
        }

        if (Time.time < lastSpawnTime + option.cooldown)
            return false;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager não encontrado.");
            return false;
        }

        if (!GameManager.Instance.IsRoundActive)
        {
            Debug.Log("Só é possível enviar balões durante um round ativo.");
            return false;
        }

        if (!GameManager.Instance.SpendMoney(option.cost))
        {
            Debug.Log("Dinheiro insuficiente!");
            return false;
        }

        SpawnBloon(option.prefab);
        lastSpawnTime = Time.time;
        return true;
    }

    public void TrySpawnRedBloon()
    {
        TrySpawnBloon(0);
    }

    public void TrySpawnPinkBloon()
    {
        TrySpawnBloon(1);
    }

    public void TrySpawnGreenBloon()
    {
        TrySpawnBloon(2);
    }

    private bool TrySpawnLegacyBloon()
    {
        if (Time.time < lastSpawnTime + spawnCooldown)
            return false;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager não encontrado.");
            return false;
        }

        if (!GameManager.Instance.IsRoundActive)
        {
            Debug.Log("Só é possível enviar balões durante um round ativo.");
            return false;
        }

        // Verifica se tem dinheiro antes de spawnar
        if (GameManager.Instance.SpendMoney(bloonCost))
        {
            SpawnBloon(bloonPrefab);
            lastSpawnTime = Time.time;
            return true;
        }

        Debug.Log("Dinheiro insuficiente!");
        return false;
    }

    public void SpawnBloon()
    {
        BloonSpawnOption option = GetBloonOption(keyboardSpawnIndex);
        SpawnBloon(option != null ? option.prefab : bloonPrefab);
    }

    public void SpawnBloon(int bloonTypeIndex)
    {
        BloonSpawnOption option = GetBloonOption(bloonTypeIndex);

        if (option == null && bloonTypes != null && bloonTypes.Count > 0)
            return;

        SpawnBloon(option != null ? option.prefab : bloonPrefab);
    }

    private BloonSpawnOption GetBloonOption(int bloonTypeIndex)
    {
        if (bloonTypes == null || bloonTypes.Count == 0)
            return null;

        if (bloonTypeIndex < 0 || bloonTypeIndex >= bloonTypes.Count)
        {
            Debug.LogWarning($"Tipo de balão {bloonTypeIndex} não foi configurado.");
            return null;
        }

        BloonSpawnOption option = bloonTypes[bloonTypeIndex];

        if (option == null || option.prefab == null)
        {
            Debug.LogWarning($"Prefab do tipo de balão {bloonTypeIndex} não foi definido.");
            return null;
        }

        return option;
    }

    private void SpawnBloon(GameObject prefab)
    {
        if (prefab == null)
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
            prefab,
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
