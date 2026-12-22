using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]

public class SettingsSFXToggle : MonoBehaviour
{
    [Tooltip("Exact GameObject name holding the BGM AudioSource (excluded from SFX muting).")]
    public string musicObjectName = "MusicPlayer";

    [Tooltip("Also mute other AudioSources in loaded scenes (e.g. button clicks, typing) besides MusicPlayer.")]
    public bool muteOtherSceneAudioSources = true;

    public const string PrefKey = "SFX_On";
    private Toggle _toggle;

    [Header("Toggle Click SFX")]
    public AudioClip toggleClip;
    [Range(0f, 1f)]
    public float toggleVolume = 0.7f;

    void Awake()
    {
        _toggle = GetComponent<Toggle>();
    }

    void OnEnable()
    {
        bool isOn = PlayerPrefs.GetInt(PrefKey, 1) == 1;
        _toggle.SetIsOnWithoutNotify(isOn);
        _toggle.onValueChanged.AddListener(OnToggleChanged);
        ApplySFXState(isOn, musicObjectName, muteOtherSceneAudioSources);
    }

    void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(PrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplySFXState(isOn, musicObjectName, muteOtherSceneAudioSources);

      
        if (isOn) PlayToggleClip();
    }

    private void PlayToggleClip()
    {
        if (toggleClip == null) return;
        if (FeedbackRewardManager.Instance != null && FeedbackRewardManager.Instance.sfxSource != null)
        {
            FeedbackRewardManager.Instance.sfxSource.PlayOneShot(toggleClip, toggleVolume);
        }
    }

    public static void ApplySFXState(bool isOn, string musicObjectName = "MusicPlayer", bool muteOtherSources = true)
    {
        if (FeedbackRewardManager.Instance != null && FeedbackRewardManager.Instance.sfxSource != null)
        {
            FeedbackRewardManager.Instance.sfxSource.mute = !isOn;
        }

        if (!muteOtherSources) return;

#if UNITY_6000_4_OR_NEWER
        AudioSource[] sources = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
#else
        AudioSource[] sources = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#endif
        foreach (AudioSource src in sources)
        {
            if (src.gameObject.name == musicObjectName) continue;
            src.mute = !isOn;
        }
    }
}