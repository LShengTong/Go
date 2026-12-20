using UnityEngine;

public sealed class PlayerClickBoardController : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private BoardView boardView;

    private void OnEnable() => boardView.Clicked += OnBoardClicked;

    private void OnDisable()
    {
        if (boardView) boardView.Clicked -= OnBoardClicked;
    }

    private void OnBoardClicked(Vector3 worldPosition)
    {
        if (boardView.NearestIntersection(worldPosition) is Vector2Int point)
            game.TryPlay(point.x, point.y, game.PlayerColor);
    }
}
