using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private List<ArenaData> arenas = new List<ArenaData>();
    [SerializeField] private string gameScene = "Game";

    private readonly List<Image> frames = new List<Image>();
    private int selected;

    private static readonly Color Normal = new Color(0.18f, 0.20f, 0.28f, 1f);
    private static readonly Color Chosen = new Color(1f, 0.78f, 0.25f, 1f);

    private void Start()
    {
        Time.timeScale = 1f;
        if (arenas.Count == 0) { Debug.LogError("Додайте арени в MainMenu", this); return; }

        selected = Mathf.Max(0, arenas.IndexOf(ArenaSelection.Current));
        Build();
        Highlight();
    }

    private void Build()
    {
        var canvasGo = new GameObject("MenuCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        Image bg = NewImage("Background", canvasGo.transform, new Color(0.08f, 0.09f, 0.14f));
        Stretch(bg.rectTransform, 0f, 0f, 1f, 1f);

        Label("Title", canvasGo.transform, "ARCANE TOWERS", 96, 0.05f, 0.86f, 0.95f, 0.96f);
        Label("Sub", canvasGo.transform, "CHOOSE ARENA", 48, 0.05f, 0.80f, 0.95f, 0.85f);

        for (int i = 0; i < arenas.Count; i++)
        {
            int index = i;
            ArenaData a = arenas[i];
            float yMax = 0.78f - i * 0.17f;
            float yMin = yMax - 0.15f;

            Image frame = NewImage("Card_" + a.displayName, canvasGo.transform, Normal);
            Stretch(frame.rectTransform, 0.08f, yMin, 0.92f, yMax);
            frame.gameObject.AddComponent<Button>().onClick.AddListener(() => Select(index));
            frames.Add(frame);

            Image preview = NewImage("Preview", frame.transform, Color.white);
            preview.sprite = a.preview != null ? a.preview : a.groundSprite;
            preview.color = a.preview != null ? Color.white : a.groundTint;
            preview.preserveAspect = true;
            preview.raycastTarget = false;
            Stretch(preview.rectTransform, 0.03f, 0.10f, 0.35f, 0.90f);

            TMP_Text name = Label("Name", frame.transform, a.displayName, 58, 0.38f, 0.10f, 0.97f, 0.90f);
            name.raycastTarget = false;
        }

        Image play = NewImage("Play", canvasGo.transform, new Color(0.2f, 0.65f, 0.3f));
        Stretch(play.rectTransform, 0.2f, 0.05f, 0.8f, 0.15f);
        play.gameObject.AddComponent<Button>().onClick.AddListener(Play);
        Label("PlayText", play.transform, "PLAY", 70, 0f, 0f, 1f, 1f).raycastTarget = false;
    }

    private void Select(int index)
    {
        selected = index;
        Highlight();
    }

    private void Highlight()
    {
        for (int i = 0; i < frames.Count; i++)
            frames[i].color = i == selected ? Chosen : Normal;
    }

    private void Play()
    {
        ArenaSelection.Current = arenas[selected];
        SceneManager.LoadScene(gameScene);
    }

    private static Image NewImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    private static void Stretch(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static TMP_Text Label(string name, Transform parent, string text, float size,
                                  float x0, float y0, float x1, float y1)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        Stretch(t.rectTransform, x0, y0, x1, y1);
        return t;
    }
}