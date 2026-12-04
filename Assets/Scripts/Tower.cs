using UnityEngine;

[RequireComponent(typeof(Health))]
public class Tower : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private bool isKing;
    [SerializeField] private float maxHealth = 1500f;

    [Header("Атака")]
    [SerializeField] private float damage = 40f;
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private float range = 4f;
    [SerializeField] private Sprite projectileSprite;

    private Health health;
    private float attackTimer;

    private void Start()
    {
        health = GetComponent<Health>();
        health.Setup(team, TargetType.Building, maxHealth);
        health.OnDeath += HandleDeath;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = team == Team.Player ? new Color(0.2f, 0.4f, 0.9f) : new Color(0.85f, 0.2f, 0.2f);
    }

    private void Update()
    {
        if (health.IsDead) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        Health target = Health.FindNearest(transform.position, team, TargetType.Ground | TargetType.Air, range);
        if (target == null) return;

        if (projectileSprite != null)
            ArrowProjectile.Spawn(projectileSprite, transform.position + Vector3.up * 0.8f, target, damage, 0.8f);
        else
            target.TakeDamage(damage);
            
        attackTimer = attackInterval;
    }

    private void HandleDeath(Health _)
    {
        GameAudio.TowerDestroyed();

        if (isKing && GameManager.Instance != null)
        {
            Team winner = team == Team.Player ? Team.Enemy : Team.Player;
            GameManager.Instance.EndMatch(winner);
        }
        Destroy(gameObject);
    }
}