using System;
using UnityEngine;

public sealed class BoardView : MonoBehaviour
{
    [SerializeField] private BoardMarkingView boardMarking;

    public event Action<Vector2Int> IntersectionOver
    {
        add => boardMarking.IntersectionOver += value;
        remove => boardMarking.IntersectionOver -= value;
    }

    public event Action<Vector2Int> IntersectionClicked
    {
        add => boardMarking.IntersectionClicked += value;
        remove => boardMarking.IntersectionClicked -= value;
    }

    public Vector3 IntersectionWorldPosition(Vector2Int intersection) =>
        boardMarking.IntersectionWorldPosition(intersection);
}
