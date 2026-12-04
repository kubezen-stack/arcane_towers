using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private EnergySystem energy;
    [SerializeField] private CardSystem cards;
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private Transform leftLane;
    [SerializeField] private Transform rightLane;

    public int SelectedIndex { get; private set; } = -1;

    public bool SelectedIsSpell =>
        SelectedIndex >= 0 && cards.Hand[SelectedIndex].type == CardType.Spell;

    private bool MatchEnded => GameManager.Instance != null && GameManager.Instance.MatchEnded;

    public void SelectCard(int index)
    {
        if (MatchEnded) return;
        GameAudio.CardClick();
        SelectedIndex = SelectedIndex == index ? -1 : index;
    }

    public void PlayOnLane(bool left)
    {
        if (MatchEnded || SelectedIndex < 0) return;

        CardData card = cards.Hand[SelectedIndex];
        if (card.type != CardType.Troop || card.unit == null) return;
        if (!energy.TrySpend(card.cost)) return;

        UnitFactory.Spawn(unitPrefab, card.unit, Team.Player, left ? leftLane : rightLane);
        GameAudio.Spawn();
        cards.PlayCard(SelectedIndex);
        SelectedIndex = -1;
    }

    public void CastSpellAt(Vector2 worldPoint)
    {
        if (MatchEnded || SelectedIndex < 0) return;

        CardData card = cards.Hand[SelectedIndex];
        if (card.type != CardType.Spell) return;
        if (!energy.TrySpend(card.cost)) return;

        SpellCaster.Cast(card, Team.Player, worldPoint);
        cards.PlayCard(SelectedIndex);
        SelectedIndex = -1;
    }
}