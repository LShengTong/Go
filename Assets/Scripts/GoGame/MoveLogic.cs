using System.Collections.Generic;
using UnityEngine;

internal sealed class MoveLogic
{
    private readonly StoneGroupMap map;
    private readonly MoveHistory history;
    private readonly ForbiddenMoveRules rules;

    internal MoveLogic(StoneGroupMap map, ForbiddenMoveRules rules, MoveHistory history)
    {
        this.map = map;
        this.rules = rules;
        this.history = history;
    }

    internal event System.Action<Vector2Int, StoneColor> StoneChanged;
    internal event System.Action<StoneColor> CurrentPlayerChanged;

    internal bool TryPass(StoneColor color)
    {
        if (color != map.CurrentPlayer) return false;
        history.RecordPass(color);
        map.CurrentPlayer = color == StoneColor.Black ? StoneColor.White : StoneColor.Black;
        CurrentPlayerChanged?.Invoke(map.CurrentPlayer);
        return true;
    }

    internal bool TryPlay(Vector2Int intersection) => TryPlay(intersection, map.CurrentPlayer);

    internal bool TryPlay(Vector2Int intersection, StoneColor color)
    {
        if (color != map.CurrentPlayer || rules.IsForbidden(intersection))
            return false;

        var friendly = new List<StoneGroup>();
        var captured = new List<StoneGroup>();
        var adjacent = new HashSet<StoneGroup>();
        foreach (var neighbor in StoneGroupMap.Neighbors(intersection))
        {
            var group = map.GetGroup(neighbor);
            if (group == null || !adjacent.Add(group)) continue;

            if (group.Color == color)
                friendly.Add(group);
            else if (group.GetLiberties() == 1)
                captured.Add(group);
        }

        var connected = friendly.Count == 0 ? new StoneGroup(color, map) : friendly[0];
        map.AddStone(connected, intersection);
        for (int i = 1; i < friendly.Count; i++)
            map.MergeInto(connected, friendly[i]);

        foreach (var group in captured)
            map.RemoveGroup(group);

        history.Record(color, intersection, captured);
        map.CurrentPlayer = color == StoneColor.Black ? StoneColor.White : StoneColor.Black;
        foreach (var group in captured)
        foreach (var stone in group.Stones)
            StoneChanged?.Invoke(stone, StoneColor.Empty);
        StoneChanged?.Invoke(intersection, color);
        CurrentPlayerChanged?.Invoke(map.CurrentPlayer);
        return true;
    }
}
