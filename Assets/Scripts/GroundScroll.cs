using UnityEngine;

public class GroundScroll : MonoBehaviour
{
    public float tileWidth = 4f;
    public float speedFactor = 1f;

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
