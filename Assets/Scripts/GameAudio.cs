using UnityEngine;

public enum AttackSoundType { None, Sword, Heavy, Drone }

public class GameAudio : MonoBehaviour
{
    public static GameAudio I;

    [Header("Музика")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip musicLastMinute;
    [Range(0, 1)] [SerializeField] private float musicVolume = 0.3f;
    [SerializeField] private float crossfadeSeconds = 2f;

    [Header("SFX")]
    public AudioClip cardClick, spawn, fireball, heal, towerDestroyed, victory, defeat;

    [Header("Звуки атаки")]
    public AudioClip attackSword, attackHeavy, attackDrone, attackArrow;

    private AudioSource sfx, musicSrc, musicSrc2;
    private bool intense;
    private float fade;
    private float master = 1f;

    private void Awake()
    {
        I = this;

        musicSrc = gameObject.AddComponent<AudioSource>();
        musicSrc.clip = music; musicSrc.loop = true; musicSrc.volume = musicVolume;
        if (music != null) musicSrc.Play();

        musicSrc2 = gameObject.AddComponent<AudioSource>();
        musicSrc2.clip = musicLastMinute; musicSrc2.loop = true; musicSrc2.volume = 0f;

        sfx = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (!intense && musicLastMinute != null && gm.IsLastMinute && !gm.MatchEnded)
        {
            intense = true;
            musicSrc2.Play();
        }

        float dt = Time.unscaledDeltaTime;
        fade = Mathf.MoveTowards(fade, intense ? 1f : 0f, dt / Mathf.Max(0.01f, crossfadeSeconds));
        master = Mathf.MoveTowards(master, gm.MatchEnded ? 0f : 1f, dt / 1.5f);

        musicSrc.volume = musicVolume * (1f - fade) * master;
        musicSrc2.volume = musicVolume * fade * master;
    }

    public static void Play(AudioClip c, float volume = 1f)
    {
        if (I != null && c != null) I.sfx.PlayOneShot(c, volume);
    }

    public static void CardClick()      { Play(I != null ? I.cardClick : null); }
    public static void Spawn()          { Play(I != null ? I.spawn : null); }
    public static void Fireball()       { Play(I != null ? I.fireball : null); }
    public static void Heal()           { Play(I != null ? I.heal : null); }
    public static void TowerDestroyed() { Play(I != null ? I.towerDestroyed : null); }
    public static void Victory()        { Play(I != null ? I.victory : null); }
    public static void Defeat()         { Play(I != null ? I.defeat : null); }

    public static void PlayAttack(AttackSoundType type, float volume = 0.7f)
    {
        if (I == null) return;
        switch (type)
        {
            case AttackSoundType.Sword: Play(I.attackSword, volume); break;
            case AttackSoundType.Heavy: Play(I.attackHeavy, volume); break;
            case AttackSoundType.Drone: Play(I.attackDrone, volume * 0.6f); break;
        }
    }
}