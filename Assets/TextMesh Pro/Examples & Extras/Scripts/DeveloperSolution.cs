using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeveloperBottle : DraggableItem
{
    public RectTransform tray;
    public Image pourImage;
    public Sprite[] frames; // open, pour, empty
    public bool IsPoured { get; private set; }

    public override void OnEndDrag(PointerEventData e)
    {
        base.OnEndDrag(e);
        if (!IsPoured && IsOver(tray, e)) StartCoroutine(Pour());
    }

    private IEnumerator Pour()
    {
        Image bottle = GetComponent<Image>();
        bottle.enabled = false;
        pourImage.gameObject.SetActive(true);

        foreach (Sprite frame in frames)
        {
            pourImage.sprite = frame;
            yield return new WaitForSeconds(0.6f);
        }

        pourImage.gameObject.SetActive(false);
        bottle.enabled = true;
        IsPoured = true;
    }
}