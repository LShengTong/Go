using System.Collections.Generic;
using UnityEngine;

internal sealed class MoveRecord
{
    public StoneColor Color { get; }
    public bool IsPass { get; }
    public Vector2Int Point { get; }
    internal IReadOnlyList<Vector2Int> Captured { get; }

    internal MoveRecord(StoneColor color)
    {
        Color = color;
        IsPass = true;
        Captured = System.Array.Empty<Vector2Int>();
    }

    internal MoveRecord(StoneColor color, Vector2Int point, List<StoneGroup> captured)
    {
        Color = color;
        Point = point;
        var points = new List<Vector2Int>();
        foreach (var group in captured)
            points.AddRange(group.Stones);
        Captured = points.AsReadOnly();
    }
}
