using UnityEngine;

public sealed class PlayerPreviewBoardStone : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private BoardView boardView;
    [SerializeField] private StoneView previewStone;

    private void OnEnable()
    {
        boardView.IntersectionOver += OnIntersectionOver;
        previewStone.SetAppearance(game.PlayerColor, true);
    }

    private void OnDisable()
    {
        if (boardView)
        {
            boardView.IntersectionOver -= OnIntersectionOver;
        }
        HidePreview();
    }

    private void HidePreview()
    {
        if (previewStone) previewStone.gameObject.SetActive(false);
    }

    private void OnIntersectionOver(Vector2Int intersection)
    {
        transform.position = boardView.IntersectionWorldPosition(intersection);
        previewStone.gameObject.SetActive(!game.IsForbidden(intersection));
    }
}
