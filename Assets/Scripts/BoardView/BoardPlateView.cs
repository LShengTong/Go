using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider))]
internal class BoardPlateView : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler, IPointerClickHandler
{
    public float PlateSize => transform.lossyScale.x;
    public float TopY => transform.lossyScale.y / 2;
    public event System.Action<Vector3> MouseOver;
    public event System.Action MouseExited;
    public event System.Action<Vector3> Clicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        var hit = eventData.pointerCurrentRaycast;
        if (Vector3.Dot(hit.worldNormal, transform.up) >= 0.99f)
            Clicked?.Invoke(hit.worldPosition);
    }

    public void OnPointerEnter(PointerEventData eventData) => OnPointerMove(eventData);

    public void OnPointerMove(PointerEventData eventData)
    {
        var hit = eventData.pointerCurrentRaycast;
        if (Vector3.Dot(hit.worldNormal, transform.up) >= 0.99f)
            MouseOver?.Invoke(hit.worldPosition);
        else
            MouseExited?.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData) => MouseExited?.Invoke();
}
