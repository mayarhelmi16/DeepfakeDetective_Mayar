using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SettingsMusicToggle : MonoBehaviour
{
    [Tooltip("Exact GameObject name holding the BGM AudioSource.")]
    public string musicObjectName = "MusicPlayer";

    private const string PrefKey = "BGM_On";
    private Toggle _toggle;

    void Awake()
    {
        _toggle = GetComponent<Toggle>();
    }

    void OnEnable()
    {
        bool isOn = PlayerPrefs.GetInt(PrefKey, 1) == 1;
        _toggle.SetIsOnWithoutNotify(isOn);
        _toggle.onValueChanged.AddListener(OnToggleChanged);
        ApplyMusicState(isOn);
    }

    void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(PrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusicState(isOn);
    }

    private void ApplyMusicState(bool isOn)
    {
        GameObject musicObj = GameObject.Find(musicObjectName);
        if (musicObj != null && musicObj.TryGetComponent(out AudioSource bgm))
        {
            bgm.mute = !isOn;
        }
        else
        {
            Debug.LogWarning($"[SettingsMusicToggle] '{musicObjectName}' with an AudioSource not found. Check the name or start Play Mode from MainMenu.");
        }
    }
}