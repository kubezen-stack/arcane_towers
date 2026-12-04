using UnityEngine;

public class Vfx : MonoBehaviour
{
    public static Vfx I;

    [SerializeField] private Sprite[] healFrames;
    [SerializeField] private Sprite[] fireballFrames;

    private void Awake() { I = this; }

    public static void Heal(Vector2 pos, float scale = 0.8f)
    {
        if (I != null) OneShotAnim.Spawn(I.healFrames, pos, scale, 14f);
    }

    public static void Fireball(Vector2 pos, float scale = 1.5f)
    {
        if (I != null) OneShotAnim.Spawn(I.fireballFrames, pos, scale, 16f);
    }
}