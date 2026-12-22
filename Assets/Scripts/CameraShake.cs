using System.Collections;
using UnityEngine;

// Трясёт камеру при смерти. Вешать на Main Camera.
public class CameraShake : MonoBehaviour
{
    public float duration = 0.25f, power = 0.3f;

    void OnEnable() => GameManager.OnPlayerDied += Shake;
    void OnDisable() => GameManager.OnPlayerDied -= Shake;
    void Shake() => StartCoroutine(Run());

    IEnumerator Run()
    {
        Vector3 start = transform.position;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            transform.position = start + (Vector3)(Random.insideUnitCircle * power);
            yield return null;
        }
        transform.position = start;
    }
}
