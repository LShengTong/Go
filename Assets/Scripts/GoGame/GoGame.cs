using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GoGame : MonoBehaviour
{
    public const int Size = StoneGroupMap.Size;
    public StoneColor CurrentPlayer => map.CurrentPlayer;
    public StoneColor PlayerColor { get; private set; }

    private StoneGroupMap map;
    private MoveHistory history;
    private ForbiddenMoveRules rules;
    private MoveLogic moveLogic;

    private void Awake()
    {
        map = new StoneGroupMap();
        history = new MoveHistory();
        rules = new ForbiddenMoveRules(map, history);
        moveLogic = new MoveLogic(map, rules, history);
        PlayerColor = UnityEngine.Random.Range(0, 2) == 0 ? StoneColor.Black : StoneColor.White;
    }

    internal MoveHistory History => history;
    internal bool TryPass(StoneColor color) => moveLogic.TryPass(color);

    public bool IsForbidden(Vector2Int intersection) => rules.IsForbidden(intersection);

    public event Action<Vector2Int, StoneColor> StoneChanged
    {
        add => moveLogic.StoneChanged += value;
        remove => moveLogic.StoneChanged -= value;
    }

    public event Action<StoneColor> CurrentPlayerChanged
    {
        add => moveLogic.CurrentPlayerChanged += value;
        remove => moveLogic.CurrentPlayerChanged -= value;
    }

    public StoneColor GetColor(Vector2Int intersection) => map.GetColor(intersection);
    public bool TryPlay(Vector2Int intersection) => moveLogic.TryPlay(intersection);
    public bool TryPlay(Vector2Int intersection, StoneColor color) => moveLogic.TryPlay(intersection, color);
}
