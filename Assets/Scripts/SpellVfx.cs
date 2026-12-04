using UnityEngine;

public class SpellVfx : MonoBehaviour
{
    private static Sprite circle;

    private SpriteRenderer sr;
    private Color color;
    private float radius;
    private float life;
    private const float Duration = 0.5f;

    public static void Play(Vector2 position, float radius, Color color)
    {
        var go = new GameObject("SpellVfx");
        go.transform.position = position;
        go.AddComponent<SpellVfx>().Setup(radius, color);
    }

    private void Setup(float r, Color c)
    {
        radius = r;
        color = c;
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircle();
        sr.sortingOrder = 50;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        life += Time.deltaTime;
        float t = Mathf.Clamp01(life / Duration);

        transform.localScale = Vector3.one * radius * 2f * (0.3f + 0.7f * t);
        sr.color = new Color(color.r, color.g, color.b, (1f - t) * 0.6f);

        if (t >= 1f) Destroy(gameObject);
    }

    private static Sprite GetCircle()
    {
        if (circle != null) return circle;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(size / 2f - d)));
        }
        tex.Apply();
        circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return circle;
    }
}