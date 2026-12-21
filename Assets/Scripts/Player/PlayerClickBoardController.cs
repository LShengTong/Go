using UnityEngine;

public sealed class PlayerClickBoardController : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private BoardView boardView;

    private void OnEnable() => boardView.IntersectionClicked += OnBoardClicked;

    private void OnDisable()
    {
        if (boardView) boardView.IntersectionClicked -= OnBoardClicked;
    }

    private void OnBoardClicked(Vector2Int point)
    {
        game.TryPlay(point, game.PlayerColor);
    }
}
