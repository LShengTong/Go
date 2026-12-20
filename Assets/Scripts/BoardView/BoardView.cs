using System;
using UnityEngine;

public sealed class BoardView : MonoBehaviour
{
    [SerializeField] private BoardPlateView boardPlate;
    [SerializeField] private BoardMarkingView boardMarking;

    public event Action<Vector3> MouseOver
    {
        add => boardPlate.MouseOver += value;
        remove => boardPlate.MouseOver -= value;
    }

    public event Action MouseExited
    {
        add => boardPlate.MouseExited += value;
        remove => boardPlate.MouseExited -= value;
    }

    public event Action<Vector3> Clicked
    {
        add => boardPlate.Clicked += value;
        remove => boardPlate.Clicked -= value;
    }

    public Vector2Int? NearestIntersection(Vector3 worldPosition) =>
        boardMarking.NearestIntersection(worldPosition);

    public Vector3 IntersectionWorldPosition(int x, int y) =>
        boardMarking.transform.TransformPoint(boardMarking.Intersection(x, y));
}
