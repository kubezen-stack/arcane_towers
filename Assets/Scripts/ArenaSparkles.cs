using UnityEngine;

public class ArenaSparkles : MonoBehaviour
{
    private class Mote
    {
        public Transform t;
        public SpriteRenderer sr;
        public float speed, phase, baseX, size;
    }

    private Mote[] motes;
    private Color color;
    private const float XLimit = 5.4f, YMin = -8f, YMax = 8.5f;
    private static Sprite dot;

    public static void Spawn(Color color, int count)
    {
        if (count <= 0) return;
        var go = new GameObject("ArenaSparkles");
        go.AddComponent<ArenaSparkles>().Init(color, count);
    }

    private static Sprite GetDot()
    {
        if (dot != null) return dot;
        int s = 32;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(s / 2f, s / 2f)) / (s / 2f);
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1, 1, 1, a * a));
            }
        tex.Apply();
        dot = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
        return dot;
    }

    private void Init(Color c, int count)
    {
        color = c;
        motes = new Mote[count];
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Mote");
            go.transform.SetParent(transform, false);
            var m = new Mote
            {
                t = go.transform,
                sr = go.AddComponent<SpriteRenderer>(),
                speed = Random.Range(0.25f, 0.7f),
                phase = Random.Range(0f, 6.28f),
                baseX = Random.Range(-XLimit, XLimit),
                size = Random.Range(0.15f, 0.4f)
            };
            m.sr.sprite = GetDot();
            m.sr.sortingOrder = 5;
            m.t.position = new Vector3(m.baseX, Random.Range(YMin, YMax), 0f);
            m.t.localScale = Vector3.one * m.size;
            motes[i] = m;
        }
    }

    private void Update()
    {
        if (motes == null) return;
        float time = Time.time;
        foreach (var m in motes)
        {
            Vector3 p = m.t.position;
            p.y += m.speed * Time.deltaTime;
            p.x = m.baseX + Mathf.Sin(time * 0.8f + m.phase) * 0.3f;
            if (p.y > YMax) { p.y = YMin; m.baseX = Random.Range(-XLimit, XLimit); }
            m.t.position = p;

            float alpha = 0.35f + 0.35f * Mathf.Sin(time * 2f + m.phase);
            m.sr.color = new Color(color.r, color.g, color.b, Mathf.Clamp01(alpha));
        }
    }
}