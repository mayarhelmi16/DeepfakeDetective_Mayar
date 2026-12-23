using System;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)] // Runs after MetadataChecker so listeners aren't wiped
public class FolderTabAnimator : MonoBehaviour
{
    [Serializable]
    public class AnimatedTab
    {
        public Button tabButton;
        public RectTransform contentPanel;

        [HideInInspector] public RectTransform tabRect;
        [HideInInspector] public CanvasGroup panelGroup;
        [HideInInspector] public Vector2 tabBasePos;
        [HideInInspector] public Vector2 panelBasePos;
    }

    [Header("Match MetadataChecker Tab Order")]
    public AnimatedTab[] tabs;

    [Header("Tab Pop-Out")]
    public float activeLiftY = 18f;
    public float activeScale = 1.07f;
    public float tabSpeed = 14f;

    [Header("Page Slide & Fade In")]
    public float panelSlideFromY = -36f;
    public float panelSpeed = 12f;

    [Header("Optional Paper Flip SFX")]
    public AudioSource sfxSource;
    public AudioClip paperFlipClip;

    private int activeIndex = 0;

    void Start()
    {
        if (tabs == null || tabs.Length == 0) return;

        // Lock HorizontalLayoutGroup positions so lifting the active tab doesn't snap back
        if (tabs[0] != null && tabs[0].tabButton != null && tabs[0].tabButton.transform.parent != null)
        {
            var parent = tabs[0].tabButton.transform.parent as RectTransform;
            var hlg = parent != null ? parent.GetComponent<HorizontalLayoutGroup>() : null;
            if (hlg != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
                hlg.enabled = false;
            }
        }

        for (int i = 0; i < tabs.Length; i++)
        {
            var t = tabs[i];
            if (t == null || t.tabButton == null) continue;

            t.tabRect = t.tabButton.GetComponent<RectTransform>();
            t.tabBasePos = t.tabRect.anchoredPosition;

            if (t.contentPanel != null)
            {
                t.panelBasePos = t.contentPanel.anchoredPosition;
                t.panelGroup = t.contentPanel.GetComponent<CanvasGroup>();
                if (t.panelGroup == null)
                    t.panelGroup = t.contentPanel.gameObject.AddComponent<CanvasGroup>();
            }

            int index = i;
            t.tabButton.onClick.AddListener(() => SelectTab(index, playSound: true));
        }

        // Slide in the starting tab silently
        SelectTab(0, playSound: false);
    }

    public void SelectTab(int index, bool playSound = true)
    {
        if (tabs == null || index < 0 || index >= tabs.Length || tabs[index] == null) return;
        if (index < 0 || index >= tabs.Length) return;
        if (playSound && index == activeIndex) return; // Ignore re-clicks on active tab

        activeIndex = index;

        var selected = tabs[index];
        if (selected.contentPanel != null)
        {
            Vector2 startPos = selected.panelBasePos;
            startPos.y += panelSlideFromY;
            selected.contentPanel.anchoredPosition = startPos;

            if (selected.panelGroup != null)
                selected.panelGroup.alpha = 0f;
        }

        if (playSound && sfxSource != null && paperFlipClip != null)
        {
            sfxSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            sfxSource.PlayOneShot(paperFlipClip);
        }
    }

    void Update()
    {
        if (tabs == null || tabs.Length == 0) return;

        float dt = Time.unscaledDeltaTime;
        float tTab = Mathf.Clamp01(dt * tabSpeed);
        float tPanel = Mathf.Clamp01(dt * panelSpeed);

        for (int i = 0; i < tabs.Length; i++)
        {
            var t = tabs[i];
            if (t == null) continue;
            bool isActive = (i == activeIndex);

            if (t.tabRect != null)
            {
                Vector2 targetPos = t.tabBasePos + (isActive ? new Vector2(0f, activeLiftY) : Vector2.zero);
                t.tabRect.anchoredPosition = Vector2.Lerp(t.tabRect.anchoredPosition, targetPos, tTab);

                Vector3 targetScale = isActive ? Vector3.one * activeScale : Vector3.one;
                t.tabRect.localScale = Vector3.Lerp(t.tabRect.localScale, targetScale, tTab);
            }

            if (isActive && t.contentPanel != null && t.contentPanel.gameObject.activeInHierarchy)
            {
                t.contentPanel.anchoredPosition = Vector2.Lerp(
                    t.contentPanel.anchoredPosition,
                    t.panelBasePos,
                    tPanel
                );

                if (t.panelGroup != null)
                    t.panelGroup.alpha = Mathf.Lerp(t.panelGroup.alpha, 1f, tPanel);
            }
        }
    }
}