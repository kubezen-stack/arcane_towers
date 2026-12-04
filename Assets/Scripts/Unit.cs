using UnityEngine;

[RequireComponent(typeof(Health), typeof(UnitMovement), typeof(UnitCombat))]
public class Unit : MonoBehaviour
{
    public UnitData Data { get; private set; }
    public Team Team { get; private set; }

    public void Init(UnitData data, Team team, Transform[] path)
    {
        Data = data;
        Team = team;
        transform.localScale = Vector3.one * data.visualScale;

        var health = GetComponent<Health>();
        var movement = GetComponent<UnitMovement>();
        var combat = GetComponent<UnitCombat>();

        TargetType myType = data.isFlying ? TargetType.Air : TargetType.Ground;
        health.Setup(team, myType, data.maxHealth);
        health.OnDeath += _ => Destroy(gameObject);

        movement.Init(data.moveSpeed, path);
        combat.Init(data, health, movement);

        var anim = GetComponent<SpriteAnimator>();
        if (anim != null)
            anim.Init(team == Team.Player ? data.blueSprites : data.redSprites, team);
    }
}