using UnityEngine;

[RequireComponent(typeof(Health), typeof(SpriteRenderer))]
public class TeamSprite : MonoBehaviour
{
    [SerializeField] private Sprite playerSprite;
    [SerializeField] private Sprite enemySprite;

    private bool applied;

    private void LateUpdate()
    {
        if (applied) return;
        applied = true;

        var health = GetComponent<Health>();
        var sr = GetComponent<SpriteRenderer>();
        Sprite s = health.Team == Team.Player ? playerSprite : enemySprite;
        if (s != null) sr.sprite = s;
        sr.color = Color.white;
    }
}