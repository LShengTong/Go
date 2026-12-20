using System.Collections.Generic;
using UnityEngine;

internal sealed class MoveHistory
{
    private readonly List<MoveRecord> moves = new();

    public int Count => moves.Count;
    public MoveRecord this[int index] => moves[index];
    public MoveRecord Last => Count == 0 ? null : moves[Count - 1];

    internal void RecordPass(StoneColor color) => moves.Add(new MoveRecord(color));

    internal void Record(StoneColor color, Vector2Int point, List<StoneGroup> captured)
    {
        moves.Add(new MoveRecord(color, point, captured));
    }
}
