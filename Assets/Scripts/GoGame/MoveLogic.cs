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

    internal event System.Action<int, int, StoneColor> StoneChanged;
    internal event System.Action<StoneColor> CurrentPlayerChanged;

    internal bool TryPass(StoneColor color)
    {
        if (color != map.CurrentPlayer) return false;
        history.RecordPass(color);
        map.CurrentPlayer = color == StoneColor.Black ? StoneColor.White : StoneColor.Black;
        CurrentPlayerChanged?.Invoke(map.CurrentPlayer);
        return true;
    }

    internal bool TryPlay(int x, int y) => TryPlay(x, y, map.CurrentPlayer);

    internal bool TryPlay(int x, int y, StoneColor color)
    {
        if (color != map.CurrentPlayer || rules.IsForbidden(x, y))
            return false;

        var point = new Vector2Int(x, y);
        var friendly = new List<StoneGroup>();
        var captured = new List<StoneGroup>();
        var adjacent = new HashSet<StoneGroup>();
        foreach (var neighbor in StoneGroupMap.Neighbors(point))
        {
            var group = map.GetGroup(neighbor.x, neighbor.y);
            if (group == null || !adjacent.Add(group)) continue;

            if (group.Color == color)
                friendly.Add(group);
            else if (group.GetLiberties() == 1)
                captured.Add(group);
        }

        var connected = friendly.Count == 0 ? new StoneGroup(color, map) : friendly[0];
        map.AddStone(connected, point);
        for (int i = 1; i < friendly.Count; i++)
            map.MergeInto(connected, friendly[i]);

        foreach (var group in captured)
            map.RemoveGroup(group);

        history.Record(color, point, captured);
        map.CurrentPlayer = color == StoneColor.Black ? StoneColor.White : StoneColor.Black;
        foreach (var group in captured)
        foreach (var stone in group.Stones)
            StoneChanged?.Invoke(stone.x, stone.y, StoneColor.Empty);
        StoneChanged?.Invoke(x, y, color);
        CurrentPlayerChanged?.Invoke(map.CurrentPlayer);
        return true;
    }
}
