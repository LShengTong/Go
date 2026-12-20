using UnityEngine;

internal sealed class ForbiddenMoveRules
{
    private readonly StoneGroupMap map;

    private readonly MoveHistory history;

    internal ForbiddenMoveRules(StoneGroupMap map, MoveHistory history)
    {
        this.map = map;
        this.history = history;
    }

    private bool IsKo(int x, int y)
    {
        var last = history.Last;
        if (last == null || last.Captured.Count != 1) return false;

        var captured = last.Captured[0];
        if (captured.x != x || captured.y != y) return false;

        // Only a single-stone recapture can restore the previous position.
        var group = map.GetGroup(last.Point.x, last.Point.y);
        return group.Stones.Count == 1 && group.GetLiberties() == 1;
    }

    internal bool IsForbidden(int x, int y)
    {
        if (x < 0 || x >= StoneGroupMap.Size || y < 0 || y >= StoneGroupMap.Size ||
            map.GetGroup(x, y) != null || IsKo(x, y))
            return true;

        foreach (var neighbor in StoneGroupMap.Neighbors(new Vector2Int(x, y)))
        {
            var group = map.GetGroup(neighbor.x, neighbor.y);
            if (group == null) return false;

            // The proposed point is already one liberty of each adjacent group.
            int liberties = group.GetLiberties();
            if (group.Color == map.CurrentPlayer ? liberties > 1 : liberties == 1)
                return false;
        }
        return true;
    }
}
