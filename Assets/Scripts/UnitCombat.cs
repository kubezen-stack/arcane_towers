using UnityEngine;
using System.Collections.Generic;

public class UnitCombat : MonoBehaviour
{
    private UnitData data;
    private Health self;
    private UnitMovement movement;

    private Health target;
    private float attackTimer;
    private float searchTimer;
    private SpriteAnimator anim;

    public void Init(UnitData unitData, Health selfHealth, UnitMovement unitMovement)
    {
        data = unitData;
        self = selfHealth;
        movement = unitMovement;
        anim = GetComponent<SpriteAnimator>();
        self.OnDeath += HandleDeath;
    }

    private void Update()
    {
        if (data == null || self.IsDead) return;

        attackTimer -= Time.deltaTime;

        if (target == null || target.IsDead)
        {
            target = null;
            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
            {
                searchTimer = 0.2f;
                target = FindTarget();
            }
        }

        if (target == null)
        {
            movement.FollowPath();
            return;
        }

        float dist = Vector2.Distance(transform.position, target.transform.position) - target.BodyRadius;
        if (dist <= data.attackRange)
        {
            if (attackTimer <= 0f)
            {
                if (anim != null) { anim.Face(target.transform.position.x - transform.position.x); anim.PlayAttack(); }

                if (data.projectileSprite != null)
                    ArrowProjectile.Spawn(data.projectileSprite, transform.position, target, data.damage);
                else
                    target.TakeDamage(data.damage);

                GameAudio.PlayAttack(data.attackSoundType);
                attackTimer = data.attackInterval;
            }
        }
        else
        {
            movement.MoveTowards(target.transform.position);
        }
    }

    private Health FindTarget()
    {
        var found = Health.FindNearest(transform.position, self.Team, data.canTarget, data.detectionRadius);

        if (found == null && movement.PathFinished)
            found = Health.FindNearest(transform.position, self.Team, data.canTarget, float.MaxValue);

        return found;
    }

    private void HandleDeath(Health _)
    {
        if (data == null || !data.explodesOnDeath) return;

        Vector2 pos = transform.position;
        var targets = new List<Health>(Health.All);

        foreach (var h in targets)
        {
            if (h == null || h.IsDead || h == self) continue;
            if (h.Team == self.Team) continue;

            float dist = Vector2.Distance(pos, h.transform.position) - h.BodyRadius;
            if (dist > data.deathExplosionRadius) continue;

            bool isBuilding = h.Type == TargetType.Building;
            float dmg = isBuilding
                ? data.deathExplosionDamage * data.deathExplosionBuildingMultiplier
                : data.deathExplosionDamage;
            h.TakeDamage(dmg);
        }

        Vfx.Fireball(pos, data.deathExplosionRadius * 0.8f);
        SpellVfx.Play(pos, data.deathExplosionRadius, new Color(1f, 0.4f, 0.1f));
        GameAudio.Fireball();
    }
}