using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ArenaApplier : MonoBehaviour
{
    [SerializeField] private ArenaData defaultArena;
    [SerializeField] private SpriteRenderer ground;
    [SerializeField] private SpriteRenderer river;
    [SerializeField] private Light2D globalLight;
    [SerializeField] private GameObject[] decorGroups;

    private void Awake()
    {

        ArenaData a = ArenaSelection.Current != null ? ArenaSelection.Current : defaultArena;
        if (a == null) return;

        if (ground != null)
        {
            if (a.groundSprite != null) ground.sprite = a.groundSprite;
            ground.color = a.groundTint;
        }

        if (river != null)
        {
            if (a.riverSprite != null) river.sprite = a.riverSprite;
            river.color = a.riverTint;
        }

        if (globalLight != null)
        {
            globalLight.color = a.lightColor;
            globalLight.intensity = a.lightIntensity;
        }

        ArenaSparkles.Spawn(a.sparkleColor, a.sparkleCount);

        foreach (var g in decorGroups)
            if (g != null) g.SetActive(g.name == a.decorGroup);
    }
}