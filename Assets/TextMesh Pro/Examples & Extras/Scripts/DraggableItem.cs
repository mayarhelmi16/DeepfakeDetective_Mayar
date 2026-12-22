using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;

    public virtual void OnBeginDrag(PointerEventData e)
    {
        startPosition = transform.position;
        transform.SetAsLastSibling(); // draw on top
    }

    public void OnDrag(PointerEventData e) => Follow(transform, e);

    public virtual void OnEndDrag(PointerEventData e)
    {
        transform.position = startPosition;
    }

    protected void Follow(Transform target, PointerEventData e)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            (RectTransform)target.parent, e.position, e.pressEventCamera, out Vector3 pos);
        target.position = pos;
    }

    protected bool IsOver(RectTransform area, PointerEventData e) =>
        RectTransformUtility.RectangleContainsScreenPoint(area, e.position, e.pressEventCamera);
}