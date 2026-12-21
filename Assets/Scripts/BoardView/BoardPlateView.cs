using UnityEngine;

internal class BoardPlateView : MonoBehaviour
{
    public float PlateSize => transform.lossyScale.x;
    public float TopY => transform.lossyScale.y / 2;
}
