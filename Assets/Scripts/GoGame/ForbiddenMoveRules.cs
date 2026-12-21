using UnityEngine;

internal sealed class ForbiddenMoveRules
{
    private readonly StoneGroupMap map;

    private readonly MoveHistory history;

    public ForbiddenMoveRules(StoneGroupMap map, MoveHistory history)
    {
        this.map = map;
        this.history = history;
    }

    private bool IsKo(Vector2Int intersection)
    {
        var last = history.Last;
        if (last == null || last.Captured.Count != 1) return false;

        var captured = last.Captured[0];
        if (captured != intersection) return false;

        // Only a single-stone recapture can restore the previous position.
        var group = map.GetGroup(last.Point);
        return group.Stones.Count == 1 && group.GetLiberties() == 1;
    }

    public bool IsForbidden(Vector2Int intersection)
    {
        if (intersection.x < 0 || intersection.x >= StoneGroupMap.Size || intersection.y < 0 || intersection.y >= StoneGroupMap.Size ||
            map.GetGroup(intersection) != null || IsKo(intersection))
            return true;

        foreach (var neighbor in StoneGroupMap.Neighbors(intersection))
        {
            var group = map.GetGroup(neighbor);
            if (group == null) return false;

            // The proposed point is already one liberty of each adjacent group.
            int liberties = group.GetLiberties();
            if (group.Color == map.CurrentPlayer ? liberties > 1 : liberties == 1)
                return false;
        }
        return true;
    }
}
