using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ColorShift : MonoBehaviour
{
    public Gradient colors;
    public float scorePerCycle = 500f;
    Camera cam;

    void Awake() => cam = GetComponent<Camera>();
    void Update() => cam.backgroundColor =
        colors.Evaluate(Mathf.PingPong(GameManager.I.Score / scorePerCycle, 1));
}
