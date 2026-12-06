using System;
using System.Collections.Generic;
using UnityEngine;

public class CardSystem : MonoBehaviour
{
    [SerializeField] private List<CardData> deck = new List<CardData>();
    [SerializeField] private bool useSelectedDeck;

    private readonly List<CardData> hand = new List<CardData>();
    private readonly Queue<CardData> queue = new Queue<CardData>();

    public IReadOnlyList<CardData> Hand => hand;
    public CardData NextCard => queue.Peek();

    private void Awake()
    {
        if (useSelectedDeck && DeckSelection.IsValid)
            deck = new List<CardData>(DeckSelection.Cards);

        if (deck.Count != 6)
            Debug.LogError("Колода має містити рівно 6 карт!", this);

        var shuffled = new List<CardData>(deck);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        for (int i = 0; i < shuffled.Count; i++)
        {
            if (i < 4) hand.Add(shuffled[i]);
            else queue.Enqueue(shuffled[i]);
        }
    }

    public void PlayCard(int handIndex)
    {
        CardData played = hand[handIndex];
        hand[handIndex] = queue.Dequeue();
        queue.Enqueue(played);
    }
}