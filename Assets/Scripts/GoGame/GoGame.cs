using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GoGame : MonoBehaviour
{
    public const int Size = StoneGroupMap.Size;

    private StoneGroupMap map;
    private MoveHistory history;
    private ForbiddenMoveRules rules;
    private MoveLogic moveLogic;

    public StoneColor CurrentPlayer => map.CurrentPlayer;
    public StoneColor PlayerColor { get; private set; }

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

    public bool IsForbidden(int x, int y) => rules.IsForbidden(x, y);

    public event Action<int, int, StoneColor> StoneChanged
    {
        add => moveLogic.StoneChanged += value;
        remove => moveLogic.StoneChanged -= value;
    }

    public event Action<StoneColor> CurrentPlayerChanged
    {
        add => moveLogic.CurrentPlayerChanged += value;
        remove => moveLogic.CurrentPlayerChanged -= value;
    }

    public StoneColor GetColor(int x, int y) => map.GetColor(x, y);
    public bool TryPlay(int x, int y) => moveLogic.TryPlay(x, y);
    public bool TryPlay(int x, int y, StoneColor color) => moveLogic.TryPlay(x, y, color);
}
