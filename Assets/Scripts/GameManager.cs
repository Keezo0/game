using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Скорость, счёт, смерть и рестарт. Один объект на сцене.
public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }
    public static event Action OnPlayerDied;

    public float startSpeed = 7f;
    public float acceleration = 0.15f;
    public float maxSpeed = 16f;

    public float Speed { get; private set; }
    public float Score { get; private set; }
    public bool IsPlaying { get; private set; }

    void Awake()
    {
        I = this;
        Speed = startSpeed;
        IsPlaying = true;
    }

    void Update()
    {
        if (!IsPlaying)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        Speed = Mathf.Min(maxSpeed, Speed + acceleration * Time.deltaTime);
        Score += Speed * Time.deltaTime;
    }

    public void AddScore(float value) => Score += value;

    public void Die()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        OnPlayerDied?.Invoke();
    }
}
