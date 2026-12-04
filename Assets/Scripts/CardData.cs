using UnityEngine;

public enum CardType { Troop, Spell }
public enum SpellEffect { Damage, Heal }

[CreateAssetMenu(fileName = "NewCard", menuName = "Arcane Towers/Card Data")]
public class CardData : ScriptableObject
{
    public string displayName = "Warrior";
    public int cost = 3;
    public CardType type = CardType.Troop;
    public Sprite icon;

    [Header("Військо")]
    public UnitData unit;

    [Header("Заклинання")]
    public SpellEffect effect = SpellEffect.Damage;
    public float radius = 2f;
    public float amount = 150f;
    public float buildingDamageMultiplier = 0.4f;
}