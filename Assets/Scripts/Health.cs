using System;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public static readonly List<Health> All = new List<Health>();

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float bodyRadius = 0.4f;

    public Team Team { get; private set; }
    public TargetType Type { get; private set; } = TargetType.Ground;

    public float Current { get; private set; }
    public float Max => maxHealth;
    public float BodyRadius => bodyRadius;
    public bool IsDead { get; private set; }

    public event Action<float, float> OnHealthChanged;
    public event Action<Health> OnDeath;

    private void Awake() { Current = maxHealth; }
    private void OnEnable() { All.Add(this); }
    private void OnDisable() { All.Remove(this); }

    public void Setup(Team team, TargetType type, float max)
    {
        Team = team;
        Type = type;
        maxHealth = max;
        Current = max;
        IsDead = false;
        OnHealthChanged?.Invoke(Current, Max);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        Current = Mathf.Max(0, Current - amount);
        OnHealthChanged?.Invoke(Current, Max);
        if (Current <= 0)
        {
            IsDead = true;
            OnDeath?.Invoke(this);
        }
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        Current = Mathf.Min(Max, Current + amount);
        OnHealthChanged?.Invoke(Current, Max);
    }

    public static Health FindNearest(Vector2 from, Team myTeam, TargetType allowed, float maxDistance)
    {
        Health best = null;
        float bestDist = float.MaxValue;
        foreach (var h in All)
        {
            if (h.IsDead || h.Team == myTeam) continue;
            if ((h.Type & allowed) == 0) continue;

            float d = Vector2.Distance(from, h.transform.position) - h.BodyRadius;
            if (d > maxDistance) continue;
            if (d < bestDist) { bestDist = d; best = h; }
        }
        return best;
    }
}