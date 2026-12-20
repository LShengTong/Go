using System.Collections.Generic;
using UnityEngine;

internal sealed class StoneGroup
{
    private readonly List<Vector2Int> stones = new();
    public StoneColor Color { get; }
    public IReadOnlyList<Vector2Int> Stones { get; }
    
    private readonly StoneGroupMap groupMap;

    internal StoneGroup(StoneColor colorPlay, StoneGroupMap groupMap)
    {
        this.Color = colorPlay;
        Stones = stones.AsReadOnly();
        this.groupMap = groupMap;
    }

    internal void Add(Vector2Int point) => stones.Add(point);

    public int GetLiberties()
    {
        var liberties = new HashSet<Vector2Int>();
        foreach (var stone in stones)
        foreach (var neighbor in StoneGroupMap.Neighbors(stone))
        {
            if (groupMap.GetColor(neighbor.x, neighbor.y) == StoneColor.Empty)
                liberties.Add(neighbor);
        }
        return liberties.Count;
    }
}
