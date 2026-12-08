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
    private float spellChance = 0.8f;    // як часто бот взагалі розглядає заклинання
    private float fireballMin = 2.0f;    // мінімальна «цінність» цілі для Fireball
    private float healMin = 1.5f;        // мінімальна «цінність» для Heal
    private float defendChance = 0.5f;   // як часто ставить війська на лінію, де тиснуть вороги
    private float timer;
    private bool wantSpell;             // є вигідна ціль для заклинання, але бракує енергії

    private void Start()
    {
        AIDifficulty d = useMenuDifficulty ? DifficultySelection.Current : fallbackDifficulty;
        switch (d)
        {
            case AIDifficulty.Easy:
                thinkInterval = 3.0f; skipChance = 0.35f; energy.RateMultiplier = 0.7f;
                spellChance = 0.4f; fireballMin = 3.0f; healMin = 2.0f; defendChance = 0f; break;
            case AIDifficulty.Hard:
                thinkInterval = 1.0f; skipChance = 0f; energy.RateMultiplier = 1.3f;
                spellChance = 1.0f; fireballMin = 1.3f; healMin = 1.2f; defendChance = 0.85f; break;
            default:
                thinkInterval = 1.5f; skipChance = 0.1f; energy.RateMultiplier = 1.0f;
                spellChance = 0.8f; fireballMin = 1.6f; healMin = 1.5f; defendChance = 0.5f; break;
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
        // 1) заклинання, якщо є вигідна ціль
        bool considerSpell = Random.value < spellChance;
        if (considerSpell && TryCastSpell()) return;

        // є ціль, але не вистачає енергії: не витрачаємо її на війська, накопичуємо під заклинання
        // (інакше енергія ніколи не доходить до 4 і Fireball не кидається)
        if (considerSpell && wantSpell && energy.Current < energy.Max - 1f) return;

        // 2) війська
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
        Transform lane = ChooseLane();

        if (!energy.TrySpend(card.cost)) return;
        UnitFactory.Spawn(unitPrefab, card.unit, Team.Enemy, lane);
        cards.PlayCard(index);
    }

    // ---------- вибір лінії ----------
    private Transform ChooseLane()
    {
        float l = Pressure(leftLane);
        float r = Pressure(rightLane);
        if (Mathf.Abs(l - r) >= 0.5f && Random.value < defendChance)
            return l > r ? leftLane : rightLane;      // захищаємо лінію, де тиснуть
        return Random.value < 0.5f ? leftLane : rightLane;
    }

    private float Pressure(Transform lane)
    {
        float p = 0f;
        foreach (var h in Health.All)
        {
            if (h.IsDead || h.Team != Team.Player || IsBuilding(h)) continue;
            if (Mathf.Abs(h.transform.position.x - lane.position.x) < 1.6f) p += 1f;
        }
        return p;
    }

    // ---------- заклинання ----------
    private bool TryCastSpell()
    {
        wantSpell = false;
        int bestIndex = -1;
        Vector2 bestPoint = Vector2.zero;
        float bestScore = 0f;

        for (int i = 0; i < cards.Hand.Count; i++)
        {
            CardData c = cards.Hand[i];
            if (c.type != CardType.Spell) continue;

            Vector2 point;
            float score = c.effect == SpellEffect.Damage
                ? BestDamagePoint(c, out point)
                : BestHealPoint(c, out point);

            float min = c.effect == SpellEffect.Damage ? fireballMin : healMin;
            if (score < min) continue;
            if (energy.Current < c.cost) { wantSpell = true; continue; }   // ціль є, енергії ще нема
            if (score > bestScore)
            {
                bestScore = score; bestIndex = i; bestPoint = point;
            }
        }

        if (bestIndex < 0) return false;

        CardData card = cards.Hand[bestIndex];
        if (!energy.TrySpend(card.cost)) return false;
        SpellCaster.Cast(card, Team.Enemy, bestPoint);
        cards.PlayCard(bestIndex);
        return true;
    }

    // Fireball: центр скупчення ворожих юнітів (і веж з меншою вагою)
    private float BestDamagePoint(CardData c, out Vector2 best)
    {
        best = Vector2.zero;
        float bestScore = 0f;
        foreach (var centre in Health.All)
        {
            if (centre.IsDead || centre.Team != Team.Player || IsBuilding(centre)) continue;
            Vector2 p = centre.transform.position;

            float score = 0f;
            foreach (var h in Health.All)
            {
                if (h.IsDead || h.Team != Team.Player) continue;
                float dist = Vector2.Distance(p, h.transform.position) - h.BodyRadius;
                if (dist > c.radius) continue;
                score += IsBuilding(h) ? 0.6f * c.buildingDamageMultiplier : 1f;
            }
            if (score > bestScore) { bestScore = score; best = p; }
        }
        return bestScore;
    }

    // Heal: скупчення своїх поранених юнітів (мінімум двоє поранених)
    private float BestHealPoint(CardData c, out Vector2 best)
    {
        best = Vector2.zero;
        float bestScore = 0f;
        foreach (var centre in Health.All)
        {
            if (centre.IsDead || centre.Team != Team.Enemy || IsBuilding(centre)) continue;
            Vector2 p = centre.transform.position;

            float score = 0f;
            int wounded = 0;
            foreach (var h in Health.All)
            {
                if (h.IsDead || h.Team != Team.Enemy || IsBuilding(h)) continue;
                float dist = Vector2.Distance(p, h.transform.position) - h.BodyRadius;
                if (dist > c.radius) continue;

                float missing = h.Max - h.Current;
                if (missing <= h.Max * 0.2f) continue;
                wounded++;
                score += Mathf.Min(missing, c.amount) / c.amount;
            }
            if (wounded >= 2 && score > bestScore) { bestScore = score; best = p; }
        }
        return bestScore;
    }

    private static bool IsBuilding(Health h) => (h.Type & TargetType.Building) != 0;
}