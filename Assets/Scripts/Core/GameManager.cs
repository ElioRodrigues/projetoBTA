using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Economia do Jogador")]
    [SerializeField] private int startMoney = 100;
    public int CurrentMoney { get; private set; }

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
        Debug.Log($"Jogo Iniciado! Dinheiro: {CurrentMoney}");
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
        CurrentMoney += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (CurrentMoney >= amount)
        {
            CurrentMoney -= amount;
            return true;
        }
        return false;
    }

    public void StartNextRound()
    {
        if (IsRoundActive) return;

        CurrentRound++;
        IsRoundActive = true;
        Debug.Log($"Iniciando Round {CurrentRound}");

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.StartRound(CurrentRound);
        }
    }

    public void EndRound()
    {
        IsRoundActive = false;
        Debug.Log($"Round {CurrentRound} finalizado!");
    }
}
