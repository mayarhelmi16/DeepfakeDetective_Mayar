using UnityEngine;
using UnityEngine.UI;

public class RevealVideo : MonoBehaviour
{
    [SerializeField] private GameObject realVideo;
    [SerializeField] private GameObject fakeVideo;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(OnSliderChanged);
        realVideo.SetActive(false);
    }

    private void OnSliderChanged(float value)
    {
        if (value < 0.98f) return;

        slider.SetValueWithoutNotify(1f);
        slider.interactable = false;
        realVideo.SetActive(true);
        fakeVideo.SetActive(false);
    }
}