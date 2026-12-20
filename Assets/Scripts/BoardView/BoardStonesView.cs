using UnityEngine;

internal sealed class BoardStonesView : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private BoardMarkingView boardMarking;
    [SerializeField] private StoneView stonePrefab;

    private readonly StoneView[,] stones = new StoneView[GoGame.Size, GoGame.Size];

    private void OnEnable()
    {
        game.StoneChanged += OnStoneChanged;
        for (int x = 0; x < GoGame.Size; x++)
        for (int y = 0; y < GoGame.Size; y++)
            OnStoneChanged(x, y, game.GetColor(x, y));
    }

    private void OnDisable()
    {
        if (game) game.StoneChanged -= OnStoneChanged;
    }

    private void OnStoneChanged(int x, int y, StoneColor color)
    {
        var stone = stones[x, y];
        if (color == StoneColor.Empty)
        {
            if (stone) Destroy(stone.gameObject);
            stones[x, y] = null;
            return;
        }

        if (!stone)
        {
            var surface = boardMarking.transform;
            var position = surface.TransformPoint(boardMarking.Intersection(x, y));
            stone = Instantiate(stonePrefab, position, surface.rotation, transform);
            stones[x, y] = stone;
        }
        stone.SetAppearance(color);
    }
}
