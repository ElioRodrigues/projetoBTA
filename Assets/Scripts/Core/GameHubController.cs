using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHubController : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BloonsManager bloonsManager;

    [Header("Textos")]
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private TMP_Text roundText;

    [Header("Botões")]
    [SerializeField] private Button startRoundButton;
    [SerializeField] private Button redBloonButton;
    [SerializeField] private Button pinkBloonButton;
    [SerializeField] private Button greenBloonButton;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        if (bloonsManager == null)
            bloonsManager = FindFirstObjectByType<BloonsManager>();
    }

    private void OnEnable()
    {
        AddButtonListeners();
        Refresh();
    }

    private void OnDisable()
    {
        RemoveButtonListeners();
    }

    private void Update()
    {
        Refresh();
    }

    private void AddButtonListeners()
    {
        if (startRoundButton != null)
            startRoundButton.onClick.AddListener(StartNextRound);

        if (redBloonButton != null)
            redBloonButton.onClick.AddListener(SpawnRedBloon);

        if (pinkBloonButton != null)
            pinkBloonButton.onClick.AddListener(SpawnPinkBloon);

        if (greenBloonButton != null)
            greenBloonButton.onClick.AddListener(SpawnGreenBloon);
    }

    private void RemoveButtonListeners()
    {
        if (startRoundButton != null)
            startRoundButton.onClick.RemoveListener(StartNextRound);

        if (redBloonButton != null)
            redBloonButton.onClick.RemoveListener(SpawnRedBloon);

        if (pinkBloonButton != null)
            pinkBloonButton.onClick.RemoveListener(SpawnPinkBloon);

        if (greenBloonButton != null)
            greenBloonButton.onClick.RemoveListener(SpawnGreenBloon);
    }

    private void StartNextRound()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        if (gameManager != null)
            gameManager.StartNextRound();
    }

    private void SpawnRedBloon()
    {
        if (bloonsManager != null)
            bloonsManager.TrySpawnRedBloon();
    }

    private void SpawnPinkBloon()
    {
        if (bloonsManager != null)
            bloonsManager.TrySpawnPinkBloon();
    }

    private void SpawnGreenBloon()
    {
        if (bloonsManager != null)
            bloonsManager.TrySpawnGreenBloon();
    }

    private void Refresh()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        if (gameManager == null)
            return;

        if (manaText != null)
            manaText.text = $"Dinheiro: {gameManager.CurrentMoney}";

        if (roundText != null)
        {
            string status = gameManager.IsGameOver
                ? gameManager.DidWin ? " | Vitória" : " | Derrota"
                : string.Empty;

            roundText.text = $"Round: {gameManager.CurrentRound}/{gameManager.MaxRounds} | Pontos: {gameManager.CurrentScore}/{gameManager.TargetScore}{status}";
        }

        bool roundActive = gameManager.IsRoundActive && !gameManager.IsGameOver;
        bool canStartRound = !roundActive && !gameManager.IsGameOver && gameManager.CurrentRound < gameManager.MaxRounds;

        if (startRoundButton != null)
            startRoundButton.interactable = canStartRound;

        if (redBloonButton != null)
            redBloonButton.interactable = roundActive;

        if (pinkBloonButton != null)
            pinkBloonButton.interactable = roundActive;

        if (greenBloonButton != null)
            greenBloonButton.interactable = roundActive;
    }
}
