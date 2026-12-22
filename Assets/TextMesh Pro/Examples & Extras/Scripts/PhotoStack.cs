using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class PhotoStack : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image tongs;
    public Image tray;
    public Sprite tongsWithPhoto;
    public Sprite trayWithPhoto;
    public DeveloperBottle bottle;
    public GameObject message;
    public float messageDelay = 5f;
    public Vector2 heldSize = new Vector2(400, 300);

    private Vector3 startPosition;
    private Vector2 startSize;
    private Sprite emptyTongs;
    private bool dragging;

    public void OnBeginDrag(PointerEventData e)
    {
        if (!bottle.IsPoured) return; // pour the solution first
        dragging = true;

        startPosition = tongs.transform.position;
        startSize = tongs.rectTransform.sizeDelta;
        emptyTongs = tongs.sprite;

        tongs.sprite = tongsWithPhoto;
        tongs.rectTransform.sizeDelta = heldSize;
        tongs.preserveAspect = true;
        tongs.transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            (RectTransform)tongs.transform.parent, e.position, e.pressEventCamera, out Vector3 pos);
        tongs.transform.position = pos;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;

        if (RectTransformUtility.RectangleContainsScreenPoint(
                tray.rectTransform, e.position, e.pressEventCamera))
            {
                tray.sprite = trayWithPhoto;
                StartCoroutine(ShowMessage());
            }

        tongs.sprite = emptyTongs;
        tongs.rectTransform.sizeDelta = startSize;
        tongs.transform.position = startPosition;
    }
    
    private IEnumerator ShowMessage()
{
    Debug.Log("Waiting for message...");
    yield return new WaitForSecondsRealtime(messageDelay); // works even if the game is paused
    message.SetActive(true);
    message.transform.SetAsLastSibling();
    Debug.Log("Message shown: " + message.name + ", visible = " + message.activeInHierarchy);
}
}

