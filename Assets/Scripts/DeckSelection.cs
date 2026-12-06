using System.Collections.Generic;
using UnityEngine;

public static class DeckSelection
{
    public const int DeckSize = 6;
    private const string Key = "PlayerDeck";

    public static List<CardData> Cards;

    public static bool IsValid => Cards != null && Cards.Count == DeckSize;

    public static void Save()
    {
        if (!IsValid) return;
        var names = new List<string>();
        foreach (CardData c in Cards) names.Add(c.name);
        PlayerPrefs.SetString(Key, string.Join(",", names));
        PlayerPrefs.Save();
    }

    public static void Load(IList<CardData> all)
    {
        string saved = PlayerPrefs.GetString(Key, "");
        if (string.IsNullOrEmpty(saved)) return;

        var result = new List<CardData>();
        foreach (string n in saved.Split(','))
        {
            CardData found = null;
            foreach (CardData c in all) if (c != null && c.name == n) { found = c; break; }
            if (found != null && !result.Contains(found)) result.Add(found);
        }
        if (result.Count == DeckSize) Cards = result;
    }
}