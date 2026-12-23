using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ThemeSwitcher : MonoBehaviour
{
    public static int Current { get; private set; }
    public static event Action Changed;

    public int themeCount = 4;

    PlayerMode lastMode = PlayerMode.Ball;

    void Awake() => Current = 0;

    void Update()
    {
        if (Player.I.Mode == lastMode) return;
        lastMode = Player.I.Mode;
        Current = (Current + 1) % themeCount;
        Changed?.Invoke();
    }
}
