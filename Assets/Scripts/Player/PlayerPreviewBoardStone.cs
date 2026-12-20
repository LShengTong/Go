using UnityEngine;

public sealed class PlayerPreviewBoardStone : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private BoardView boardView;
    [SerializeField] private StoneView previewStone;

    private Vector2Int? hovered;

    private void OnEnable()
    {
        boardView.MouseOver += OnMouseOverBoard;
        boardView.MouseExited += HidePreview;
        HidePreview();
        previewStone.SetAppearance(game.PlayerColor, true);
    }

    private void OnDisable()
    {
        if (boardView)
        {
            boardView.MouseOver -= OnMouseOverBoard;
            boardView.MouseExited -= HidePreview;
        }
        HidePreview();
    }

    private void HidePreview()
    {
        hovered = null;
        if (previewStone) previewStone.gameObject.SetActive(false);
    }

    private void OnMouseOverBoard(Vector3 worldPosition)
    {
        var next = boardView.NearestIntersection(worldPosition);
        if (hovered == next) return;
        if (next is not Vector2Int point)
        {
            HidePreview();
            return;
        }

        hovered = point;
        transform.position = boardView.IntersectionWorldPosition(point.x, point.y);
        previewStone.gameObject.SetActive(!game.IsForbidden(point.x, point.y));
    }
}
