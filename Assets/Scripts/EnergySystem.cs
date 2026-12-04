using UnityEngine;

public class EnergySystem : MonoBehaviour
{
    [SerializeField] private float maxEnergy = 10f;
    [SerializeField] private float startEnergy = 5f;
    [SerializeField] private float secondsPerEnergy = 2f;
    [SerializeField] private float secondsPerEnergyFast = 1f;

    public float Current { get; private set; }
    public float Max => maxEnergy;

    private void Awake() { Current = startEnergy; }

    private void Update()
    {
        bool fast = GameManager.Instance != null && GameManager.Instance.IsLastMinute;
        float seconds = fast ? secondsPerEnergyFast : secondsPerEnergy;
        Current = Mathf.Min(maxEnergy, Current + Time.deltaTime / seconds);
    }

    public bool TrySpend(int amount)
    {
        if (Current < amount) return false;
        Current -= amount;
        return true;
    }
}