using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Economia do Jogador")]
    [SerializeField] private int startMoney = 100;
    public int CurrentMoney { get; private set; }

    [Header("Objetivo")]
    [SerializeField] private int targetScore = 100;
    [SerializeField] private int maxRounds = 20;

    public int CurrentScore { get; private set; }
    public int TargetScore => targetScore;
    public int MaxRounds => maxRounds;
    public bool IsGameOver { get; private set; }
    public bool DidWin { get; private set; }

    [Header("Progresso")]
    public int CurrentRound = 0;
    public bool IsRoundActive = false;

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

    private void Start()
    {
        CurrentMoney = startMoney;
        CurrentScore = 0;
        Debug.Log($"Jogo Iniciado! Dinheiro: {CurrentMoney} | Objetivo: {targetScore} pontos em {maxRounds} rounds");
    }

    private void Update()
    {
        // Tecla temporária para começar o round (Novo Sistema de Input)
        if (Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame)
        {
            StartNextRound();
        }
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        CurrentMoney += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (IsGameOver)
            return false;

        if (CurrentMoney >= amount)
        {
            CurrentMoney -= amount;
            return true;
        }
        return false;
    }

    public void AddScore(int amount)
    {
        if (IsGameOver || amount <= 0)
            return;

        CurrentScore += amount;
        Debug.Log($"+{amount} pontos! Pontuação: {CurrentScore}/{targetScore}");

        if (CurrentScore >= targetScore)
        {
            WinGame();
        }
    }

    public void StartNextRound()
    {
        if (IsGameOver || IsRoundActive) return;

        if (CurrentRound >= maxRounds)
        {
            LoseGame();
            return;
        }

        CurrentRound++;
        IsRoundActive = true;
        Debug.Log($"Iniciando Round {CurrentRound}/{maxRounds}");

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.StartRound(CurrentRound);
        }
    }

    public void EndRound()
    {
        if (IsGameOver) return;

        IsRoundActive = false;
        Debug.Log($"Round {CurrentRound} finalizado!");

        if (CurrentRound >= maxRounds && CurrentScore < targetScore)
        {
            LoseGame();
        }
    }

    private void WinGame()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        DidWin = true;
        IsRoundActive = false;
        Debug.Log($"Vitória! Você alcançou {CurrentScore}/{targetScore} pontos.");
    }

    private void LoseGame()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        DidWin = false;
        IsRoundActive = false;
        Debug.Log($"Derrota! Você terminou {maxRounds} rounds com {CurrentScore}/{targetScore} pontos.");
    }
}
