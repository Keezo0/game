using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(100)]
public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }
    public static event Action OnGameStarted;
    public static event Action OnPlayerDied;

    static bool skipMenu;

    public float startSpeed = 7f;
    public float acceleration = 0.15f;
    public float maxSpeed = 16f;

    public float Speed { get; private set; }
    public float Score { get; private set; }
    public int Coins { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool InMenu { get; private set; }

    void Awake()
    {
        I = this;
        Speed = startSpeed;
        IsPlaying = skipMenu;
        InMenu = !skipMenu;
        skipMenu = false;
    }

    void Update()
    {
        if (InMenu)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) StartGame();
            return;
        }
        if (!IsPlaying)
        {
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            else if (Input.GetKeyDown(KeyCode.Escape)) ToMenu();
            return;
        }
        Speed = Mathf.Min(maxSpeed, Speed + acceleration * Time.deltaTime);
        Score += Speed * Time.deltaTime;
    }

    public void StartGame()
    {
        if (!InMenu) return;
        InMenu = false;
        IsPlaying = true;
        OnGameStarted?.Invoke();
    }

    public void AddCoin(float score)
    {
        Coins++;
        Score += score;
    }

    public void Die()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        OnPlayerDied?.Invoke();
    }

    public void Restart()
    {
        skipMenu = true;
        ToMenu();
    }

    public void ToMenu() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
