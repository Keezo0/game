using UnityEngine;

// Двигает землю, потолок или фон влево вместе с миром и незаметно возвращает назад.
public class GroundScroll : MonoBehaviour
{
    public float tileWidth = 4f;   // ширина одной картинки в юнитах
    public float speedFactor = 1f; // 1 = скорость препятствий, 0.2 = в пять раз медленнее

    float startX, offset;

    void Awake() => startX = transform.position.x;

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        offset = Mathf.Repeat(offset + GameManager.I.Speed * speedFactor * Time.deltaTime, tileWidth);
        Vector3 p = transform.position;
        p.x = startX - offset;
        transform.position = p;
    }
}
