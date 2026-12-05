using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour
{
    [SerializeField] private EnergySystem energy;
    [SerializeField] private CardSystem cards;
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private Transform leftLane;
    [SerializeField] private Transform rightLane;

    [Header("Difficulty")]
    [SerializeField] private bool useMenuDifficulty = true;
    [SerializeField] private AIDifficulty fallbackDifficulty = AIDifficulty.Normal;

    private float thinkInterval = 1.5f;
    private float skipChance = 0.1f;
    private float timer;

    private void Start()
    {
        AIDifficulty d = useMenuDifficulty ? DifficultySelection.Current : fallbackDifficulty;
        switch (d)
        {
            case AIDifficulty.Easy:
                thinkInterval = 3.0f; skipChance = 0.35f; energy.RateMultiplier = 0.7f; break;
            case AIDifficulty.Hard:
                thinkInterval = 1.0f; skipChance = 0.0f; energy.RateMultiplier = 1.3f; break;
            default:
                thinkInterval = 1.5f; skipChance = 0.1f; energy.RateMultiplier = 1.0f; break;
        }
        timer = thinkInterval;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.MatchEnded) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = thinkInterval;
        if (Random.value < skipChance) return;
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