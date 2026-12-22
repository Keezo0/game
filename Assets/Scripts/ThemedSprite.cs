using System.Collections;
using UnityEngine;

// Меняет картинку объекта вместе с темой.
[RequireComponent(typeof(SpriteRenderer))]
public class ThemedSprite : MonoBehaviour
{
    public Sprite[] sprites;   // по одной картинке на тему, порядок везде одинаковый
    public float fadeTime = 0; // плавная смена в секундах, нужна только фону

    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void OnEnable()
    {
        ThemeSwitcher.Changed += OnChanged;
        Apply();
    }

    void OnDisable() => ThemeSwitcher.Changed -= OnChanged;

    void OnChanged()
    {
        if (fadeTime > 0) StartCoroutine(FadeOut());
        Apply();
    }

    void Apply()
    {
        if (sprites == null || sprites.Length == 0) return;
        sr.sprite = sprites[ThemeSwitcher.Current % sprites.Length];
    }

    // Копия со старой картинкой растворяется поверх новой
    IEnumerator FadeOut()
    {
        var ghost = new GameObject("Fade").AddComponent<SpriteRenderer>();
        ghost.transform.SetParent(transform, false);
        ghost.sprite = sr.sprite;
        ghost.drawMode = sr.drawMode;
        if (sr.drawMode != SpriteDrawMode.Simple) ghost.size = sr.size;
        ghost.sharedMaterial = sr.sharedMaterial;
        ghost.sortingLayerID = sr.sortingLayerID;
        ghost.sortingOrder = sr.sortingOrder + 1;

        Color c = sr.color;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            ghost.color = new Color(c.r, c.g, c.b, c.a * (1 - t / fadeTime));
            yield return null;
        }
        Destroy(ghost.gameObject);
    }
}
