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
    public List<TowerSpawnInfo> towersToSpawn;
}

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Configuração de Rounds")]
    [SerializeField] private List<RoundData> rounds;
    [SerializeField] private Transform[] towerSpawnPoints;

    private List<GameObject> activeTowers = new List<GameObject>();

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
        // roundNumber é 1-based no GameManager, então ajustamos para 0-based
        int index = roundNumber - 1;

        if (index < rounds.Count)
        {
            StartCoroutine(SpawnTowersRoutine(rounds[index]));
        }
        else
        {
            Debug.Log("Fim dos rounds configurados!");
            GameManager.Instance.EndRound();
        }
    }

    private IEnumerator SpawnTowersRoutine(RoundData roundData)
    {
        foreach (var info in roundData.towersToSpawn)
        {
            if (info.delay > 0)
                yield return new WaitForSeconds(info.delay);

            SpawnTower(info);
        }

        // Você pode decidir quando o round acaba. 
        // Ex: Quando o jogador envia X balões ou após X segundos.
        // Por enquanto, vou manter o round ativo para o jogador enviar balões.
    }

    private void SpawnTower(TowerSpawnInfo info)
    {
        if (info.towerPrefab == null) return;
        if (info.spawnPointIndex < 0 || info.spawnPointIndex >= towerSpawnPoints.Length)
        {
            Debug.LogWarning($"Índice de spawn point {info.spawnPointIndex} fora do alcance.");
            return;
        }

        Transform spawnPoint = towerSpawnPoints[info.spawnPointIndex];
        
        // Garante que o spawn point está no Z=0
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.z = 0;

        GameObject tower = Instantiate(info.towerPrefab, spawnPos, spawnPoint.rotation);
        activeTowers.Add(tower);
        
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
    }
}
