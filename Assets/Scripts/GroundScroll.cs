using UnityEngine;

// Двигает землю или потолок влево вместе с миром и незаметно возвращает назад.
public class GroundScroll : MonoBehaviour
{
    public float tileWidth = 4f; // ширина одной картинки в юнитах
    float startX, offset;

    void Awake() => startX = transform.position.x;

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        offset = Mathf.Repeat(offset + GameManager.I.Speed * Time.deltaTime, tileWidth);
        Vector3 p = transform.position;
        p.x = startX - offset;
        transform.position = p;
    }
}
