using TMPro;
using UnityEngine;

// Вешать на Canvas, а не на панель: панель выключается.
public class GameUI : MonoBehaviour
{
    public TMP_Text scoreText, resultText;
    public GameObject gameOverPanel;

    void Awake() => gameOverPanel.SetActive(false);
    void OnEnable() => GameManager.OnPlayerDied += ShowResult;
    void OnDisable() => GameManager.OnPlayerDied -= ShowResult;
    void Update() => scoreText.text = ((int)GameManager.I.Score).ToString();

    void ShowResult()
    {
        int score = (int)GameManager.I.Score;
        int best = Mathf.Max(score, PlayerPrefs.GetInt("best", 0));
        PlayerPrefs.SetInt("best", best);
        PlayerPrefs.Save();
        resultText.text = $"Счёт: {score}\nРекорд: {best}\nR: заново";
        gameOverPanel.SetActive(true);
    }
}
