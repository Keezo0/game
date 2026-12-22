using UnityEngine;

// Рассыпает картинку на кусочки. Вешать никуда не нужно, вызывается из кода:
// Shatter.Burst(спрайт, размер кусочка в юнитах, толчок).
public class Shatter : MonoBehaviour
{
    const float Life = 1.3f, Gravity = 20f, FloorY = -3f;

    SpriteRenderer[] pieces;
    Vector2[] velocities;
    float[] spins;
    float age;

    public static void Burst(SpriteRenderer source, float pieceSize, Vector2 push)
    {
        if (!source || !source.sprite) return;
        new GameObject("Shatter").AddComponent<Shatter>().Build(source, pieceSize, push);
    }

    void Build(SpriteRenderer source, float pieceSize, Vector2 push)
    {
        Sprite sprite = source.sprite;
        Rect rect = sprite.rect;
        float ppu = sprite.pixelsPerUnit;
        Vector3 scale = source.transform.lossyScale;

        // Сколько кусочков помещается по ширине и высоте
        int nx = Mathf.Clamp(Mathf.RoundToInt(rect.width / ppu * Mathf.Abs(scale.x) / pieceSize), 1, 30);
        int ny = Mathf.Clamp(Mathf.RoundToInt(rect.height / ppu * Mathf.Abs(scale.y) / pieceSize), 1, 30);
        float w = rect.width / nx, h = rect.height / ny;

        pieces = new SpriteRenderer[nx * ny];
        velocities = new Vector2[nx * ny];
        spins = new float[nx * ny];

        for (int y = 0; y < ny; y++)
        for (int x = 0; x < nx; x++)
        {
            int i = y * nx + x;
            // Кусочек показывает свою часть исходной картинки
            Rect part = new Rect(rect.x + x * w, rect.y + y * h, w, h);
            part.width = Mathf.Min(part.width, sprite.texture.width - part.x);
            part.height = Mathf.Min(part.height, sprite.texture.height - part.y);

            SpriteRenderer piece = new GameObject("Piece").AddComponent<SpriteRenderer>();
            piece.sprite = Sprite.Create(sprite.texture, part, new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
            piece.sharedMaterial = source.sharedMaterial;
            piece.color = source.color;
            piece.sortingLayerID = source.sortingLayerID;
            piece.sortingOrder = source.sortingOrder + 5;

            Vector3 local = new Vector3(((x + 0.5f) * w - sprite.pivot.x) / ppu, ((y + 0.5f) * h - sprite.pivot.y) / ppu, 0);
            piece.transform.SetParent(transform, false);
            piece.transform.position = source.transform.TransformPoint(local);
            piece.transform.rotation = source.transform.rotation;
            piece.transform.localScale = scale;

            // Летит от центра, плюс общий толчок и немного случайности
            Vector2 away = piece.transform.position - source.transform.position;
            pieces[i] = piece;
            velocities[i] = push + away * 4f + Random.insideUnitCircle * 3f;
            spins[i] = Random.Range(-360f, 360f);
        }
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Life)
        {
            Destroy(gameObject);
            return;
        }

        float alpha = Mathf.Clamp01((Life - age) / (Life * 0.4f)); // под конец растворяется
        for (int i = 0; i < pieces.Length; i++)
        {
            velocities[i].y -= Gravity * Time.deltaTime;
            Vector3 p = pieces[i].transform.position + (Vector3)velocities[i] * Time.deltaTime;
            if (p.y < FloorY && velocities[i].y < 0) // отскок от земли
            {
                p.y = FloorY;
                velocities[i] = new Vector2(velocities[i].x * 0.6f, velocities[i].y * -0.35f);
                spins[i] *= 0.5f;
            }
            pieces[i].transform.position = p;
            pieces[i].transform.Rotate(0, 0, spins[i] * Time.deltaTime);

            Color c = pieces[i].color;
            c.a = alpha;
            pieces[i].color = c;
        }
    }

    void OnDestroy()
    {
        if (pieces == null) return;
        foreach (SpriteRenderer piece in pieces)
            if (piece) Destroy(piece.sprite); // созданные спрайты сами не удаляются
    }
}
