using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRoot;
    [SerializeField] private EnergySystem energy;
    [SerializeField] private CardSystem cards;
    [SerializeField] private PlayerController player;

    private RectTransform energyFill;
    private TMP_Text energyText, timerText, nextText;
    private GameObject lanePanel;
    private GameObject spellArea;
    private readonly List<Image> slotImages = new List<Image>();
    private readonly List<Image> slotIcons = new List<Image>();
    private readonly List<TMP_Text> slotTexts = new List<TMP_Text>();

    private static readonly Color Affordable = new Color(0.15f, 0.3f, 0.7f, 0.95f);
    private static readonly Color SpellColor = new Color(0.5f, 0.2f, 0.65f, 0.95f);
    private static readonly Color TooExpensive = new Color(0.25f, 0.25f, 0.25f, 0.95f);
    private static readonly Color Selected = new Color(0.9f, 0.5f, 0.1f, 1f);

    private void Start()
    {
        RectTransform root = NewRect("HUD", canvasRoot);
        Anchor(root, 0, 0, 1, 1);
        root.SetAsFirstSibling();

        RectTransform spellRt = NewRect("SpellTarget", root);
        Anchor(spellRt, 0, 0, 1, 1);
        AddImage(spellRt, new Color(0f, 0f, 0f, 0.12f));
        spellRt.gameObject.AddComponent<SpellTargetArea>().Player = player;
        spellArea = spellRt.gameObject;
        spellArea.SetActive(false);

        RectTransform timerRt = NewRect("Timer", root);
        Anchor(timerRt, 0.70f, 0.94f, 0.98f, 0.99f);
        timerText = AddLabel(timerRt, "4:00", 60, TextAlignmentOptions.Right);

        RectTransform bar = NewRect("EnergyBar", root);
        Anchor(bar, 0.05f, 0.17f, 0.95f, 0.20f);
        AddImage(bar, new Color(0f, 0f, 0f, 0.6f));
        energyFill = NewRect("Fill", bar);
        Anchor(energyFill, 0, 0, 1, 1);
        AddImage(energyFill, new Color(0.75f, 0.3f, 0.95f, 1f));
        energyText = AddLabel(bar, "5 / 10", 44, TextAlignmentOptions.Center);

        RectTransform nextRt = NewRect("Next", root);
        Anchor(nextRt, 0.05f, 0.205f, 0.62f, 0.255f);
        AddImage(nextRt, new Color(0f, 0f, 0f, 0.6f));
        nextText = AddLabel(nextRt, "", 40, TextAlignmentOptions.Left);
        nextText.margin = new Vector4(16, 0, 0, 0);
        nextText.enableAutoSizing = true;
        nextText.fontSizeMin = 24;
        nextText.fontSizeMax = 44;

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            RectTransform rt = NewRect("Card" + i, root);
            Anchor(rt, i * 0.25f + 0.01f, 0.01f, (i + 1) * 0.25f - 0.01f, 0.16f);
            Image img = AddImage(rt, Affordable);
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => player.SelectCard(index));
            slotImages.Add(img);

            RectTransform iconRt = NewRect("Icon", rt);
            Anchor(iconRt, 0.1f, 0.42f, 0.9f, 0.98f);
            Image icon = iconRt.gameObject.AddComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.enabled = false;
            slotIcons.Add(icon);

            TMP_Text lbl = AddLabel(rt, "", 44, TextAlignmentOptions.Center);
            lbl.rectTransform.anchorMax = new Vector2(1f, 0.42f);
            lbl.enableAutoSizing = true;
            lbl.fontSizeMin = 18;
            lbl.fontSizeMax = 40;
            slotTexts.Add(lbl);
        }

        RectTransform lanes = NewRect("Lanes", root);
        Anchor(lanes, 0, 0, 1, 1);
        lanePanel = lanes.gameObject;
        MakeLaneButton(lanes, "LEFT", 0.02f, 0.49f, true);
        MakeLaneButton(lanes, "RIGHT", 0.51f, 0.98f, false);
        lanePanel.SetActive(false);
    }

    private void Update()
    {
        if (energy == null || cards == null || energyFill == null) return;

        energyFill.anchorMax = new Vector2(energy.Current / energy.Max, 1f);
        energyText.text = Mathf.FloorToInt(energy.Current) + " / " + Mathf.RoundToInt(energy.Max);

        if (GameManager.Instance != null)
        {
            int sec = Mathf.CeilToInt(GameManager.Instance.TimeLeft);
            timerText.text = (sec / 60) + ":" + (sec % 60).ToString("00");
        }

        for (int i = 0; i < slotImages.Count && i < cards.Hand.Count; i++)
        {
            CardData card = cards.Hand[i];
            slotTexts[i].text = card.displayName + "\n<size=75%><color=#FFD35A>" + card.cost + " \u25CF</color></size>";
            slotIcons[i].sprite = card.icon;
            slotIcons[i].enabled = card.icon != null;

            Color baseColor = card.type == CardType.Spell ? SpellColor : Affordable;
            slotImages[i].color = i == player.SelectedIndex ? Selected
                                : energy.Current >= card.cost ? baseColor : TooExpensive;
        }

        nextText.text = "NEXT: <color=#FFD35A>" + cards.NextCard.displayName + "</color>";

        bool spell = player.SelectedIsSpell;
        spellArea.SetActive(spell);
        lanePanel.SetActive(player.SelectedIndex >= 0 && !spell);
    }

    private void MakeLaneButton(RectTransform parent, string label, float x0, float x1, bool left)
    {
        RectTransform rt = NewRect(label, parent);
        Anchor(rt, x0, 0.24f, x1, 0.48f);
        Image img = AddImage(rt, new Color(1f, 1f, 1f, 0.18f));
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() => player.PlayOnLane(left));
        AddLabel(rt, label, 60, TextAlignmentOptions.Center);
    }

    private static RectTransform NewRect(string name, RectTransform parent)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    private static void Anchor(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Image AddImage(RectTransform rt, Color color)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return img;
    }

    private static TMP_Text AddLabel(RectTransform parent, string text, float size, TextAlignmentOptions align)
    {
        RectTransform rt = NewRect("Label", parent);
        Anchor(rt, 0, 0, 1, 1);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyles.Bold;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        t.outlineWidth = 0.28f;
        t.outlineColor = new Color32(0, 0, 0, 255);
        return t;
    }
}