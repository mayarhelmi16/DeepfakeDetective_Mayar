using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderSFX : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Audio Clips")]
    public AudioClip tickClip;  
    public AudioClip dragClip;     
    public AudioClip releaseClip;  

    [Header("Volume & Pitch")]
    [Range(0f, 1f)] public float tickVolume = 0.7f;
    [Range(0f, 1f)] public float dragVolume = 0.35f;
    [Range(0f, 1f)] public float releaseVolume = 0.75f;
    public float minPitch = 0.85f;
    public float maxPitch = 1.25f;

    [Header("Throttling")]
    public float minTickInterval = 0.04f; 
    public float minValueDelta = 0.01f;   

    private Slider _slider;
    private AudioSource _oneShotSource;
    private AudioSource _dragSource;

    private float _lastTickTime = -10f;
    private float _lastDragMoveTime = -10f;
    private float _lastTickNormalizedValue;
    private bool _isPointerDown;
    private bool _hasInitialized;

    void Awake()
    {
        _slider = GetComponent<Slider>();

        _oneShotSource = gameObject.AddComponent<AudioSource>();
        _oneShotSource.playOnAwake = false;
        _oneShotSource.spatialBlend = 0f;

        _dragSource = gameObject.AddComponent<AudioSource>();
        _dragSource.playOnAwake = false;
        _dragSource.loop = true;
        _dragSource.spatialBlend = 0f;
        _dragSource.volume = dragVolume;
        _dragSource.clip = dragClip;

        _lastTickNormalizedValue = _slider.normalizedValue;
    }

    void OnEnable()
    {
        _lastTickNormalizedValue = _slider.normalizedValue;
        _hasInitialized = true;
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        StopDragLoop();
        _isPointerDown = false;
    }

    void Update()
    {
        if (dragClip == null || _dragSource == null) return;

        bool shouldPlayDrag = IsSfxEnabled()
            && _isPointerDown
            && (Time.unscaledTime - _lastDragMoveTime <= 0.1f);

        if (shouldPlayDrag)
        {
            _dragSource.volume = dragVolume;
            _dragSource.pitch = Mathf.Lerp(minPitch, maxPitch, _slider.normalizedValue);
            if (!_dragSource.isPlaying)
                _dragSource.Play();
        }
        else if (_dragSource.isPlaying)
        {
            _dragSource.Stop();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isPointerDown = true;
        _lastTickNormalizedValue = _slider.normalizedValue;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPointerDown = false;
        StopDragLoop();

        if (!IsSfxEnabled() || releaseClip == null) return;

        _oneShotSource.pitch = Mathf.Lerp(minPitch, maxPitch, _slider.normalizedValue);
        _oneShotSource.PlayOneShot(releaseClip, releaseVolume);
    }

    private void OnSliderValueChanged(float _)
    {
        if (!_hasInitialized || !IsSfxEnabled()) return;

        float currentNorm = _slider.normalizedValue;
        float now = Time.unscaledTime;

        _lastDragMoveTime = now;

        if (tickClip == null) return;
        if (now - _lastTickTime < minTickInterval) return;
        if (Mathf.Abs(currentNorm - _lastTickNormalizedValue) < minValueDelta) return;

        _lastTickTime = now;
        _lastTickNormalizedValue = currentNorm;

        _oneShotSource.pitch = Mathf.Lerp(minPitch, maxPitch, currentNorm);
        _oneShotSource.PlayOneShot(tickClip, tickVolume);
    }

    private void StopDragLoop()
    {
        if (_dragSource != null && _dragSource.isPlaying)
            _dragSource.Stop();
    }

    private bool IsSfxEnabled()
    {
        return PlayerPrefs.GetInt("SFX_On", 1) == 1;
    }
}
