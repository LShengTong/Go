using System.Collections.Generic;
using UnityEngine;

internal sealed class StoneGroupMap
{
    internal const int Size = 19;
    internal StoneColor CurrentPlayer { get; set; } = StoneColor.Black;
    private readonly StoneGroup[,] groupAt = new StoneGroup[Size, Size];
    private readonly HashSet<StoneGroup> groups = new();

    internal IReadOnlyCollection<StoneGroup> Groups => groups;
    internal StoneGroup GetGroup(Vector2Int intersection) => groupAt[intersection.x, intersection.y];
    internal StoneColor GetColor(Vector2Int intersection) => groupAt[intersection.x, intersection.y]?.Color ?? StoneColor.Empty;

    internal static IEnumerable<Vector2Int> Neighbors(Vector2Int p)
    {
        if (p.x > 0) yield return new Vector2Int(p.x - 1, p.y);
        if (p.x + 1 < Size) yield return new Vector2Int(p.x + 1, p.y);
        if (p.y > 0) yield return new Vector2Int(p.x, p.y - 1);
        if (p.y + 1 < Size) yield return new Vector2Int(p.x, p.y + 1);
    }

    internal void AddStone(StoneGroup group, Vector2Int point)
    {
        groups.Add(group);
        group.Add(point);
        groupAt[point.x, point.y] = group;
    }

    internal void MergeInto(StoneGroup target, StoneGroup source)
    {
        groups.Remove(source);
        foreach (var stone in source.Stones)
        {
            target.Add(stone);
            groupAt[stone.x, stone.y] = target;
        }
    }

    internal void RemoveGroup(StoneGroup group)
    {
        groups.Remove(group);
        foreach (var stone in group.Stones)
            groupAt[stone.x, stone.y] = null;
    }
}
