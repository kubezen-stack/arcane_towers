using UnityEngine;

[System.Serializable]
public class SpriteSet
{
    public Sprite[] idle;
    public Sprite[] run;
    public Sprite[] attack;
    public Color tint = Color.white;
}


[CreateAssetMenu(fileName = "NewUnit", menuName = "Arcane Towers/Unit Data")]

public class UnitData : ScriptableObject
{
    [Header("Кадри анімації")]
    public SpriteSet blueSprites;
    public SpriteSet redSprites;

    [Header("Дальня атака")]
    public Sprite projectileSprite;

    [Header("Звук")]
    public AttackSoundType attackSoundType;

    [Header("Спеціальні здібності")]
    public bool explodesOnDeath;
    public float deathExplosionRadius = 2f;
    public float deathExplosionDamage = 120f;
    [Range(0f, 1f)] public float deathExplosionBuildingMultiplier = 0.4f;
    
    [Header("Загальне")]
    public string displayName = "Warrior";

    [Header("Візуал")]
    public float visualScale = 0.8f;

    [Header("Живучість і рух")]
    public float maxHealth = 400f;
    public float moveSpeed = 1.5f;
    public bool isFlying = false;

    [Header("Бій")]
    public float damage = 60f;
    public float attackInterval = 1f;
    public float attackRange = 0.6f;
    public float detectionRadius = 3f;
    public TargetType canTarget = TargetType.Ground | TargetType.Building;
}