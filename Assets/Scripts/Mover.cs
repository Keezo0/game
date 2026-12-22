using UnityEngine;

// Двигает объект влево. Нужен препятствиям, монеткам и щитам.
public class Mover : MonoBehaviour
{
    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        transform.position += Vector3.left * GameManager.I.Speed * Time.deltaTime;
        if (transform.position.x < -15) Destroy(gameObject);
    }
}
