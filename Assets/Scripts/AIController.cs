using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour
{
    [SerializeField] private EnergySystem energy;
    [SerializeField] private CardSystem cards;
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private Transform leftLane;
    [SerializeField] private Transform rightLane;
    [SerializeField] private float thinkInterval = 1.5f;

    private float timer;

    private void Start() { timer = thinkInterval; }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.MatchEnded) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = thinkInterval;
        Think();
    }

    private void Think()
    {
        var options = new List<int>();
        for (int i = 0; i < cards.Hand.Count; i++)
        {
            CardData c = cards.Hand[i];
            if (c.type == CardType.Troop && c.unit != null && energy.Current >= c.cost)
                options.Add(i);
        }
        if (options.Count == 0) return;

        int index = options[Random.Range(0, options.Count)];
        CardData card = cards.Hand[index];
        Transform lane = Random.value < 0.5f ? leftLane : rightLane;

        if (!energy.TrySpend(card.cost)) return;
        UnitFactory.Spawn(unitPrefab, card.unit, Team.Enemy, lane);
        cards.PlayCard(index);
    }
}