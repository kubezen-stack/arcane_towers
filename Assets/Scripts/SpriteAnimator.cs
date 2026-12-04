using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    private enum State { Idle, Run, Attack }

    [SerializeField] private float framesPerSecond = 10f;

    private SpriteRenderer sr;
    private UnitMovement movement;
    private SpriteSet set;
    private bool hasFrames;

    private State state = State.Idle;
    private int frame;
    private float timer;
    private bool attackPlaying;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<UnitMovement>();
    }

    public void Init(SpriteSet sprites, Team team)
    {
        set = sprites;
        hasFrames = set != null && set.idle != null && set.idle.Length > 0;

        sr.color = hasFrames ? Color.white
            : (team == Team.Player ? new Color(0.3f, 0.5f, 1f) : new Color(1f, 0.35f, 0.35f));
    }

    public void PlayAttack()
    {
        if (!hasFrames || set.attack == null || set.attack.Length == 0) return;
        attackPlaying = true;
        state = State.Attack;
        frame = 0;
        timer = 0f;
    }

    public void Face(float dx)
    {
        if (Mathf.Abs(dx) > 0.01f) sr.flipX = dx < 0f;
    }

    private void LateUpdate()
    {
        sr.sortingOrder = 20 - Mathf.RoundToInt(transform.position.y * 2f);

        if (!hasFrames) return;

        if (!attackPlaying)
        {
            State wanted = (movement != null && movement.IsMoving) ? State.Run : State.Idle;
            if (wanted != state) { state = wanted; frame = 0; timer = 0f; }
        }

        timer += Time.deltaTime;
        float step = 1f / framesPerSecond;
        while (timer >= step)
        {
            timer -= step;
            frame++;
            if (frame >= GetFrames(state).Length)
            {
                frame = 0;
                if (state == State.Attack) { attackPlaying = false; state = State.Idle; }
            }
        }

        Sprite[] frames = GetFrames(state);
        sr.sprite = frames[Mathf.Min(frame, frames.Length - 1)];
    }

    private Sprite[] GetFrames(State s)
    {
        Sprite[] arr = s == State.Run ? set.run : s == State.Attack ? set.attack : set.idle;
        return (arr != null && arr.Length > 0) ? arr : set.idle;
    }
}