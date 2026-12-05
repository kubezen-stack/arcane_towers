using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum MatchResult { Victory, Defeat, Draw }

public class ResultScreen : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRoot;
    [SerializeField] private string menuScene = "MainMenu";

    [Header("Sprites")]
    [SerializeField] private Sprite panel;
    [SerializeField] private Sprite bannerGold, bannerRed, bannerBlue;
    [SerializeField] private Sprite iconTrophy, iconShield, iconDraw;
    [SerializeField] private Sprite buttonGreen, buttonGrey;
    [SerializeField] private Sprite starFull, starEmpty;

    private GameObject built;

    public void Show(MatchResult result, int stars, string subtitle)
    {
        if (built != null) Destroy(built);
        built = Build(result, stars, subtitle);
    }

    private GameObject Build(MatchResult result, int stars, string subtitle)
    {
        Color accent = result == MatchResult.Victory ? new Color(1f, 0.85f, 0.35f)
                     : result == MatchResult.Defeat ? new Color(1f, 0.45f, 0.4f)
                     : new Color(0.75f, 0.85f, 1f);
        Sprite banner = result == MatchResult.Victory ? bannerGold : result == MatchResult.Defeat ? bannerRed : bannerBlue;
        Sprite icon = result == MatchResult.Victory ? iconTrophy : result == MatchResult.Defeat ? iconShield : iconDraw;
        string title = result == MatchResult.Victory ? "VICTORY" : result == MatchResult.Defeat ? "DEFEAT" : "DRAW";

        RectTransform root = NewRect("ResultScreen", canvasRoot);
        Stretch(root);
        root.SetAsLastSibling();
        Image dim = root.gameObject.AddComponent<Image>();
        dim.color = new Color(0, 0, 0, 0);
        CanvasGroup rootGroup = root.gameObject.AddComponent<CanvasGroup>();

        RectTransform p = NewRect("Panel", root);
        p.anchorMin = new Vector2(0.05f, 0.08f); p.anchorMax = new Vector2(0.95f, 0.92f);
        p.offsetMin = p.offsetMax = Vector2.zero;
        var fit = p.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = 553f / 863f;
        Image pi = p.gameObject.AddComponent<Image>();
        pi.sprite = panel; pi.raycastTarget = false;

        RectTransform b = NewChild("Banner", p, 0.02f, 0.82f, 0.98f, 0.97f);
        Image bi = b.gameObject.AddComponent<Image>(); bi.sprite = banner; bi.preserveAspect = true; bi.raycastTarget = false;
        TMP_Text tt = NewLabel("Title", b, title, 90, Color.white); Stretch(tt.rectTransform);
        tt.enableAutoSizing = true; tt.fontSizeMin = 30; tt.fontSizeMax = 100;
        tt.margin = new Vector4(70, 0, 70, 0);

        RectTransform ic = NewChild("Icon", p, 0.25f, 0.47f, 0.75f, 0.78f);
        Image ii = ic.gameObject.AddComponent<Image>(); ii.sprite = icon; ii.preserveAspect = true; ii.raycastTarget = false;

        RectTransform st = NewChild("Sub", p, 0.08f, 0.38f, 0.92f, 0.46f);
        TMP_Text sub = NewLabel("Label", st, subtitle, 44, accent); Stretch(sub.rectTransform);
        sub.enableAutoSizing = true; sub.fontSizeMin = 20; sub.fontSizeMax = 46;

        RectTransform[] starRts = new RectTransform[3];
        for (int i = 0; i < 3; i++)
        {
            float x0 = 0.15f + i * 0.25f;
            starRts[i] = NewChild("Star" + i, p, x0, 0.27f, x0 + 0.2f, 0.37f);
            Image si = starRts[i].gameObject.AddComponent<Image>();
            si.sprite = i < stars ? starFull : starEmpty; si.preserveAspect = true; si.raycastTarget = false;
            starRts[i].localScale = Vector3.zero;
        }

        RectTransform again = MakeButton("PlayAgain", p, buttonGreen, "PLAY AGAIN", 0.1f, 0.14f, 0.9f, 0.25f,
            () => { if (GameManager.Instance != null) GameManager.Instance.Restart(); });
        RectTransform menu = MakeButton("Menu", p, buttonGrey, "MENU", 0.1f, 0.03f, 0.9f, 0.14f, GoMenu);
        CanvasGroup btnGroup = p.gameObject.AddComponent<CanvasGroup>();
        btnGroup.alpha = 1f;
        again.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
        menu.gameObject.AddComponent<CanvasGroup>().alpha = 0f;

        StartCoroutine(Animate(root, rootGroup, dim, p, b, ic, starRts, again, menu));
        return root.gameObject;
    }

    private IEnumerator Animate(RectTransform root, CanvasGroup rootGroup, Image dim, RectTransform p, RectTransform banner,
                                RectTransform icon, RectTransform[] stars, RectTransform again, RectTransform menu)
    {
        p.localScale = Vector3.one * 0.6f;
        banner.localScale = Vector3.zero;
        icon.localScale = Vector3.zero;
        CanvasGroup g1 = again.GetComponent<CanvasGroup>();
        CanvasGroup g2 = menu.GetComponent<CanvasGroup>();
        g1.interactable = g2.interactable = false;

        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / 0.35f);
            dim.color = new Color(0, 0, 0, 0.65f * k);
            p.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, EaseOutBack(k));
            yield return null;
        }
        yield return Pop(banner, 0.3f);
        yield return Pop(icon, 0.35f);
        for (int i = 0; i < stars.Length; i++) yield return Pop(stars[i], 0.22f);

        t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            g1.alpha = g2.alpha = Mathf.Clamp01(t / 0.3f);
            yield return null;
        }
        g1.interactable = g2.interactable = true;
    }

    private IEnumerator Pop(RectTransform rt, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.one * EaseOutBack(Mathf.Clamp01(t / time));
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    private void GoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    private RectTransform MakeButton(string name, RectTransform parent, Sprite sprite, string label,
                                     float x0, float y0, float x1, float y1, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rt = NewChild(name, parent, x0, y0, x1, y1);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite; img.preserveAspect = true;
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);
        TMP_Text t = NewLabel("Label", rt, label, 52, Color.white);
        Stretch(t.rectTransform);
        t.enableAutoSizing = true; t.fontSizeMin = 20; t.fontSizeMax = 54;
        return rt;
    }

    private static RectTransform NewRect(string name, RectTransform parent)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    private static RectTransform NewChild(string name, RectTransform parent, float x0, float y0, float x1, float y1)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static TMP_Text NewLabel(string name, RectTransform parent, string text, float size, Color color)
    {
        RectTransform rt = NewRect(name, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        t.outlineWidth = 0.3f;
        t.outlineColor = new Color32(0, 0, 0, 255);
        return t;
    }
}