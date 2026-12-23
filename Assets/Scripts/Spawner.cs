using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] obstacles;
    public GameObject[] shipObstacles;
    public GameObject coin, shield;
    public GameObject shipPortal, ballPortal;
    public float scorePerUnlock = 150;
    public float minDelay = 1.1f, maxDelay = 1.7f;
    [Range(0, 1)] public float shieldChance = 0.05f;
    [Range(0, 1)] public float coinChance = 0.45f;

    public float shipPortalMin = 5f, shipPortalMax = 9f;
    public float ballPortalMin = 3.5f, ballPortalMax = 6f;
    public float portalGap = 1f;

    float timer = 1f;
    float portalTimer;
    float obstaclePause;
    float sinceObstacle;
    PlayerMode mode = PlayerMode.Ball;

    void Start()
    {
        portalTimer = Random.Range(shipPortalMin, shipPortalMax);
        sinceObstacle = portalGap;
    }

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;

        sinceObstacle += Time.deltaTime;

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
            if (sinceObstacle < portalGap) return;

            if (mode == PlayerMode.Ship)
            {
                portalTimer = Random.Range(ballPortalMin, ballPortalMax);
                float y = Random.Range(-0.9f, 0.9f);
                Spawn(ballPortal, 14, y);
            }
            else
            {
                portalTimer = Random.Range(shipPortalMin, shipPortalMax);
                Spawn(shipPortal, 14, 0);
            }
            obstaclePause = 19f / GameManager.I.Speed + 0.3f;
            return;
        }

        if (obstaclePause > 0) { obstaclePause -= Time.deltaTime; return; }
        timer -= Time.deltaTime;
        if (timer > 0) return;
        timer = Random.Range(minDelay, maxDelay);
        sinceObstacle = 0f;

        if (mode == PlayerMode.Ship)
        {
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

        float x = 14 + GameManager.I.Speed * timer / 2;
        float bonusY = mode == PlayerMode.Ship ? Random.Range(-1.6f, 1.6f) : 0f;
        float roll = Random.value;
        if (roll < shieldChance) Spawn(shield, x, bonusY);
        else if (roll < shieldChance + coinChance) Spawn(coin, x, bonusY);
    }

    void Spawn(GameObject prefab, float x, float y) =>
        Instantiate(prefab, new Vector3(x, y, 0), Quaternion.identity);
}