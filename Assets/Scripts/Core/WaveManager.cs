using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class TowerSpawnInfo
{
    public GameObject towerPrefab;
    public int spawnPointIndex; // Índice no array de pontos de spawn do mapa
    public float delay; // Atraso para spawnar essa torre após o início do round
}

[System.Serializable]
public class RoundData
{
    public float duration = 30f;
    public int startMoneyBonus = 0;
    public int endMoneyBonus = 0;
    public List<TowerSpawnInfo> towersToSpawn = new List<TowerSpawnInfo>();
}

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Configuração de Rounds")]
    [SerializeField] private List<RoundData> rounds = new List<RoundData>();
    [SerializeField] private Transform[] towerSpawnPoints;

    [Header("Fallback")]
    [SerializeField] private float defaultRoundDuration = 30f;

    private readonly List<GameObject> activeTowers = new List<GameObject>();
    private readonly Dictionary<int, GameObject> towersBySpawnPoint = new Dictionary<int, GameObject>();
    private Coroutine roundRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartRound(int roundNumber)
    {
        if (roundRoutine != null)
        {
            StopCoroutine(roundRoutine);
            roundRoutine = null;
        }

        RoundData roundData = GetRoundData(roundNumber);
        roundRoutine = StartCoroutine(RunRoundRoutine(roundNumber, roundData));
    }

    private RoundData GetRoundData(int roundNumber)
    {
        int index = roundNumber - 1;

        if (rounds != null && index >= 0 && index < rounds.Count)
            return rounds[index];

        Debug.Log($"Round {roundNumber} não configurado. Usando duração padrão.");
        return new RoundData { duration = defaultRoundDuration };
    }

    private IEnumerator RunRoundRoutine(int roundNumber, RoundData roundData)
    {
        if (roundData == null)
            roundData = new RoundData { duration = defaultRoundDuration };

        if (GameManager.Instance != null && roundData.startMoneyBonus > 0)
            GameManager.Instance.AddMoney(roundData.startMoneyBonus);

        Coroutine towerRoutine = StartCoroutine(SpawnTowersRoutine(roundData));

        float duration = Mathf.Max(1f, roundData.duration);
        yield return new WaitForSeconds(duration);

        if (towerRoutine != null)
            StopCoroutine(towerRoutine);

        if (GameManager.Instance != null && roundData.endMoneyBonus > 0)
            GameManager.Instance.AddMoney(roundData.endMoneyBonus);

        roundRoutine = null;

        if (GameManager.Instance != null)
            GameManager.Instance.EndRound();

        Debug.Log($"Round {roundNumber} terminou após {duration} segundos.");
    }

    private IEnumerator SpawnTowersRoutine(RoundData roundData)
    {
        if (roundData.towersToSpawn == null)
            yield break;

        foreach (var info in roundData.towersToSpawn)
        {
            if (info == null)
                continue;

            if (info.delay > 0)
                yield return new WaitForSeconds(info.delay);

            SpawnTower(info);
        }
    }

    private void SpawnTower(TowerSpawnInfo info)
    {
        if (info.towerPrefab == null)
            return;

        if (towerSpawnPoints == null || info.spawnPointIndex < 0 || info.spawnPointIndex >= towerSpawnPoints.Length)
        {
            Debug.LogWarning($"Índice de spawn point {info.spawnPointIndex} fora do alcance.");
            return;
        }

        if (towersBySpawnPoint.TryGetValue(info.spawnPointIndex, out GameObject existingTower) && existingTower != null)
        {
            Debug.Log($"Spawn point {info.spawnPointIndex} já possui uma torre. Spawn ignorado.");
            return;
        }

        towersBySpawnPoint.Remove(info.spawnPointIndex);

        Transform spawnPoint = towerSpawnPoints[info.spawnPointIndex];

        if (spawnPoint == null)
        {
            Debug.LogWarning($"Spawn point {info.spawnPointIndex} não foi definido.");
            return;
        }

        // Garante que o spawn point está no Z=0
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.z = 0;

        GameObject tower = Instantiate(info.towerPrefab, spawnPos, spawnPoint.rotation);
        activeTowers.Add(tower);
        towersBySpawnPoint[info.spawnPointIndex] = tower;

        // Garante que a torre apareça na frente do mapa (Sorting Order)
        SpriteRenderer sr = tower.GetComponent<SpriteRenderer>();
        if (sr == null) sr = tower.GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            sr.sortingOrder = 10;
        }
        else
        {
            Debug.LogWarning("A torre spawnada não possui SpriteRenderer.");
        }

        Debug.Log($"Torre {info.towerPrefab.name} criada na posição {spawnPos}");
    }

    // Método para limpar as torres entre rounds se quiser resetar o mapa
    public void ClearTowers()
    {
        foreach (var tower in activeTowers)
        {
            if (tower != null) Destroy(tower);
        }
        activeTowers.Clear();
        towersBySpawnPoint.Clear();
    }
}
