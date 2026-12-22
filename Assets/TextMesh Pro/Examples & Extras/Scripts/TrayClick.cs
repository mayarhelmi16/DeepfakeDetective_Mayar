using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TrayClick : MonoBehaviour, IPointerClickHandler
{
    public Sprite trayWithPhoto;
    public GameObject message;

    public void OnPointerClick(PointerEventData e)
    {
        if (GetComponent<Image>().sprite != trayWithPhoto) return; // no photo yet

        message.SetActive(true);
        message.transform.SetAsLastSibling();
    }
}