using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private List<ArenaData> arenas = new List<ArenaData>();
    [SerializeField] private string gameScene = "Game";

    [Header("Hero (left, animated)")]
    [SerializeField] private Sprite[] heroFrames;
    [SerializeField] private float heroFps = 8f;
    [SerializeField] private float heroHeight = 640f;

    [Header("Carousel")]
    [SerializeField] private float cardSpacing = 440f;
    [SerializeField] private float smoothTime = 0.22f;

    private static readonly Color Gold = new Color(1f, 0.82f, 0.35f, 1f);
    private readonly List<Image> diffButtons = new List<Image>();

    private int selected;
    private float carouselX, carouselVel;
    private RectTransform carousel, sparkleRoot;
    private readonly List<RectTransform> cards = new List<RectTransform>();
    private readonly List<CanvasGroup> cardGroups = new List<CanvasGroup>();
    private Image bgBack, bgFront, heroImg;
    private Button leftBtn, rightBtn;
    private TMP_Text nameText;
    private float fade = 1f;
    private Color targetTint = Color.white;

    private const int MaxSparkles = 40;
    private readonly List<Image> sparkles = new List<Image>();
    private readonly List<Vector4> sparkData = new List<Vector4>();
    private Color sparkColor = Color.white;
    private int sparkCount;
    private float heroTimer;

    private void Start()
    {
        if (arenas.Count == 0) { Debug.LogError("MainMenu: no arenas assigned"); return; }
        if (ArenaSelection.Current != null && arenas.Contains(ArenaSelection.Current))
            selected = arenas.IndexOf(ArenaSelection.Current);

        Canvas canvas = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        RectTransform root = canvas.GetComponent<RectTransform>();

        bgBack = NewImage("BgBack", root, Color.white); Stretch(bgBack.rectTransform);
        bgFront = NewImage("BgFront", root, new Color(1, 1, 1, 0)); Stretch(bgFront.rectTransform);
        bgBack.raycastTarget = false; bgFront.raycastTarget = false;

        sparkleRoot = NewRect("Sparkles", root); Stretch(sparkleRoot);
        BuildSparkles();

        heroImg = NewImage("Hero", root, Color.white);
        heroImg.raycastTarget = false;
        heroImg.preserveAspect = true;
        RectTransform hr = heroImg.rectTransform;
        hr.anchorMin = hr.anchorMax = new Vector2(0, 0);
        hr.pivot = new Vector2(0, 0);
        hr.anchoredPosition = new Vector2(10, 150);
        if (heroFrames != null && heroFrames.Length > 0) SetHeroFrame(0);
        else heroImg.enabled = false;

        TMP_Text title = NewLabel("Title", root, "ARCANE TOWERS", 110, Gold);
        PlaceTop(title.rectTransform, -150, 200);
        TMP_Text sub = NewLabel("Sub", root, "CHOOSE YOUR ARENA", 48, Color.white);
        PlaceTop(sub.rectTransform, -280, 80);

        RectTransform viewport = NewRect("Viewport", root);
        viewport.anchorMin = viewport.anchorMax = new Vector2(0.5f, 0.5f);
        viewport.sizeDelta = new Vector2(1080, 560);
        viewport.anchoredPosition = new Vector2(0, 170);
        carousel = NewRect("Carousel", viewport);
        carousel.anchorMin = carousel.anchorMax = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < arenas.Count; i++)
        {
            int index = i;
            RectTransform rt = NewRect("Card" + i, carousel);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(400, 500);
            rt.anchoredPosition = new Vector2(i * cardSpacing, 0);
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = arenas[i].preview;
            img.preserveAspect = true;
            Button b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => Select(index));
            cards.Add(rt);
            cardGroups.Add(rt.gameObject.AddComponent<CanvasGroup>());
        }

        nameText = NewLabel("ArenaName", root, "", 72, Color.white);
        nameText.rectTransform.anchorMin = nameText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        nameText.rectTransform.sizeDelta = new Vector2(560, 100);
        nameText.rectTransform.anchoredPosition = new Vector2(0, -190);
        leftBtn = NewArrow("Left", root, "<", new Vector2(-380, -190), () => Select(selected - 1));
        rightBtn = NewArrow("Right", root, ">", new Vector2(380, -190), () => Select(selected + 1));

        RectTransform play = NewRect("Play", root);
        play.anchorMin = play.anchorMax = new Vector2(1, 0);
        play.pivot = new Vector2(1, 0);
        play.sizeDelta = new Vector2(440, 160);
        play.anchoredPosition = new Vector2(-50, 200);
        Image playImg = play.gameObject.AddComponent<Image>();
        playImg.color = new Color(0.9f, 0.5f, 0.1f, 1f);
        Button pb = play.gameObject.AddComponent<Button>();
        pb.targetGraphic = playImg;
        pb.onClick.AddListener(Play);
        TMP_Text pt = NewLabel("Label", play, "PLAY", 80, Color.white);
        Stretch(pt.rectTransform);

        TMP_Text dl = NewLabel("DiffLabel", root, "DIFFICULTY", 44, Color.white);
        dl.rectTransform.anchorMin = dl.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        dl.rectTransform.sizeDelta = new Vector2(500, 70);
        dl.rectTransform.anchoredPosition = new Vector2(0, -330);
        string[] names = { "EASY", "NORMAL", "HARD" };
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            RectTransform rt = NewRect("Diff" + i, root);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(280, 100);
            rt.anchoredPosition = new Vector2((i - 1) * 300, -420);
            Image img = rt.gameObject.AddComponent<Image>();
            Button b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(() => SetDifficulty((AIDifficulty)idx));
            TMP_Text t = NewLabel("Label", rt, names[i], 46, Color.white);
            Stretch(t.rectTransform);
            diffButtons.Add(img);
        }
        SetDifficulty(DifficultySelection.Current);

        carouselX = -selected * cardSpacing;
        ApplyArena(selected, true);
    }

    private void Update()
    {
        if (arenas.Count == 0 || carousel == null) return;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) Select(selected - 1);
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) Select(selected + 1);
            if (Keyboard.current.enterKey.wasPressedThisFrame) Play();
        }

        float target = -selected * cardSpacing;
        carouselX = Mathf.SmoothDamp(carouselX, target, ref carouselVel, smoothTime);
        carousel.anchoredPosition = new Vector2(carouselX, 0);
        for (int i = 0; i < cards.Count; i++)
        {
            float d = Mathf.Clamp01(Mathf.Abs(i * cardSpacing + carouselX) / cardSpacing);
            cards[i].localScale = Vector3.one * Mathf.Lerp(1f, 0.68f, d);
            cardGroups[i].alpha = Mathf.Lerp(1f, 0.4f, d);
        }

        if (fade < 1f)
        {
            fade = Mathf.Min(1f, fade + Time.deltaTime / 0.45f);
            Color c = targetTint; c.a = fade;
            bgFront.color = c;
            if (fade >= 1f)
            {
                bgBack.sprite = bgFront.sprite; bgBack.type = bgFront.type;
                bgBack.color = targetTint;
                bgFront.color = new Color(1, 1, 1, 0);
            }
        }

        UpdateSparkles();

        if (heroFrames != null && heroFrames.Length > 0)
        {
            heroTimer += Time.deltaTime;
            SetHeroFrame((int)(heroTimer * heroFps) % heroFrames.Length);
        }
    }

    private void Select(int index)
    {
        index = Mathf.Clamp(index, 0, arenas.Count - 1);
        if (index == selected) return;
        selected = index;
        ApplyArena(selected, false);
    }

    private void SetDifficulty(AIDifficulty d)
    {
        DifficultySelection.Current = d;
        for (int i = 0; i < diffButtons.Count; i++)
            diffButtons[i].color = i == (int)d ? new Color(0.9f, 0.5f, 0.1f, 1f) : new Color(0f, 0f, 0f, 0.55f);
    }

    private void ApplyArena(int i, bool instant)
    {
        ArenaData a = arenas[i];
        nameText.text = a.displayName;
        if (leftBtn) leftBtn.interactable = i > 0;
        if (rightBtn) rightBtn.interactable = i < arenas.Count - 1;

        targetTint = a.groundTint * a.lightColor * 0.62f;
        targetTint.a = 1f;
        bool tile = a.groundSprite != null && a.groundSprite.rect.width <= 128f;
        bgFront.sprite = a.groundSprite;
        bgFront.type = tile ? Image.Type.Tiled : Image.Type.Simple;
        if (instant)
        {
            bgBack.sprite = a.groundSprite; bgBack.type = bgFront.type;
            bgBack.color = targetTint; bgFront.color = new Color(1, 1, 1, 0);
            fade = 1f;
        }
        else
        {
            fade = 0f;
            bgFront.color = new Color(targetTint.r, targetTint.g, targetTint.b, 0f);
        }

        sparkColor = a.sparkleColor;
        sparkCount = Mathf.Min(a.sparkleCount > 0 ? a.sparkleCount : 12, MaxSparkles);
    }

    private void Play()
    {
        ArenaSelection.Current = arenas[selected];
        SceneManager.LoadScene(gameScene);
    }

    private void SetHeroFrame(int i)
    {
        Sprite s = heroFrames[i];
        if (s == null) return;
        heroImg.sprite = s;
        float aspect = s.rect.width / s.rect.height;
        heroImg.rectTransform.sizeDelta = new Vector2(heroHeight * aspect, heroHeight);
    }

    private void BuildSparkles()
    {
        Sprite dot = MakeDot();
        for (int i = 0; i < MaxSparkles; i++)
        {
            Image img = NewImage("S" + i, sparkleRoot, Color.clear);
            img.sprite = dot; img.raycastTarget = false;
            img.rectTransform.anchorMin = img.rectTransform.anchorMax = Vector2.zero;
            float size = Random.Range(14f, 34f);
            img.rectTransform.sizeDelta = new Vector2(size, size);
            sparkles.Add(img);
            sparkData.Add(new Vector4(Random.Range(0f, 1080f), Random.Range(0f, 1920f), Random.Range(40f, 120f), Random.value * 6.28f));
        }
    }

    private void UpdateSparkles()
    {
        for (int i = 0; i < sparkles.Count; i++)
        {
            Vector4 d = sparkData[i];
            d.y += d.z * Time.deltaTime;
            if (d.y > 1960f) { d.y = -30f; d.x = Random.Range(0f, 1080f); }
            sparkData[i] = d;
            bool on = i < sparkCount;
            float pulse = 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(Time.time * 1.6f + d.w));
            Color target = on ? new Color(sparkColor.r, sparkColor.g, sparkColor.b, pulse * 0.9f) : Color.clear;
            sparkles[i].color = Color.Lerp(sparkles[i].color, target, Time.deltaTime * 6f);
            sparkles[i].rectTransform.anchoredPosition = new Vector2(d.x + Mathf.Sin(Time.time * 0.8f + d.w) * 25f, d.y);
        }
    }

    private static Sprite MakeDot()
    {
        int n = 16;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dd = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float al = Mathf.Clamp01(1f - dd); al *= al;
                t.SetPixel(x, y, new Color(1, 1, 1, al));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
    }

    private static RectTransform NewRect(string name, RectTransform parent)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    private static Image NewImage(string name, RectTransform parent, Color color)
    {
        RectTransform rt = NewRect(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return img;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    private static void PlaceTop(RectTransform rt, float y, float height)
    {
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(0, height);
        rt.anchoredPosition = new Vector2(0, y);
    }

    private static TMP_Text NewLabel(string name, RectTransform parent, string text, float size, Color color)
    {
        RectTransform rt = NewRect(name, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        t.outlineWidth = 0.28f;
        t.outlineColor = new Color32(0, 0, 0, 255);
        return t;
    }

    private Button NewArrow(string name, RectTransform parent, string symbol, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(130, 130);
        rt.anchoredPosition = pos;
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.55f);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(onClick);
        TMP_Text t = NewLabel("Label", rt, symbol, 90, Gold);
        Stretch(t.rectTransform);
        return b;
    }
}