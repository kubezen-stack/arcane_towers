using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    private Health target;
    private float damage;
    private float speed = 12f;
    private Vector3 lastPos;

    public static void Spawn(Sprite sprite, Vector2 from, Health target, float damage, float scale = 0.6f)
    {
        if (sprite == null || target == null) return;

        var go = new GameObject("Arrow");
        go.transform.position = from + Vector2.up * 0.3f;
        go.transform.localScale = Vector3.one * scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 60;

        var a = go.AddComponent<ArrowProjectile>();
        a.target = target;
        a.damage = damage;
        a.lastPos = target.transform.position;

        GameAudio.Play(GameAudio.I != null ? GameAudio.I.attackArrow : null, 0.6f);
    }

    private void Update()
    {
        bool alive = target != null && !target.IsDead;
        if (alive) lastPos = target.transform.position;

        Vector3 dir = lastPos - transform.position;
        float dist = dir.magnitude;
        float reach = alive ? target.BodyRadius * 0.6f + 0.1f : 0.1f;

        if (dist <= reach)
        {
            if (alive) target.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        transform.position += dir.normalized * speed * Time.deltaTime;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}