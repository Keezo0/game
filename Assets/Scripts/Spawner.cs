using UnityEngine;

// Создаёт препятствия и бонусы, открывая сложные по мере набора очков.
public class Spawner : MonoBehaviour
{
    public GameObject[] obstacles; // от простого к сложному
    public GameObject coin, shield;
    public float scorePerUnlock = 150;
    public float minDelay = 1.1f, maxDelay = 1.7f;
    [Range(0, 1)] public float shieldChance = 0.05f;
    [Range(0, 1)] public float coinChance = 0.45f;

    float timer = 1f;

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        timer -= Time.deltaTime;
        if (timer > 0) return;
        timer = Random.Range(minDelay, maxDelay);

        int unlocked = 1 + (int)(GameManager.I.Score / scorePerUnlock);
        int count = Mathf.Min(obstacles.Length, unlocked);
        float y = Random.value < 0.5f ? -2.5f : 2.5f;
        Spawn(obstacles[Random.Range(0, count)], 14, y);

        // Бонус появляется между двумя препятствиями
        float x = 14 + GameManager.I.Speed * timer / 2;
        float roll = Random.value;
        if (roll < shieldChance) Spawn(shield, x, 0);
        else if (roll < shieldChance + coinChance) Spawn(coin, x, 0);
    }

    void Spawn(GameObject prefab, float x, float y) =>
        Instantiate(prefab, new Vector3(x, y, 0), Quaternion.identity);
}
