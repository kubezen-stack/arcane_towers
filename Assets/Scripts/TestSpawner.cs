using System;
using UnityEngine;

public class TestSpawner : MonoBehaviour
{
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private UnitData unitData;
    [SerializeField] private Transform leftPath;
    [SerializeField] private Transform rightPath;
    [SerializeField] private bool spawnEnemies = true;
    [SerializeField] private float interval = 5f;

    private float timer;
    private bool useLeft = true;

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = interval;
        Spawn(Team.Player, useLeft);
        if (spawnEnemies) Spawn(Team.Enemy, useLeft);
        useLeft = !useLeft;
    }

    private void Spawn(Team team, bool left)
    {
        Transform root = left ? leftPath : rightPath;

        var points = new Transform[root.childCount];
        for (int i = 0; i < points.Length; i++) points[i] = root.GetChild(i);

        if (team == Team.Enemy) Array.Reverse(points);

        Unit unit = Instantiate(unitPrefab, points[0].position, Quaternion.identity);
        unit.Init(unitData, team, points);
    }
}