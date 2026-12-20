using UnityEngine;

public class StoneView : MonoBehaviour
{
    private enum StoneType { Black, White }

    [SerializeField] private StoneType type;
    [SerializeField] private bool isPreview;
    [SerializeField] private Renderer stoneRenderer;
    [SerializeField] private Material blackMaterial;
    [SerializeField] private Material whiteMaterial;
    [SerializeField] private Material blackPreview;
    [SerializeField] private Material whitePreview;

    private void OnEnable() => ApplyMaterial();
    private void OnValidate() => ApplyMaterial();

    public void SetAppearance(StoneColor color, bool preview = false)
    {
        var nextType = color switch
        {
            StoneColor.Black => StoneType.Black,
            StoneColor.White => StoneType.White,
            _ => throw new System.ArgumentOutOfRangeException(nameof(color))
        };
        if (type == nextType && isPreview == preview) return;

        type = nextType;
        isPreview = preview;
        ApplyMaterial();
    }

    private void ApplyMaterial()
    {
        if (!stoneRenderer) return;
        bool black = type == StoneType.Black;
        stoneRenderer.sharedMaterial = isPreview
            ? (black ? blackPreview : whitePreview)
            : (black ? blackMaterial : whiteMaterial);
    }
}
