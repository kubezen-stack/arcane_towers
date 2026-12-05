using UnityEngine;

[CreateAssetMenu(menuName = "Arcane Towers/Arena Data")]
public class ArenaData : ScriptableObject
{
    public string displayName = "Arena";
    [Tooltip("Необов'язково. Якщо порожньо, у меню покажеться плитка землі")]
    public Sprite preview;

    [Header("Земля")]
    public Sprite groundSprite;
    public Color groundTint = Color.white;

    [Header("Річка")]
    public Sprite riverSprite;
    public Color riverTint = Color.white;

    [Header("Освітлення")]
    public Color lightColor = Color.white;
    [Min(0f)] public float lightIntensity = 1f;

    [Header("Ефекти")]
    public Color sparkleColor = Color.white;
    [Min(0)] public int sparkleCount = 0;

    public string decorGroup;
}