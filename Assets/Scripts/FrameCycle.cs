using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FrameCycle : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 8f;

    private SpriteRenderer sr;
    private float t;

    public void Set(Sprite[] newFrames, float newFps)
    {
        frames = newFrames;
        fps = newFps;
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        t = Random.value * 10f;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        sr.sprite = frames[(int)(t * fps) % frames.Length];
        t += Time.deltaTime;
    }
}