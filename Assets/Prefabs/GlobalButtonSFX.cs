using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GlobalButtonSFX : MonoBehaviour
{
    public static GlobalButtonSFX Instance { get; private set; }

    [Header("Button SFX Clips")]
    public AudioClip clickClip;
    [Tooltip("Optional: played on Back, Close, Exit, Cancel, Return, or Quit buttons.")]
    public AudioClip backClip;
    [Tooltip("Optional: played on pointer hover (desktop/editor).")]
    public AudioClip hoverClip;

    [Header("Volume & Feel")]
    [Range(0f, 1f)] public float clickVolume = 0.7f;
    [Range(0f, 1f)] public float hoverVolume = 0.35f;
    [Range(0f, 0.12f)] public float pitchVariation = 0.03f;

    [Header("Anti-Spam Cooldown (Seconds)")]
    public float minClickInterval = 0.05f;
    public float minHoverInterval = 0.06f;

    [Header("Behavior")]
    public bool autoDetectBackButtons = true;

    private AudioSource _buttonAudio;
    private float _lastClickTime = -10f;
    private float _lastHoverTime = -10f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

     
        _buttonAudio = gameObject.AddComponent<AudioSource>();
        _buttonAudio.playOnAwake = false;
        _buttonAudio.loop = false;
        _buttonAudio.spatialBlend = 0f;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    void Start()
    {
        if (Instance != this) return;
        RegisterAllButtons();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;
        RegisterAllButtons();
    }

    public void RegisterAllButtons()
    {
#if UNITY_6000_4_OR_NEWER
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include);
#else
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#endif
        foreach (Button btn in buttons)
        {
            if (btn == null || btn.GetComponent<ButtonSFXHook>() != null) continue;

            bool isBack = autoDetectBackButtons && IsBackButtonName(btn.gameObject.name);
            ButtonSFXHook hook = btn.gameObject.AddComponent<ButtonSFXHook>();
            hook.Init(this, btn, isBack);
        }
    }

    public void PlayClick(bool isBack = false)
    {
        if (!IsSFXEnabled()) return;
        if (Time.unscaledTime - _lastClickTime < minClickInterval) return;

        AudioClip clip = (isBack && backClip != null) ? backClip : clickClip;
        if (clip == null) return;

        _lastClickTime = Time.unscaledTime;
        PlayClip(clip, clickVolume);
    }

    public void PlayHover()
    {
        if (!IsSFXEnabled() || hoverClip == null) return;
        if (Time.unscaledTime - _lastHoverTime < minHoverInterval) return;

        _lastHoverTime = Time.unscaledTime;
        PlayClip(hoverClip, hoverVolume);
    }

    private bool IsSFXEnabled()
    {
        return PlayerPrefs.GetInt(SettingsSFXToggle.PrefKey, 1) == 1;
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        _buttonAudio.mute = false;
        _buttonAudio.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        _buttonAudio.PlayOneShot(clip, volume);
    }

    private static bool IsBackButtonName(string objName)
    {
        if (string.IsNullOrEmpty(objName)) return false;

        return Regex.IsMatch(
                   objName,
                   @"(^|[^a-zA-Z])(back|close|exit|cancel|return|quit)($|[^a-zA-Z])",
                   RegexOptions.IgnoreCase)
               || objName.StartsWith("Back", System.StringComparison.Ordinal)
               || objName.StartsWith("Close", System.StringComparison.Ordinal)
               || objName.StartsWith("Exit", System.StringComparison.Ordinal)
               || objName.StartsWith("Cancel", System.StringComparison.Ordinal);
    }
}

public class ButtonSFXHook : MonoBehaviour, IPointerEnterHandler
{
    public bool isBackButton;

    private GlobalButtonSFX _manager;
    private Button _button;

    public void Init(GlobalButtonSFX manager, Button button, bool isBack)
    {
        _manager = manager;
        _button = button;
        isBackButton = isBack;
        _button.onClick.AddListener(OnButtonClicked);
    }

    void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        if (_manager != null)
        {
            _manager.PlayClick(isBackButton);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_manager == null || _button == null || !_button.interactable) return;
        _manager.PlayHover();
    }
}