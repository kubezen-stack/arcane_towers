using UnityEngine;

public static class UnitFactory
{
    public static Unit Spawn(Unit prefab, UnitData data, Team team, Transform laneRoot)
    {
        var points = new Transform[laneRoot.childCount];
        for (int i = 0; i < points.Length; i++) points[i] = laneRoot.GetChild(i);

        if (team == Team.Enemy) System.Array.Reverse(points);

        Unit unit = Object.Instantiate(prefab, points[0].position, Quaternion.identity);
        unit.Init(data, team, points);
        return unit;
    }
}