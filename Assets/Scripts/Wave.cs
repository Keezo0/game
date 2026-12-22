using UnityEngine;

// Качает препятствие между полом и потолком.
public class Wave : MonoBehaviour
{
    public float height = 2.5f;
    public float speed = 2f;

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        Vector3 p = transform.position;
        p.y = Mathf.Sin(Time.time * speed) * height;
        transform.position = p;
    }
}
