using UnityEngine;

public class UnitMovement : MonoBehaviour
{
    private Transform[] path;
    private int index;
    private float speed;
    private int lastMoveFrame = -10;
    private SpriteAnimator anim;

    public bool PathFinished => path == null || index >= path.Length;
    public bool IsMoving => Time.frameCount - lastMoveFrame <= 1;

    public void Init(float moveSpeed, Transform[] waypoints)
    {
        speed = moveSpeed;
        path = waypoints;
        index = 0;
        anim = GetComponent<SpriteAnimator>();
    }

    public void FollowPath()
    {
        if (PathFinished) return;

        Vector2 point = path[index].position;
        MoveTowards(point);
        if (Vector2.Distance(transform.position, point) < 0.1f) index++;
    }

    public void MoveTowards(Vector2 target)
    {
        Vector2 current = transform.position;
        if ((target - current).sqrMagnitude > 0.0001f)
        {
            lastMoveFrame = Time.frameCount;
            if (anim != null) anim.Face(target.x - current.x);
        }
        transform.position = Vector2.MoveTowards(current, target, speed * Time.deltaTime);
    }
}