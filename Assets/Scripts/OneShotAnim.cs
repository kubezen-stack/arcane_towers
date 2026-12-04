using UnityEngine;

public class OneShotAnim : MonoBehaviour
{
    private Sprite[] frames;
    private float fps, t;
    private SpriteRenderer sr;

    public static void Spawn(Sprite[] frames, Vector2 pos, float scale = 1f, float fps = 14f)
    {
        if (frames == null || frames.Length == 0) return;
        var go = new GameObject("VFX");
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;
        var a = go.AddComponent<OneShotAnim>();
        a.sr = go.AddComponent<SpriteRenderer>();
        a.sr.sortingOrder = 50;
        a.sr.sprite = frames[0];
        a.frames = frames;
        a.fps = fps;
    }

    private void Update()
    {
        t += Time.deltaTime * fps;
        int i = (int)t;
        if (i >= frames.Length) { Destroy(gameObject); return; }
        sr.sprite = frames[i];
    }
}