using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Меню, счёт во время игры и окно проигрыша. Висит на Canvas.
public class GameUI : MonoBehaviour
{
    public GameObject menuPanel, hud, gameOverPanel;
    public RectTransform menuWindow, gameOverWindow; // окна, которые плавно появляются

    public TMP_Text menuBestText, menuCoinsText;
    public TMP_Text scoreText, coinText;
    public TMP_Text finalScoreText, finalCoinsText, finalBestText;
    public GameObject newRecord;

    public Button playButton, quitButton, restartButton, menuButton;
    public float gameOverDelay = 0.9f; // чтобы успеть увидеть, как рассыпается игрок

    int shownCoins;

    void Awake()
    {
        playButton.onClick.AddListener(() => GameManager.I.StartGame());
        restartButton.onClick.AddListener(() => GameManager.I.Restart());
        menuButton.onClick.AddListener(() => GameManager.I.ToMenu());
        quitButton.onClick.AddListener(Application.Quit); // работает только в билде
    }

    void OnEnable()
    {
        GameManager.OnGameStarted += ShowGame;
        GameManager.OnPlayerDied += ShowResult;
    }

    void OnDisable()
    {
        GameManager.OnGameStarted -= ShowGame;
        GameManager.OnPlayerDied -= ShowResult;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        menuPanel.SetActive(GameManager.I.InMenu);
        hud.SetActive(!GameManager.I.InMenu);
        if (!GameManager.I.InMenu) return;

        menuBestText.text = "Рекорд: " + PlayerPrefs.GetInt("best", 0);
        menuCoinsText.text = "Всего монет: " + PlayerPrefs.GetInt("coins", 0);
        StartCoroutine(Pop(menuWindow, 0.7f, 0.25f));
    }

    void Update()
    {
        scoreText.text = ((int)GameManager.I.Score).ToString();
        if (GameManager.I.Coins == shownCoins) return;
        shownCoins = GameManager.I.Coins;
        coinText.text = shownCoins.ToString();
        StartCoroutine(Pop(coinText.rectTransform, 1.5f, 0.2f)); // цифра подпрыгивает
    }

    void ShowGame()
    {
        menuPanel.SetActive(false);
        hud.SetActive(true);
    }

    void ShowResult() => StartCoroutine(Result());

    IEnumerator Result()
    {
        int score = (int)GameManager.I.Score;
        int coins = GameManager.I.Coins;
        int oldBest = PlayerPrefs.GetInt("best", 0);
        PlayerPrefs.SetInt("best", Mathf.Max(score, oldBest));
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins", 0) + coins);
        PlayerPrefs.Save();

        finalScoreText.text = score.ToString();
        finalCoinsText.text = "Монеты: " + coins;
        finalBestText.text = "Рекорд: " + Mathf.Max(score, oldBest);
        newRecord.SetActive(score > oldBest);

        yield return new WaitForSeconds(gameOverDelay);
        hud.SetActive(false);
        gameOverPanel.SetActive(true);
        yield return Pop(gameOverWindow, 0.7f, 0.25f);
    }

    // Плавно меняет размер от from до обычного
    IEnumerator Pop(RectTransform target, float from, float time)
    {
        for (float t = 0; t < time; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / time);
            target.localScale = Vector3.one * Mathf.Lerp(from, 1, k);
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}
