#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TowerSpawnPointSetup
{
    private static readonly Vector3[] DefaultPositions =
    {
        new Vector3(-5.4f, -0.8f, 0f),
        new Vector3(-3.9f, 1.8f, 0f),
        new Vector3(0.2f, -0.7f, 0f),
        new Vector3(5.1f, 0.8f, 0f),
        new Vector3(4f, -2.2f, 0f),
        new Vector3(-1.7f, 2.2f, 0f),
        new Vector3(1.7f, 2.1f, 0f),
        new Vector3(3.7f, -1.2f, 0f),
        new Vector3(7.0f, -0.4f, 0f),
        new Vector3(8.3f, 2.0f, 0f),
        new Vector3(10.7f, 1.2f, 0f),
        new Vector3(12.4f, 2.8f, 0f),
    };

    [MenuItem("BTA/Setup/Create Missing Tower Spawn Points")]
    public static void CreateMissingTowerSpawnPoints()
    {
        Transform[] spawnPoints = EnsureTowerSpawnPoints();
        WaveManager waveManager = Object.FindFirstObjectByType<WaveManager>();

        if (waveManager == null)
        {
            Debug.LogWarning("WaveManager não encontrado na cena.");
            return;
        }

        AssignTowerSpawnPoints(waveManager, spawnPoints);
        SaveScene(waveManager.gameObject);
        Debug.Log("Tower spawn points criados/conectados e cena salva: 12 pontos configurados no WaveManager.");
    }

    [MenuItem("BTA/Setup/Apply Demo Balance")]
    public static void ApplyDemoBalance()
    {
        Transform[] spawnPoints = EnsureTowerSpawnPoints();
        WaveManager waveManager = Object.FindFirstObjectByType<WaveManager>();
        GameManager gameManager = Object.FindFirstObjectByType<GameManager>();
        BloonsManager bloonsManager = Object.FindFirstObjectByType<BloonsManager>();
        GameObject towerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Towers/DartMonkey 0-0-0.prefab");

        if (waveManager == null || gameManager == null || bloonsManager == null || towerPrefab == null)
        {
            Debug.LogWarning("Setup incompleto: confira WaveManager, GameManager, BloonsManager e prefab DartMonkey.");
            return;
        }

        AssignTowerSpawnPoints(waveManager, spawnPoints);
        ConfigureGameManager(gameManager);
        ConfigureBloonEconomy(bloonsManager);
        ConfigureTowerPrefab(towerPrefab);
        ConfigureRounds(waveManager, towerPrefab);

        SaveScene(waveManager.gameObject);
        AssetDatabase.SaveAssets();
        Debug.Log("Balanceamento da demo aplicado: economia, torre, 20 rounds e spawn points salvos.");
    }

    [MenuItem("BTA/Setup/Configure 20 Demo Rounds")]
    public static void Configure20DemoRounds()
    {
        ApplyDemoBalance();
    }

    private static Transform[] EnsureTowerSpawnPoints()
    {
        GameObject parent = GameObject.Find("TowerSpawnPoints");

        if (parent == null)
        {
            parent = new GameObject("TowerSpawnPoints");
            Undo.RegisterCreatedObjectUndo(parent, "Create TowerSpawnPoints");
        }

        Undo.RecordObject(parent.transform, "Reset TowerSpawnPoints Transform");
        parent.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        parent.transform.localScale = Vector3.one;

        Transform[] spawnPoints = new Transform[DefaultPositions.Length];

        for (int i = 0; i < DefaultPositions.Length; i++)
        {
            string objectName = $"TowerSpawn_{i + 1:00}";
            Transform point = parent.transform.Find(objectName);

            if (point == null)
            {
                GameObject existingObject = GameObject.Find(objectName);
                point = existingObject != null ? existingObject.transform : null;
            }

            if (point == null)
            {
                GameObject pointObject = new GameObject(objectName);
                Undo.RegisterCreatedObjectUndo(pointObject, $"Create {objectName}");
                point = pointObject.transform;
            }

            Undo.RecordObject(point, $"Setup {objectName}");
            point.SetParent(parent.transform);
            point.localPosition = DefaultPositions[i];
            point.localRotation = Quaternion.identity;
            point.localScale = Vector3.one;
            point.gameObject.SetActive(true);
            point.gameObject.name = objectName;
            spawnPoints[i] = point;
        }

        EditorUtility.SetDirty(parent);
        return spawnPoints;
    }

    private static void AssignTowerSpawnPoints(WaveManager waveManager, Transform[] spawnPoints)
    {
        SerializedObject serializedWaveManager = new SerializedObject(waveManager);
        SerializedProperty towerSpawnPoints = serializedWaveManager.FindProperty("towerSpawnPoints");
        towerSpawnPoints.arraySize = spawnPoints.Length;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            towerSpawnPoints.GetArrayElementAtIndex(i).objectReferenceValue = spawnPoints[i];
        }

        serializedWaveManager.ApplyModifiedProperties();
        EditorUtility.SetDirty(waveManager);
    }

    private static void ConfigureGameManager(GameManager gameManager)
    {
        SerializedObject serializedGameManager = new SerializedObject(gameManager);
        serializedGameManager.FindProperty("startMoney").intValue = 80;
        serializedGameManager.FindProperty("targetScore").intValue = 100;
        serializedGameManager.FindProperty("maxRounds").intValue = 20;
        serializedGameManager.ApplyModifiedProperties();
        EditorUtility.SetDirty(gameManager);
    }

    private static void ConfigureBloonEconomy(BloonsManager bloonsManager)
    {
        SerializedObject serializedBloonsManager = new SerializedObject(bloonsManager);
        SerializedProperty bloonTypes = serializedBloonsManager.FindProperty("bloonTypes");

        if (bloonTypes == null || bloonTypes.arraySize < 3)
        {
            Debug.LogWarning("Bloon Types precisa ter Vermelho, Rosa e Verde configurados antes do balanceamento.");
            return;
        }

        SetBloonType(bloonTypes.GetArrayElementAtIndex(0), "Vermelho", 20, 1.0f);
        SetBloonType(bloonTypes.GetArrayElementAtIndex(1), "Rosa", 35, 1.2f);
        SetBloonType(bloonTypes.GetArrayElementAtIndex(2), "Verde", 55, 1.5f);

        serializedBloonsManager.ApplyModifiedProperties();
        EditorUtility.SetDirty(bloonsManager);
    }

    private static void SetBloonType(SerializedProperty property, string displayName, int cost, float cooldown)
    {
        property.FindPropertyRelative("displayName").stringValue = displayName;
        property.FindPropertyRelative("cost").intValue = cost;
        property.FindPropertyRelative("cooldown").floatValue = cooldown;
    }

    private static void ConfigureTowerPrefab(GameObject towerPrefab)
    {
        TowerShooting shooting = towerPrefab.GetComponent<TowerShooting>();
        TowerTargeting targeting = towerPrefab.GetComponent<TowerTargeting>();

        if (shooting != null)
        {
            SerializedObject serializedShooting = new SerializedObject(shooting);
            serializedShooting.FindProperty("fireRate").floatValue = 1.0f;
            serializedShooting.ApplyModifiedProperties();
            EditorUtility.SetDirty(shooting);
        }

        if (targeting != null)
        {
            SerializedObject serializedTargeting = new SerializedObject(targeting);
            serializedTargeting.FindProperty("range").floatValue = 2.05f;
            serializedTargeting.ApplyModifiedProperties();
            EditorUtility.SetDirty(targeting);
        }

        towerPrefab.transform.localScale = Vector3.one;
        EditorUtility.SetDirty(towerPrefab);
    }

    private static void ConfigureRounds(WaveManager waveManager, GameObject towerPrefab)
    {
        SerializedObject serializedWaveManager = new SerializedObject(waveManager);
        SerializedProperty rounds = serializedWaveManager.FindProperty("rounds");

        int[][] spawnIndexesByRound =
        {
            new[] { 0 },
            System.Array.Empty<int>(),
            new[] { 2 },
            System.Array.Empty<int>(),
            new[] { 5 },
            System.Array.Empty<int>(),
            new[] { 7 },
            System.Array.Empty<int>(),
            new[] { 1 },
            System.Array.Empty<int>(),
            new[] { 4 },
            System.Array.Empty<int>(),
            new[] { 8 },
            System.Array.Empty<int>(),
            new[] { 10 },
            new[] { 3 },
            new[] { 6 },
            new[] { 11 },
            new[] { 9 },
            System.Array.Empty<int>(),
        };

        int[] durations = { 24, 24, 26, 26, 28, 28, 30, 30, 32, 32, 34, 34, 36, 36, 38, 38, 40, 40, 42, 45 };
        int[] startBonuses = { 0, 20, 20, 25, 25, 30, 30, 35, 35, 40, 40, 45, 45, 50, 50, 55, 55, 60, 65, 70 };
        int[] endBonuses = { 25, 25, 30, 30, 35, 35, 40, 40, 45, 45, 50, 50, 55, 55, 60, 60, 65, 65, 70, 80 };

        rounds.arraySize = spawnIndexesByRound.Length;

        for (int i = 0; i < spawnIndexesByRound.Length; i++)
        {
            SerializedProperty round = rounds.GetArrayElementAtIndex(i);
            round.FindPropertyRelative("duration").floatValue = durations[i];
            round.FindPropertyRelative("startMoneyBonus").intValue = startBonuses[i];
            round.FindPropertyRelative("endMoneyBonus").intValue = endBonuses[i];

            SerializedProperty towersToSpawn = round.FindPropertyRelative("towersToSpawn");
            int[] spawnIndexes = spawnIndexesByRound[i];
            towersToSpawn.arraySize = spawnIndexes.Length;

            for (int j = 0; j < spawnIndexes.Length; j++)
            {
                SerializedProperty towerSpawn = towersToSpawn.GetArrayElementAtIndex(j);
                towerSpawn.FindPropertyRelative("towerPrefab").objectReferenceValue = towerPrefab;
                towerSpawn.FindPropertyRelative("spawnPointIndex").intValue = spawnIndexes[j];
                towerSpawn.FindPropertyRelative("delay").floatValue = i == 0 ? 0f : 4f + j * 6f;
            }
        }

        serializedWaveManager.ApplyModifiedProperties();
        EditorUtility.SetDirty(waveManager);
    }

    private static void SaveScene(GameObject sceneObject)
    {
        EditorSceneManager.MarkSceneDirty(sceneObject.scene);
        EditorSceneManager.SaveScene(sceneObject.scene);
    }
}
#endif
