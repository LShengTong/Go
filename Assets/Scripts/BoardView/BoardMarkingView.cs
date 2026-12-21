using UnityEngine;
using UnityEngine.EventSystems;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(BoxCollider))]
internal sealed class BoardMarkingView : MonoBehaviour, IPointerClickHandler, IPointerMoveHandler
{
    [SerializeField] private BoardPlateView boardPlateView;

    private const float Margin = 0.8f;
    private const float LineWidth = 0.05f;
    private const float DotDiameter = 0.24f;
    private static readonly Vector2Int[] StarIndices =
    {
        new(3, 3),  new(9, 3),  new(15, 3),
        new(3, 9),  new(9, 9),  new(15, 9),
        new(3, 15), new(9, 15), new(15, 15)
    };

    private float CellSize => (boardPlateView.PlateSize - 2f * Margin) / (GoGame.Size - 1);

    [SerializeField] private GameObject linePrefab;
    [SerializeField] private GameObject dotPrefab;
    [SerializeField] private BoxCollider boxCollider;

    public event System.Action<Vector2Int> IntersectionClicked;
    public event System.Action<Vector2Int> IntersectionOver;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (NearestIntersection(eventData.pointerCurrentRaycast.worldPosition) is Vector2Int intersection)
            IntersectionClicked?.Invoke(intersection);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (NearestIntersection(eventData.pointerCurrentRaycast.worldPosition) is Vector2Int intersection)
            IntersectionOver?.Invoke(intersection);
    }

    private Vector2Int? NearestIntersection(Vector3 worldPosition)
    {
        var local = transform.InverseTransformPoint(worldPosition);
        float limit = CellSize * GoGame.Size * 0.5f;
        if (Mathf.Abs(local.x) > limit || Mathf.Abs(local.z) > limit)
            return null;

        const int last = GoGame.Size - 1;
        int Index(float value) => Mathf.Clamp(Mathf.RoundToInt(value / CellSize + last * 0.5f), 0, last);
        return new(Index(local.x), Index(local.z));
    }

    private Vector3 IntersectionLocalPosition(Vector2Int intersection) => 
        new Vector3(intersection.x - (GoGame.Size - 1) * 0.5f, boardPlateView.TopY + 0.003f, intersection.y - (GoGame.Size - 1) * 0.5f) * CellSize;

    public Vector3 IntersectionWorldPosition(Vector2Int intersection) => transform.position + IntersectionLocalPosition(intersection);

#if UNITY_EDITOR
    [ContextMenu("Generate")]
    private void Generate()
    {
        if (Application.isPlaying || !gameObject.scene.IsValid() || !linePrefab || !dotPrefab)
        {
            Debug.LogWarning("Generate requires a scene BoardMarkingView with both prefabs and a grid root in Edit Mode.", this);
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Generate Board");
        for (int i = transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);

        transform.position = new Vector3(boardPlateView.transform.position.x, boardPlateView.TopY, boardPlateView.transform.position.z);

        void Add(GameObject prefab, string label, Vector3 position, Vector3 scale)
        {
            var part = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform);
            Undo.RegisterCreatedObjectUndo(part, "Create Board Part");
            part.name = label;
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            PrefabUtility.RecordPrefabInstancePropertyModifications(part);
            PrefabUtility.RecordPrefabInstancePropertyModifications(part.transform);
        }

        float thin = LineWidth * CellSize;
        float thick = thin * 1.75f;
        for (int x = 0; x < GoGame.Size; x++)
            Add(linePrefab, $"Column {x + 1}", new Vector3(IntersectionLocalPosition(new(x, 0)).x, 0.001f, 0),
                new Vector3(x == 0 || x == GoGame.Size - 1 ? thick : thin, 0.006f, CellSize * (GoGame.Size - 1) + thick));
        for (int y = 0; y < GoGame.Size; y++)
            Add(linePrefab, $"Row {y + 1}", new Vector3(0, 0.002f, IntersectionLocalPosition(new(0, y)).z),
                new Vector3(CellSize * (GoGame.Size - 1) + thick, 0.008f, y == 0 || y == GoGame.Size - 1 ? thick : thin));

        float diameter = DotDiameter * CellSize;
        foreach (var coord in StarIndices)
        {
            Add(dotPrefab, $"Star {coord.x} {coord.y}", IntersectionLocalPosition(coord),
                new Vector3(diameter, 0.005f, diameter));
        }

        float width = CellSize * GoGame.Size;
        boxCollider.size = new Vector3(width, 0.01f, width); 

        Undo.CollapseUndoOperations(group);
    }
#endif
}
