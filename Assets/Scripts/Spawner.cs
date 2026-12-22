using UnityEngine;

// Создаёт препятствия и бонусы под текущий режим игрока и порталы смены режима.
public class Spawner : MonoBehaviour
{
    public GameObject[] obstacles;      // препятствия для шарика
    public GameObject[] shipObstacles;  // препятствия для самолёта: столбы и блок
    public GameObject coin, shield;
    public GameObject shipPortal, ballPortal;
    public float scorePerUnlock = 150;
    public float minDelay = 1.1f, maxDelay = 1.7f;
    [Range(0, 1)] public float shieldChance = 0.05f;
    [Range(0, 1)] public float coinChance = 0.45f;

    // Задержка перед порталом; пока он едет к игроку, проходит ещё 1–3 с.
    public float shipPortalMin = 5f, shipPortalMax = 9f;
    public float ballPortalMin = 3.5f, ballPortalMax = 6f;
    public float portalGap = 1f; // минимум секунд от последнего препятствия до портала

    float timer = 1f;
    float portalTimer;
    float obstaclePause;  // пока портал едет, новые препятствия не появляются
    float sinceObstacle;  // сколько секунд прошло с последнего препятствия
    PlayerMode mode = PlayerMode.Ball;

    void Start()
    {
        portalTimer = Random.Range(shipPortalMin, shipPortalMax);
        sinceObstacle = portalGap; // в начале препятствий ещё нет — портал можно выпускать
    }

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;

        sinceObstacle += Time.deltaTime;

        // 1. Порталы: в шарике — портал в самолёт, в самолёте — портал обратно.
        if (Player.I.Mode != mode)
        {
            mode = Player.I.Mode;
            portalTimer = mode == PlayerMode.Ship
                ? Random.Range(ballPortalMin, ballPortalMax)
                : Random.Range(shipPortalMin, shipPortalMax);
        }
        portalTimer -= Time.deltaTime;
        if (portalTimer <= 0)
        {
            // Последнее препятствие ещё близко: ждём зазор и не спавним ничего нового.
            if (sinceObstacle < portalGap) return;

            if (mode == PlayerMode.Ship)
            {
                portalTimer = Random.Range(ballPortalMin, ballPortalMax);
                float y = Random.Range(-0.9f, 0.9f); // случайная высота в тоннеле
                Spawn(ballPortal, 14, y);            // в портал нужно залететь
            }
            else
            {
                portalTimer = Random.Range(shipPortalMin, shipPortalMax);
                Spawn(shipPortal, 14, 0); // во весь тоннель
            }
            // путь портала от x = 14 до игрока и небольшой запас
            obstaclePause = 19f / GameManager.I.Speed + 0.3f;
            return;
        }

        // 2. Препятствия и бонусы
        if (obstaclePause > 0) { obstaclePause -= Time.deltaTime; return; }
        timer -= Time.deltaTime;
        if (timer > 0) return;
        timer = Random.Range(minDelay, maxDelay);
        sinceObstacle = 0f;

        if (mode == PlayerMode.Ship)
        {
            // Столбы и блок сохранены в префабах на своей высоте — берём Y оттуда.
            GameObject prefab = shipObstacles[Random.Range(0, shipObstacles.Length)];
            Spawn(prefab, 14, prefab.transform.position.y);
        }
        else
        {
            int unlocked = 1 + (int)(GameManager.I.Score / scorePerUnlock);
            int count = Mathf.Min(obstacles.Length, unlocked);
            float y = Random.value < 0.5f ? -2.5f : 2.5f;
            Spawn(obstacles[Random.Range(0, count)], 14, y);
        }

        // Бонус появляется между препятствиями; на самолёте — на случайной высоте.
        float x = 14 + GameManager.I.Speed * timer / 2;
        float bonusY = mode == PlayerMode.Ship ? Random.Range(-1.6f, 1.6f) : 0f;
        float roll = Random.value;
        if (roll < shieldChance) Spawn(shield, x, bonusY);
        else if (roll < shieldChance + coinChance) Spawn(coin, x, bonusY);
    }

    void Spawn(GameObject prefab, float x, float y) =>
        Instantiate(prefab, new Vector3(x, y, 0), Quaternion.identity);
}