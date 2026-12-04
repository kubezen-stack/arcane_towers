using UnityEngine;

[RequireComponent(typeof(Health))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] private float width = 0.8f;
    [SerializeField] private float height = 0.1f;
    [SerializeField] private float yOffset = 0.6f;

    private static Sprite whiteSprite;

    private Health health;
    private Transform root;
    private Transform fill;
    private SpriteRenderer fillRenderer;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (whiteSprite == null)
            whiteSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0f, 0.5f), 4f);

        root = new GameObject("HealthBar").transform;

        Transform bg = CreatePart("BG", new Color(0f, 0f, 0f, 0.75f), 100).transform;
        bg.localPosition = new Vector3(-(width + 0.06f) / 2f, 0f, 0f);
        bg.localScale = new Vector3(width + 0.06f, height + 0.06f, 1f);

        fillRenderer = CreatePart("Fill", Color.white, 101);
        fill = fillRenderer.transform;
        fill.localPosition = new Vector3(-width / 2f, 0f, 0f);
    }

    private SpriteRenderer CreatePart(string partName, Color color, int order)
    {
        var go = new GameObject(partName);
        go.transform.SetParent(root, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = whiteSprite;
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }

    private void LateUpdate()
    {
        root.position = transform.position + Vector3.up * yOffset;

        float ratio = health.Max > 0f ? Mathf.Clamp01(health.Current / health.Max) : 0f;
        fill.localScale = new Vector3(width * ratio, height, 1f);
        fillRenderer.color = health.Team == Team.Player
            ? new Color(0.3f, 0.6f, 1f)
            : new Color(1f, 0.3f, 0.3f);
    }

    private void OnDestroy()
    {
        if (root != null) Destroy(root.gameObject);
    }
}