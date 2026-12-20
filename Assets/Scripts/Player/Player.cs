using UnityEngine;

public sealed class Player : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private PlayerPreviewBoardStone preview;
    [SerializeField] private PlayerClickBoardController clickController;

    private void OnEnable()
    {
        game.CurrentPlayerChanged += OnCurrentPlayerChanged;
        OnCurrentPlayerChanged(game.CurrentPlayer);
    }

    private void OnDisable()
    {
        if (game) game.CurrentPlayerChanged -= OnCurrentPlayerChanged;
        if (preview) preview.enabled = false;
        if (clickController) clickController.enabled = false;
    }

    private void OnCurrentPlayerChanged(StoneColor currentPlayer)
    {
        bool myTurn = currentPlayer == game.PlayerColor;
        preview.enabled = myTurn;
        clickController.enabled = myTurn;
    }
}
