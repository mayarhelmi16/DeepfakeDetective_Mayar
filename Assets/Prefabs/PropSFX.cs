using UnityEngine;
using UnityEngine.EventSystems;

public class PropSFX : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Audio Clips")]
    public AudioClip clickOrGrabClip;  
    public AudioClip releaseClip;       
    public AudioClip playOnEnableClip;  

    [Header("Settings")]
    [Range(0f, 1f)] public float volume = 0.85f;
    public bool randomizePitch = true;
    public float minPitch = 0.94f;
    public float maxPitch = 1.06f;

    [Header("Optional Shared AudioSource (use for objects that turn off mid-sound)")]
    public AudioSource sharedAudioSource;

    private AudioSource _ownSource;

    void Awake()
    {
        if (sharedAudioSource == null)
        {
            _ownSource = gameObject.AddComponent<AudioSource>();
            _ownSource.playOnAwake = false;
            _ownSource.spatialBlend = 0f;
        }
    }

    void OnEnable()
    {
        if (playOnEnableClip != null)
            PlayClip(playOnEnableClip);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (clickOrGrabClip != null)
            PlayClip(clickOrGrabClip);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (releaseClip != null)
            PlayClip(releaseClip);
    }

    public void PlayCustomClip(AudioClip clip)
    {
        if (clip != null)
            PlayClip(clip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (PlayerPrefs.GetInt("SFX_On", 1) != 1) return;

        AudioSource src = sharedAudioSource != null ? sharedAudioSource : _ownSource;
        if (src == null) return;

        if (src == _ownSource)
            src.pitch = randomizePitch ? Random.Range(minPitch, maxPitch) : 1f;

        src.PlayOneShot(clip, volume);
    }
}