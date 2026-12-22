//Contributed by Melkha 102678

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class FeedbackRewardManager : MonoBehaviour
{
    public static FeedbackRewardManager Instance { get; private set; }

    [Serializable]
    public class Achievement
    {
        public string id;
        public string title;
        public string description;
        public Sprite icon;
        [HideInInspector] public bool unlocked;
    }
    
    [Header("1. Credibility Meter UI")]
    public Slider credibilitySlider;
    public Image credibilityFillImage;
    public TMP_Text credibilityPercentText;
    public RectTransform credibilityContainer;
    public TMP_Text floatingDeltaText;
    [Range(0, 100)] public int currentCredibility = 50;

    [Header("2.  Achievement Popup UI")]
    public RectTransform achievementCard;
    public CanvasGroup achievementCanvasGroup;
    public Image achievementIconImage;
    public TMP_Text achievementHeaderText;
    public TMP_Text achievementTitleText;
    public TMP_Text achievementDescText;
    public RectTransform achievementShimmerBar;

    [Header("3. Action Feedback Toast & Vignette")]
    public RectTransform toastContainer;
    public CanvasGroup toastCanvasGroup;
    public Image toastAccentBar;
    public TMP_Text toastTitleText;
    public TMP_Text toastMessageText;
    public Image screenFlashVignette;

    [Header("4. Audio")]
    public AudioSource sfxSource;
    public AudioClip customAchievementClip;
    public AudioClip customPositiveClip;
    public AudioClip customNegativeClip;
    [Range(0f, 1f)] public float achievementVolume = 1f;
    [Range(0f, 1f)] public float credibilityVolume = 0.35f;

    [Header("5. GDD Achievement Catalog")]
    public List<Achievement> achievements = new List<Achievement>
    {
        new Achievement { id = "Start", title = "START DIGGING", description = "Started investigating the leaked midnight video." },
        new Achievement { id = "EAGLE_EYE", title = "EAGLE EYE", description = "Spotted the lip-sync mismatch in the footage." },
        new Achievement { id = "PIXEL_TAIL", title = "PIXEL TAIL", description = "Detected jawline blurring and flickering anomalies." },
        new Achievement { id = "METADATA_SPREE", title = "METADATA SPREE", description = "Cross-checked wiped EXIF data and flight records." },
        new Achievement { id = "WHO'S", title = "WHO'S THE HACKER NOW?", description = "Disconnected Wi-Fi to stop the deepfake hacker trap." },
        new Achievement { id = "TRUST_ISSUE", title = "TRUST ISSUE", description = "Verified the real Chief Editor on the landline." },
        new Achievement { id = "POTS", title = "POTS' O GOLD", description = "Exposed the deepfake and unlocked the True Ending." }
    };

   
    private readonly Color colGold = new Color(0.91f, 0.78f, 0.56f, 1f);      // #E8C68E
    private readonly Color colCrimson = new Color(0.68f, 0.16f, 0.22f, 1f);   // #AD2938
    private readonly Color colEmerald = new Color(0.24f, 0.72f, 0.48f, 1f);   // #3DB87A

    private readonly Queue<Achievement> _achievementQueue = new Queue<Achievement>();
    private bool _isShowingAchievement;
    private Coroutine _credibilityRoutine;
    private Coroutine _toastRoutine;
    private Coroutine _flashRoutine;
    private Vector2 _credibilityOriginPos;

    private AudioClip _synthAchievement;
    private AudioClip _synthPositive;
    private AudioClip _synthNegative;
    
    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (credibilityContainer == null) return;


        bool isMenuScene = scene.name.Contains("Menu") || scene.name.Contains("Information") || scene.name.Contains("Help");
        credibilityContainer.gameObject.SetActive(!isMenuScene);
    }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        BuildProceduralAudio();
        LoadUnlockedAchievements();

        if (credibilityContainer != null)
            _credibilityOriginPos = credibilityContainer.anchoredPosition;

        if (achievementCard != null)
        {
            achievementCanvasGroup.alpha = 0f;
            achievementCard.gameObject.SetActive(false);
        }

        if (toastContainer != null)
        {
            toastCanvasGroup.alpha = 0f;
            toastContainer.gameObject.SetActive(false);
        }

        if (floatingDeltaText != null) floatingDeltaText.alpha = 0f;
        if (screenFlashVignette != null) screenFlashVignette.color = new Color(0, 0, 0, 0);

        SetCredibilityInstant(currentCredibility);
    }

    // For testing purposes, you can use the following key bindings in the Unity Editor:
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) UnlockAchievement("Start");
        if (Input.GetKeyDown(KeyCode.F2)) UnlockAchievement("WHO'S");
        if (Input.GetKeyDown(KeyCode.F3)) AddCredibility(15, "Clue Verified!");
        if (Input.GetKeyDown(KeyCode.F4)) AddCredibility(-15, "Wrong Tag!");
    }
    [ContextMenu("Test: Unlock Start Digging")]
    private void TestAch1()
    {
        ResetAllAchievements();
        UnlockAchievement("Start");
    }

    [ContextMenu("Test: Unlock Who's the Hacker Now?")]
    private void TestAch2() => UnlockAchievement("WHO'S THE HACKER NOW?");
    [ContextMenu("Test: +15 Credibility")]
    private void TestCredUp() => AddCredibility(15, "Clue Verified!");

    [ContextMenu("Test: -15 Credibility")]
    private void TestCredDown() => AddCredibility(-15, "Wrong Tag!");

    [ContextMenu("Test: Reset All Achievements")]
    private void TestReset() => ResetAllAchievements();


    public void UnlockAchievement(string achievementId)
    {
        Achievement ach = achievements.Find(a => a.id == achievementId);
        if (ach == null)
        {
            Debug.LogWarning($"[FeedbackReward] Achievement ID '{achievementId}' not found.");
            return;
        }

        if (ach.unlocked) return;

        ach.unlocked = true;
        PlayerPrefs.SetInt("ACH_" + ach.id, 1);
        PlayerPrefs.Save();

        _achievementQueue.Enqueue(ach);
        if (!_isShowingAchievement)
            StartCoroutine(ProcessAchievementQueue());
    }

    public void AddCredibility(int delta, string reason = "")
    {
        int oldVal = currentCredibility;
        currentCredibility = Mathf.Clamp(currentCredibility + delta, 0, 100);

        bool isPositive = delta >= 0;
        PlaySfx(isPositive ? (customPositiveClip ?? _synthPositive) : (customNegativeClip ?? _synthNegative), 0.7f);
        FlashScreen(isPositive ? colEmerald : colCrimson, 0.14f);

        if (_credibilityRoutine != null) StopCoroutine(_credibilityRoutine);
        _credibilityRoutine = StartCoroutine(AnimateCredibilityRoutine(oldVal, currentCredibility, delta));

        if (!string.IsNullOrWhiteSpace(reason))
        {
            string header = isPositive ? "CREDIBILITY UP" : "CREDIBILITY PENALTY";
            ShowFeedbackToast(header, reason, isPositive);
        }
    }

    public void ShowFeedbackToast(string title, string message, bool isPositive = true)
    {
        if (toastContainer == null) return;
        if (_toastRoutine != null) StopCoroutine(_toastRoutine);
        _toastRoutine = StartCoroutine(AnimateToastRoutine(title, message, isPositive));
    }

    public void ResetAllAchievements()
    {
        foreach (var ach in achievements)
        {
            ach.unlocked = false;
            PlayerPrefs.DeleteKey("ACH_" + ach.id);
        }
        PlayerPrefs.Save();
    }

    //achievement queue processing

    private IEnumerator ProcessAchievementQueue()
    {
        _isShowingAchievement = true;

        while (_achievementQueue.Count > 0)
        {
            Achievement ach = _achievementQueue.Dequeue();
            yield return StartCoroutine(ShowSteamPopupRoutine(ach));
            yield return new WaitForSecondsRealtime(0.25f);
        }

        _isShowingAchievement = false;
    }

    private IEnumerator ShowSteamPopupRoutine(Achievement ach)
    {
        if (achievementCard == null) yield break;

        achievementCard.gameObject.SetActive(true);
        if (achievementHeaderText != null) achievementHeaderText.text = "ACHIEVEMENT UNLOCKED";
        if (achievementTitleText != null) achievementTitleText.text = ach.title;
        if (achievementDescText != null) achievementDescText.text = ach.description;
        if (achievementIconImage != null && ach.icon != null) achievementIconImage.sprite = ach.icon;

        PlaySfx(customAchievementClip ?? _synthAchievement, 0.85f);
        FlashScreen(colGold, 0.12f);

        Vector2 shownPos = new Vector2(-36f, 110f);   
        Vector2 hiddenPos = new Vector2(460f, 110f);  

        // Slide In 
        float t = 0f;
        float slideInDuration = 0.45f;
        while (t < slideInDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / slideInDuration);
            float ease = EaseOutBack(p);
            achievementCard.anchoredPosition = Vector2.LerpUnclamped(hiddenPos, shownPos, ease);
            achievementCanvasGroup.alpha = Mathf.Clamp01(p * 2.2f);
            yield return null;
        }
        achievementCard.anchoredPosition = shownPos;
        achievementCanvasGroup.alpha = 1f;

        // Gold Shimmer 
        if (achievementShimmerBar != null)
        {
            float st = 0f;
            float shimmerDur = 0.55f;
            while (st < shimmerDur)
            {
                st += Time.unscaledDeltaTime;
                float sp = Mathf.Clamp01(st / shimmerDur);
                float x = Mathf.Lerp(-260f, 260f, sp);
                achievementShimmerBar.anchoredPosition = new Vector2(x, 0f);
                yield return null;
            }
            achievementShimmerBar.anchoredPosition = new Vector2(-350f, 0f);
        }

        //  Hold on screen
        yield return new WaitForSecondsRealtime(3.2f);

        // Smooth Slide Out
        t = 0f;
        float slideOutDuration = 0.35f;
        while (t < slideOutDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / slideOutDuration);
            float ease = p * p;
            achievementCard.anchoredPosition = Vector2.Lerp(shownPos, hiddenPos, ease);
            achievementCanvasGroup.alpha = 1f - p;
            yield return null;
        }

        achievementCard.gameObject.SetActive(false);
    }

    //credibility meter animation
    private void SetCredibilityInstant(int val)
    {
        if (credibilitySlider != null)
        {
            credibilitySlider.minValue = 0;
            credibilitySlider.maxValue = 100;
            credibilitySlider.value = val;
        }
        if (credibilityPercentText != null)
            credibilityPercentText.text = $"CREDIBILITY  {val}%";
    }

    private IEnumerator AnimateCredibilityRoutine(int fromVal, int toVal, int delta)
    {
        bool isPositive = delta >= 0;
        Color flashColor = isPositive ? colEmerald : colCrimson;

        if (floatingDeltaText != null)
        {
            floatingDeltaText.text = isPositive ? $"+{delta}%" : $"{delta}%";
            floatingDeltaText.color = flashColor;
            floatingDeltaText.alpha = 1f;
            floatingDeltaText.rectTransform.anchoredPosition = new Vector2(140f, 0f);
        }

        float t = 0f;
        float dur = 0.55f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / dur);
            float ease = 1f - Mathf.Pow(1f - p, 3f);

            float cur = Mathf.Lerp(fromVal, toVal, ease);
            if (credibilitySlider != null) credibilitySlider.value = cur;
            if (credibilityPercentText != null) credibilityPercentText.text = $"CREDIBILITY  {Mathf.RoundToInt(cur)}%";
            if (credibilityFillImage != null) credibilityFillImage.color = Color.Lerp(flashColor, colGold, p);

            if (floatingDeltaText != null)
            {
                floatingDeltaText.rectTransform.anchoredPosition = new Vector2(140f, Mathf.Lerp(0f, 34f, ease));
                floatingDeltaText.alpha = 1f - p;
            }

            if (!isPositive && credibilityContainer != null && p < 0.5f)
            {
                float shake = Mathf.Sin(t * 75f) * (1f - p * 2f) * 7f;
                credibilityContainer.anchoredPosition = _credibilityOriginPos + new Vector2(shake, 0f);
            }

            yield return null;
        }

        SetCredibilityInstant(toVal);
        if (credibilityFillImage != null) credibilityFillImage.color = colGold;
        if (credibilityContainer != null) credibilityContainer.anchoredPosition = _credibilityOriginPos;
        if (floatingDeltaText != null) floatingDeltaText.alpha = 0f;
    }

   //Action feedback

    private IEnumerator AnimateToastRoutine(string title, string message, bool isPositive)
    {
        toastContainer.gameObject.SetActive(true);
        if (toastTitleText != null) toastTitleText.text = title;
        if (toastMessageText != null) toastMessageText.text = message;
        if (toastAccentBar != null) toastAccentBar.color = isPositive ? colEmerald : colCrimson;

        Vector2 shownPos = new Vector2(0f, -40f);
        Vector2 hiddenPos = new Vector2(0f, 70f);

        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / 0.3f);
            toastContainer.anchoredPosition = Vector2.Lerp(hiddenPos, shownPos, EaseOutBack(p));
            toastCanvasGroup.alpha = p;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(2.2f);

        t = 0f;
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / 0.25f);
            toastContainer.anchoredPosition = Vector2.Lerp(shownPos, hiddenPos, p);
            toastCanvasGroup.alpha = 1f - p;
            yield return null;
        }

        toastContainer.gameObject.SetActive(false);
    }

    private void FlashScreen(Color color, float maxAlpha)
    {
        if (screenFlashVignette == null) return;
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashRoutine(color, maxAlpha));
    }

    private IEnumerator FlashRoutine(Color color, float maxAlpha)
    {
        float t = 0f;
        float dur = 0.35f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(maxAlpha, 0f, t / dur);
            screenFlashVignette.color = new Color(color.r, color.g, color.b, a);
            yield return null;
        }
        screenFlashVignette.color = new Color(0, 0, 0, 0);
    }

    //audio synthesis for achievement chimes 

    
    private void BuildProceduralAudio()
    {
        _synthAchievement = CreateChime(new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.11f, 0.55f); 
        _synthPositive = CreateChime(new float[] { 587.33f, 880f }, 0.08f, 0.25f);
        _synthNegative = CreateChime(new float[] { 196f, 146.83f }, 0.12f, 0.3f);
    }

    private AudioClip CreateChime(float[] freqs, float noteGap, float tail)
    {
        int sr = 44100;
        float totalDur = freqs.Length * noteGap + tail;
        int samples = Mathf.CeilToInt(sr * totalDur);
        float[] data = new float[samples];

        for (int n = 0; n < freqs.Length; n++)
        {
            int start = Mathf.FloorToInt(n * noteGap * sr);
            float f = freqs[n];
            for (int i = start; i < samples; i++)
            {
                float localT = (i - start) / (float)sr;
                float env = Mathf.Exp(-localT * 6.5f) * Mathf.Clamp01(localT * 60f);
                data[i] += (Mathf.Sin(2f * Mathf.PI * f * localT) * 0.6f +
                            Mathf.Sin(2f * Mathf.PI * f * 2f * localT) * 0.2f) * env * 0.35f;
            }
        }

        AudioClip clip = AudioClip.Create("ProceduralSfx", samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    private void PlaySfx(AudioClip clip, float volume)
    {
        if (sfxSource == null || clip == null) return;

        if (clip == customAchievementClip || clip == _synthAchievement)
        {
            volume *= 0.2f; 
        }
        else if (clip == customPositiveClip || clip == customNegativeClip ||
                 clip == _synthPositive || clip == _synthNegative)
        {
            volume *= 0.1f; 
        }

        sfxSource.PlayOneShot(clip, volume);
    }

    private void LoadUnlockedAchievements()
    {
        foreach (var ach in achievements)
            ach.unlocked = PlayerPrefs.GetInt("ACH_" + ach.id, 0) == 1;
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}