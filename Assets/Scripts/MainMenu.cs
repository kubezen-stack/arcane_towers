using System.Collections;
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

    [Header("Hero (bottom-left, animated)")]
    [SerializeField] private Sprite[] heroFrames;
    [SerializeField] private float heroFps = 8f;
    [SerializeField] private float heroSize = 360f;

    [Header("Carousel")]
    [SerializeField] private float cardSpacing = 440f;
    [SerializeField] private float smoothTime = 0.22f;

    [Header("Menu UI sprites (optional, fall back to plain colors)")]
    [SerializeField] private Sprite menuBackground;
    [SerializeField] private Sprite titlePlate;
    [SerializeField] private Sprite arrowLeft;
    [SerializeField] private Sprite arrowRight;
    [SerializeField] private Sprite btnEasy;
    [SerializeField] private Sprite btnNormal;
    [SerializeField] private Sprite btnHard;
    [SerializeField] private Sprite btnPlay;
    [SerializeField] private Sprite namePlate;

    [Header("Sound")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 0.8f;

    [Header("Deck screen")]
    [SerializeField] private List<CardData> allCards = new List<CardData>();

    private static readonly Color Gold = new Color(1f, 0.82f, 0.35f, 1f);
    private static readonly Color Dim = new Color(0.5f, 0.5f, 0.5f, 1f);
    private readonly List<Image> diffButtons = new List<Image>();

    private int selected;
    private float carouselX, carouselVel;
    private RectTransform carousel, sparkleRoot;
    private readonly List<RectTransform> cards = new List<RectTransform>();
    private readonly List<CanvasGroup> cardGroups = new List<CanvasGroup>();
    private Image bgImg, heroImg;
    private Button leftBtn, rightBtn;
    private TMP_Text nameText;
    private Color targetTint = Color.white;

    private const int MaxSparkles = 40;
    private readonly List<Image> sparkles = new List<Image>();
    private readonly List<Vector4> sparkData = new List<Vector4>();
    private Color sparkColor = Color.white;
    private int sparkCount;
    private float heroTimer;
    private AudioSource sfx;
    private bool starting;

    private const float TabBarHeight = 150f;
    private GameObject battlePage, deckPanel;
    private int currentTab;
    private readonly List<Image> tabImgs = new List<Image>();
    private readonly List<TMP_Text> tabTexts = new List<TMP_Text>();
    private TMP_Text deckCounter;
    private readonly List<CardData> picked = new List<CardData>();
    private readonly List<Image> tileBorders = new List<Image>();
    private readonly List<CanvasGroup> tileGroups = new List<CanvasGroup>();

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

        // ---- background: one picture, covers the whole screen, softly tinted per arena
        bgImg = NewImage("Bg", root, Color.white);
        bgImg.raycastTarget = false;
        if (menuBackground != null)
        {
            bgImg.sprite = menuBackground;
            RectTransform br = bgImg.rectTransform;
            br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f);
            var fitter = bgImg.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = menuBackground.rect.width / menuBackground.rect.height;
        }
        else
        {
            Stretch(bgImg.rectTransform);
        }

        sparkleRoot = NewRect("Sparkles", root); Stretch(sparkleRoot);
        BuildSparkles();

        // pages: the battle page sits above the bottom tab bar
        bool hasDeck = allCards.Count >= DeckSelection.DeckSize;
        float tabH = hasDeck ? TabBarHeight : 0f;
        RectTransform page = NewRect("BattlePage", root);
        page.anchorMin = Vector2.zero; page.anchorMax = Vector2.one;
        page.offsetMin = new Vector2(0, tabH); page.offsetMax = Vector2.zero;
        battlePage = page.gameObject;


        // ---- hero (behind the UI, bottom-left next to PLAY)
        heroImg = NewImage("Hero", page, Color.white);
        heroImg.raycastTarget = false;
        heroImg.preserveAspect = true;
        RectTransform hr = heroImg.rectTransform;
        hr.anchorMin = hr.anchorMax = new Vector2(0, 0);
        hr.pivot = new Vector2(0, 0);
        hr.anchoredPosition = new Vector2(10, 20);
        if (heroFrames != null && heroFrames.Length > 0) SetHeroFrame(0);
        else heroImg.enabled = false;

        // ---- title plate (top)
        RectTransform tp = NewRect("TitlePlate", page);
        tp.anchorMin = tp.anchorMax = new Vector2(0.5f, 1f);
        tp.pivot = new Vector2(0.5f, 1f);
        tp.sizeDelta = new Vector2(860, 318);
        tp.anchoredPosition = new Vector2(0, -30);
        Image tpImg = tp.gameObject.AddComponent<Image>();
        tpImg.raycastTarget = false;
        tpImg.preserveAspect = true;
        Skin(tpImg, titlePlate, new Color(0f, 0f, 0f, 0.35f));
        TMP_Text title = NewLabel("Title", tp, "ARCANE TOWERS", 80, Gold);
        FitText(title, 40, 80);
        Stretch(title.rectTransform);
        title.rectTransform.offsetMin = new Vector2(190, 90);   // keep text inside the plate
        title.rectTransform.offsetMax = new Vector2(-190, -90);

        TMP_Text sub = NewLabel("Sub", page, "CHOOSE YOUR ARENA", 48, Color.white);
        PlaceTop(sub.rectTransform, -400, 80);

        // ---- arena carousel
        RectTransform viewport = NewRect("Viewport", page);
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

        // ---- arena name plate + arrows
        RectTransform np = NewRect("NamePlate", page);
        np.anchorMin = np.anchorMax = new Vector2(0.5f, 0.5f);
        np.sizeDelta = new Vector2(580, 120);
        np.anchoredPosition = new Vector2(0, -190);
        Image npImg = np.gameObject.AddComponent<Image>();
        npImg.raycastTarget = false;
        npImg.preserveAspect = true;
        Skin(npImg, namePlate, new Color(0f, 0f, 0f, 0.45f));
        nameText = NewLabel("ArenaName", np, "", 56, Color.white);
        FitText(nameText, 28, 56);
        Stretch(nameText.rectTransform);
        nameText.rectTransform.offsetMin = new Vector2(70, 15);
        nameText.rectTransform.offsetMax = new Vector2(-70, -15);

        leftBtn = NewArrow("Left", page, arrowLeft, "<", new Vector2(-400, -190), () => Select(selected - 1));
        rightBtn = NewArrow("Right", page, arrowRight, ">", new Vector2(400, -190), () => Select(selected + 1));

        // ---- difficulty (above the bottom zone)
        TMP_Text dl = NewLabel("DiffLabel", page, "DIFFICULTY", 44, Color.white);
        dl.rectTransform.anchorMin = dl.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        dl.rectTransform.sizeDelta = new Vector2(500, 70);
        dl.rectTransform.anchoredPosition = new Vector2(0, 565);
        string[] names = { "EASY", "NORMAL", "HARD" };
        Sprite[] diffSprites = { btnEasy, btnNormal, btnHard };
        Color[] diffFallback = { new Color(0.25f, 0.65f, 0.25f), new Color(0.9f, 0.5f, 0.1f), new Color(0.8f, 0.2f, 0.2f) };
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            RectTransform rt = NewRect("Diff" + i, page);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(300, 162);
            rt.anchoredPosition = new Vector2((i - 1) * 320, 470);
            Image img = rt.gameObject.AddComponent<Image>();
            img.preserveAspect = true;
            Skin(img, diffSprites[i], diffFallback[i]);
            Button b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => SetDifficulty((AIDifficulty)idx));
            TMP_Text t = NewLabel("Label", rt, names[i], 46, Color.white);
            Stretch(t.rectTransform);
            diffButtons.Add(img);
        }
        SetDifficulty(DifficultySelection.Current);

        // ---- PLAY (bottom-right, hero stands on the left)
        RectTransform play = NewRect("Play", page);
        play.anchorMin = play.anchorMax = new Vector2(1, 0);
        play.pivot = new Vector2(1, 0);
        play.sizeDelta = new Vector2(560, 170);
        play.anchoredPosition = new Vector2(-40, 30);
        Image playImg = play.gameObject.AddComponent<Image>();
        playImg.preserveAspect = true;
        Skin(playImg, btnPlay, new Color(0.9f, 0.5f, 0.1f, 1f));
        Button pb = play.gameObject.AddComponent<Button>();
        pb.targetGraphic = playImg;
        pb.onClick.AddListener(Play);
        TMP_Text pt = NewLabel("Label", play, "PLAY", 90, Color.white);
        Stretch(pt.rectTransform);

        if (hasDeck) BuildDeckUI(root, tabH);   // deck page + bottom tabs

        // click sound on every button (also the ones on the hidden deck page)
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            b.onClick.AddListener(PlayClick);

        carouselX = -selected * cardSpacing;
        ApplyArena(selected, true);
    }

    private void Update()
    {
        if (arenas.Count == 0 || carousel == null) return;

        if (currentTab != 0) return;   // deck tab: only the deck page is active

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

        bgImg.color = Color.Lerp(bgImg.color, targetTint, Time.deltaTime * 4f);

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
        Sprite[] diffSprites = { btnEasy, btnNormal, btnHard };
        Color[] diffFallback = { new Color(0.25f, 0.65f, 0.25f), new Color(0.9f, 0.5f, 0.1f), new Color(0.8f, 0.2f, 0.2f) };
        for (int i = 0; i < diffButtons.Count; i++)
        {
            bool on = i == (int)d;
            Color baseCol = diffSprites[i] != null ? Color.white : diffFallback[i];
            diffButtons[i].color = on ? baseCol : baseCol * Dim;
            diffButtons[i].color = new Color(diffButtons[i].color.r, diffButtons[i].color.g, diffButtons[i].color.b, 1f);
            diffButtons[i].rectTransform.localScale = Vector3.one * (on ? 1.1f : 0.95f);
        }
    }

    private void ApplyArena(int i, bool instant)
    {
        ArenaData a = arenas[i];
        nameText.text = a.displayName;
        if (leftBtn) leftBtn.interactable = i > 0;
        if (rightBtn) rightBtn.interactable = i < arenas.Count - 1;

        // background keeps its own colors, only a soft arena tint on top
        targetTint = Color.Lerp(Color.white, a.groundTint, 0.4f);
        targetTint.a = 1f;
        if (instant) bgImg.color = targetTint;

        sparkColor = a.sparkleColor;
        sparkCount = Mathf.Min(a.sparkleCount > 0 ? a.sparkleCount : 12, MaxSparkles);
    }

    private void PlayClick()
    {
        if (clickClip != null && sfx != null) sfx.PlayOneShot(clickClip, clickVolume);
    }

    private void Play()
    {
        if (starting) return;
        starting = true;
        ArenaSelection.Current = arenas[selected];
        StartCoroutine(LoadGameAfterClick());
    }

    // small delay so the click sound is not cut off by the scene change
    private IEnumerator LoadGameAfterClick()
    {
        yield return new WaitForSecondsRealtime(clickClip != null ? 0.18f : 0f);
        SceneManager.LoadScene(gameScene);
    }

    private void SetHeroFrame(int i)
    {
        Sprite s = heroFrames[i];
        if (s == null) return;
        heroImg.sprite = s;
        float aspect = s.rect.width / s.rect.height;
        heroImg.rectTransform.sizeDelta = new Vector2(heroSize * aspect, heroSize);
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

    // ---------------- deck page + tabs ----------------

    private void BuildDeckUI(RectTransform root, float tabH)
    {
        DeckSelection.Load(allCards);
        if (!DeckSelection.IsValid) DeckSelection.Cards = allCards.GetRange(0, DeckSelection.DeckSize);
        picked.Clear();
        picked.AddRange(DeckSelection.Cards);

        // deck page (same area as the battle page)
        RectTransform panel = NewRect("DeckPage", root);
        panel.anchorMin = Vector2.zero; panel.anchorMax = Vector2.one;
        panel.offsetMin = new Vector2(0, tabH); panel.offsetMax = Vector2.zero;
        Image dim = panel.gameObject.AddComponent<Image>();
        dim.color = new Color(0.03f, 0.04f, 0.1f, 0.9f);
        deckPanel = panel.gameObject;

        TMP_Text title = NewLabel("DeckTitle", panel, "YOUR DECK", 90, Gold);
        PlaceTop(title.rectTransform, -110, 140);
        deckCounter = NewLabel("DeckCounter", panel, "", 46, Color.white);
        PlaceTop(deckCounter.rectTransform, -220, 80);

        for (int i = 0; i < allCards.Count; i++)
        {
            int index = i;
            CardData card = allCards[i];
            int col = i % 3, row = i / 3;   // up to 9 cards fit (3 x 3)

            RectTransform tile = NewRect("Tile" + i, panel);
            tile.anchorMin = tile.anchorMax = new Vector2(0.5f, 0.5f);
            tile.sizeDelta = new Vector2(290, 360);
            tile.anchoredPosition = new Vector2((col - 1) * 320, 400 - row * 390);
            tileGroups.Add(tile.gameObject.AddComponent<CanvasGroup>());

            Image border = NewImage("Border", tile, Color.clear);
            border.raycastTarget = false;
            border.rectTransform.anchorMin = Vector2.zero; border.rectTransform.anchorMax = Vector2.one;
            border.rectTransform.offsetMin = new Vector2(-8, -8); border.rectTransform.offsetMax = new Vector2(8, 8);
            tileBorders.Add(border);

            Image bg = NewImage("Bg", tile, new Color(0.12f, 0.14f, 0.24f, 1f));
            Stretch(bg.rectTransform);
            Button b = tile.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => ToggleCard(index));

            Image icon = NewImage("Icon", tile, Color.white);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            icon.sprite = card.icon;
            icon.enabled = card.icon != null;
            SetAnchors(icon.rectTransform, new Vector2(0.08f, 0.38f), new Vector2(0.92f, 0.96f));

            TMP_Text nm = NewLabel("Name", tile, card.displayName, 40, Color.white);
            FitText(nm, 22, 40);
            SetAnchors(nm.rectTransform, new Vector2(0.02f, 0.2f), new Vector2(0.98f, 0.38f));

            string kind = card.type == CardType.Spell ? "SPELL" : "TROOP";
            TMP_Text info = NewLabel("Info", tile, "<color=#FFD35A>" + card.cost + " \u25CF</color>  <size=70%>" + kind + "</size>", 34, Color.white);
            SetAnchors(info.rectTransform, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.2f));
        }

        // bottom tab bar (always visible)
        RectTransform bar = NewRect("TabBar", root);
        bar.anchorMin = new Vector2(0, 0); bar.anchorMax = new Vector2(1, 0);
        bar.pivot = new Vector2(0.5f, 0);
        bar.sizeDelta = new Vector2(0, tabH);
        bar.anchoredPosition = Vector2.zero;
        Image barBg = bar.gameObject.AddComponent<Image>();
        barBg.color = new Color(0.04f, 0.05f, 0.1f, 0.97f);

        string[] tabNames = { "BATTLE", "DECK" };
        for (int i = 0; i < 2; i++)
        {
            int idx = i;
            RectTransform t = NewRect("Tab" + i, bar);
            t.anchorMin = t.anchorMax = new Vector2(0.5f, 0.5f);
            t.sizeDelta = new Vector2(480, 112);
            t.anchoredPosition = new Vector2((i == 0 ? -250 : 250), 0);
            Image ti = t.gameObject.AddComponent<Image>();
            ti.preserveAspect = true;
            Skin(ti, namePlate, new Color(0.15f, 0.15f, 0.3f, 1f));
            Button tb = t.gameObject.AddComponent<Button>();
            tb.targetGraphic = ti;
            tb.transition = Selectable.Transition.None;
            tb.onClick.AddListener(() => ShowTab(idx));
            TMP_Text tt = NewLabel("Label", t, tabNames[i], 54, Color.white);
            Stretch(tt.rectTransform);
            tabImgs.Add(ti);
            tabTexts.Add(tt);
        }

        RefreshDeckUI();
        deckPanel.SetActive(false);   // start on the BATTLE tab
        UpdateTabLook();
    }

    private void ShowTab(int tab)
    {
        if (tab == currentTab && battlePage.activeSelf == (tab == 0)) { UpdateTabLook(); return; }

        // leaving the deck needs exactly 6 cards
        if (currentTab == 1 && tab == 0 && picked.Count != DeckSelection.DeckSize)
        {
            deckCounter.text = "CHOOSE EXACTLY " + DeckSelection.DeckSize + " CARDS FIRST";
            deckCounter.color = new Color(1f, 0.4f, 0.3f);
            return;
        }

        currentTab = tab;
        battlePage.SetActive(tab == 0);
        deckPanel.SetActive(tab == 1);
        UpdateTabLook();
    }

    private void UpdateTabLook()
    {
        for (int i = 0; i < tabImgs.Count; i++)
        {
            bool on = i == currentTab;
            tabImgs[i].color = on ? Color.white : Dim;
            tabTexts[i].color = on ? Gold : new Color(0.75f, 0.75f, 0.75f, 1f);
        }
    }

    private void ToggleCard(int index)
    {
        CardData card = allCards[index];
        bool full = false;
        if (picked.Contains(card)) picked.Remove(card);
        else if (picked.Count < DeckSelection.DeckSize) picked.Add(card);
        else full = true;

        RefreshDeckUI();
        if (picked.Count == DeckSelection.DeckSize)   // a valid deck is saved right away
        {
            DeckSelection.Cards = new List<CardData>(picked);
            DeckSelection.Save();
        }
        if (full)
        {
            deckCounter.text = "DECK IS FULL - TAP A CARD TO REMOVE IT";
            deckCounter.color = new Color(1f, 0.55f, 0.2f);
        }
    }

    private void RefreshDeckUI()
    {
        for (int i = 0; i < allCards.Count; i++)
        {
            bool on = picked.Contains(allCards[i]);
            tileBorders[i].color = on ? Gold : Color.clear;
            tileGroups[i].alpha = on ? 1f : 0.5f;
        }
        bool ready = picked.Count == DeckSelection.DeckSize;
        deckCounter.text = "PICK " + DeckSelection.DeckSize + " CARDS:  " + picked.Count + " / " + DeckSelection.DeckSize;
        deckCounter.color = ready ? new Color(0.5f, 1f, 0.5f) : Color.white;
    }

    private static void SetAnchors(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    // Use the sprite if it is assigned, otherwise a plain color
    private static void Skin(Image img, Sprite s, Color fallback)
    {
        if (s != null) { img.sprite = s; img.color = Color.white; }
        else img.color = fallback;
    }

    private static void FitText(TMP_Text t, float min, float max)
    {
        t.enableAutoSizing = true;
        t.fontSizeMin = min;
        t.fontSizeMax = max;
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

    private Button NewArrow(string name, RectTransform parent, Sprite sprite, string symbol, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(140, 126);
        rt.anchoredPosition = pos;
        Image img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = true;
        Skin(img, sprite, new Color(0f, 0f, 0f, 0.55f));
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(onClick);
        if (sprite == null)
        {
            TMP_Text t = NewLabel("Label", rt, symbol, 90, Gold);
            Stretch(t.rectTransform);
        }
        return b;
    }
}