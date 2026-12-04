using System.Collections.Generic;
using UnityEngine;

public static class SpellCaster
{
    public static void Cast(CardData card, Team caster, Vector2 point)
    {
        var targets = new List<Health>(Health.All);
        foreach (var h in targets)
        {
            if (h == null || h.IsDead) continue;

            float dist = Vector2.Distance(point, h.transform.position) - h.BodyRadius;
            if (dist > card.radius) continue;

            bool isBuilding = h.Type == TargetType.Building;

            if (card.effect == SpellEffect.Damage)
            {
                if (h.Team == caster) continue;
                h.TakeDamage(isBuilding ? card.amount * card.buildingDamageMultiplier : card.amount);
            }
            else
            {
                if (h.Team != caster || isBuilding) continue;
                h.Heal(card.amount);
                Vfx.Heal(h.transform.position);
            }
        }

        if (card.effect == SpellEffect.Damage)
        {
            Vfx.Fireball(point, card.radius * 0.8f);
            GameAudio.Fireball();
        }
        else
        {
            GameAudio.Heal();
        }

        Color color = card.effect == SpellEffect.Damage
            ? new Color(1f, 0.4f, 0.1f)
            : new Color(0.3f, 1f, 0.4f);
        SpellVfx.Play(point, card.radius, color);
    }
}