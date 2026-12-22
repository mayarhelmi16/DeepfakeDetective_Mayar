
//Contributed by Melkha 102678
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class FeedbackRewardUIBuilder
{
    [MenuItem("Tools/Midnight Payoff/Build Feedback & Reward UI")]
    public static void BuildUI()
    {
        // 1. Root Persistent Manager + Overlay Canvas
        GameObject root = new GameObject("FeedbackRewardSystem");
        FeedbackRewardManager mgr = root.AddComponent<FeedbackRewardManager>();

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // Always above dialogue & menus

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        root.AddComponent<GraphicRaycaster>();

        Color noirBg = new Color(0.086f, 0.071f, 0.090f, 0.94f);     // #161217
        Color noirGold = new Color(0.91f, 0.78f, 0.56f, 1f);         // #E8C68E
        Color noirCrimson = new Color(0.545f, 0.149f, 0.208f, 1f);   // #8B2635
        Color parchment = new Color(0.78f, 0.73f, 0.67f, 1f);

        // 2. Subtle Screen Flash Vignette
        GameObject flashObj = CreatePanel("ScreenFlashVignette", root.transform, new Color(0, 0, 0, 0));
        RectTransform flashRt = flashObj.GetComponent<RectTransform>();
        flashRt.anchorMin = Vector2.zero;
        flashRt.anchorMax = Vector2.one;
        flashRt.offsetMin = Vector2.zero;
        flashRt.offsetMax = Vector2.zero;
        Image flashImg = flashObj.GetComponent<Image>();
        flashImg.raycastTarget = false;
        mgr.screenFlashVignette = flashImg;

        // 3. Credibility Meter 
        GameObject credPanel = CreatePanel("CredibilityPanel", root.transform, noirBg);
        RectTransform credRt = credPanel.GetComponent<RectTransform>();
        credRt.anchorMin = new Vector2(0, 1);
        credRt.anchorMax = new Vector2(0, 1);
        credRt.pivot = new Vector2(0, 1);
        credRt.anchoredPosition = new Vector2(36, -30);
        credRt.sizeDelta = new Vector2(340, 74);
        AddOutline(credPanel, noirGold, 2f);
        mgr.credibilityContainer = credRt;

        TMP_Text credText = CreateText("CredibilityLabel", credPanel.transform, "CREDIBILITY  50%", 20, noirGold, TextAlignmentOptions.Left);
        RectTransform credTextRt = credText.rectTransform;
        credTextRt.anchorMin = new Vector2(0, 1);
        credTextRt.anchorMax = new Vector2(1, 1);
        credTextRt.pivot = new Vector2(0.5f, 1);
        credTextRt.anchoredPosition = new Vector2(0, -10);
        credTextRt.sizeDelta = new Vector2(-32, 28);
        mgr.credibilityPercentText = credText;

        // Slider
        GameObject sliderObj = new GameObject("CredibilitySlider", typeof(RectTransform), typeof(Slider));
        sliderObj.transform.SetParent(credPanel.transform, false);
        RectTransform sliderRt = sliderObj.GetComponent<RectTransform>();
        sliderRt.anchorMin = new Vector2(0, 0);
        sliderRt.anchorMax = new Vector2(1, 0);
        sliderRt.pivot = new Vector2(0.5f, 0);
        sliderRt.anchoredPosition = new Vector2(0, 14);
        sliderRt.sizeDelta = new Vector2(-32, 16);

        GameObject bg = CreatePanel("Background", sliderObj.transform, new Color(0.2f, 0.16f, 0.18f, 1f));
        Stretch(bg.GetComponent<RectTransform>());

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderObj.transform, false);
        Stretch(fillArea.GetComponent<RectTransform>());

        GameObject fill = CreatePanel("Fill", fillArea.transform, noirGold);
        Stretch(fill.GetComponent<RectTransform>());

        Slider slider = sliderObj.GetComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.fillRect = fill.GetComponent<RectTransform>();
        mgr.credibilitySlider = slider;
        mgr.credibilityFillImage = fill.GetComponent<Image>();

        TMP_Text deltaText = CreateText("FloatingDelta", credPanel.transform, "+10%", 24, noirGold, TextAlignmentOptions.Right);
        deltaText.fontStyle = FontStyles.Bold;
        mgr.floatingDeltaText = deltaText;

        // 4. Achievement Card
        GameObject achCard = CreatePanel("AchievementCard", root.transform, noirBg);
        RectTransform achRt = achCard.GetComponent<RectTransform>();
        achRt.anchorMin = new Vector2(1, 0);
        achRt.anchorMax = new Vector2(1, 0);
        achRt.pivot = new Vector2(1, 0);
        achRt.anchoredPosition = new Vector2(-36, 110);
        achRt.sizeDelta = new Vector2(440, 112);
        AddOutline(achCard, noirGold, 2.5f);
        achCard.AddComponent<Mask>().showMaskGraphic = true;
        mgr.achievementCard = achRt;
        mgr.achievementCanvasGroup = achCard.AddComponent<CanvasGroup>();

        // Left Crimson Strip
        GameObject leftStrip = CreatePanel("AccentStrip", achCard.transform, noirCrimson);
        RectTransform stripRt = leftStrip.GetComponent<RectTransform>();
        stripRt.anchorMin = new Vector2(0, 0);
        stripRt.anchorMax = new Vector2(0, 1);
        stripRt.pivot = new Vector2(0, 0.5f);
        stripRt.sizeDelta = new Vector2(8, 0);

        // Badge Icon Frame
        GameObject iconFrame = CreatePanel("IconFrame", achCard.transform, new Color(0.18f, 0.13f, 0.15f, 1f));
        RectTransform iconRt = iconFrame.GetComponent<RectTransform>();
        iconRt.anchorMin = new Vector2(0, 0.5f);
        iconRt.anchorMax = new Vector2(0, 0.5f);
        iconRt.pivot = new Vector2(0, 0.5f);
        iconRt.anchoredPosition = new Vector2(22, 0);
        iconRt.sizeDelta = new Vector2(74, 74);
        AddOutline(iconFrame, noirGold, 1.5f);
        mgr.achievementIconImage = iconFrame.GetComponent<Image>();

        // Texts
        TMP_Text achHeader = CreateText("Header", achCard.transform, "ACHIEVEMENT UNLOCKED", 14, noirGold, TextAlignmentOptions.Left);
        achHeader.fontStyle = FontStyles.Bold;
        achHeader.characterSpacing = 3f;
        PositionInCard(achHeader.rectTransform, 112, -14, 310, 22);
        mgr.achievementHeaderText = achHeader;

        TMP_Text achTitle = CreateText("Title", achCard.transform, "EAGLE EYE", 22, Color.white, TextAlignmentOptions.Left);
        achTitle.fontStyle = FontStyles.Bold;
        PositionInCard(achTitle.rectTransform, 112, -38, 310, 28);
        mgr.achievementTitleText = achTitle;

        TMP_Text achDesc = CreateText("Description", achCard.transform, "Spotted the lip-sync mismatch.", 15, parchment, TextAlignmentOptions.Left);
        achDesc.textWrappingMode = TextWrappingModes.Normal;
        PositionInCard(achDesc.rectTransform, 112, -68, 310, 38);
        mgr.achievementDescText = achDesc;

        // Gold Shimmer Bar for achievement card
        GameObject shimmer = CreatePanel("ShimmerBar", achCard.transform, new Color(1f, 0.9f, 0.6f, 0.25f));
        RectTransform shimmerRt = shimmer.GetComponent<RectTransform>();
        shimmerRt.sizeDelta = new Vector2(45, 180);
        shimmerRt.localRotation = Quaternion.Euler(0, 0, -22f);
        shimmerRt.anchoredPosition = new Vector2(-350, 0);
        shimmer.GetComponent<Image>().raycastTarget = false;
        mgr.achievementShimmerBar = shimmerRt;

        // 5. Action Feedback Toast 
        GameObject toast = CreatePanel("FeedbackToast", root.transform, noirBg);
        RectTransform toastRt = toast.GetComponent<RectTransform>();
        toastRt.anchorMin = new Vector2(0.5f, 1);
        toastRt.anchorMax = new Vector2(0.5f, 1);
        toastRt.pivot = new Vector2(0.5f, 1);
        toastRt.anchoredPosition = new Vector2(0, -40);
        toastRt.sizeDelta = new Vector2(460, 74);
        AddOutline(toast, noirGold, 1.5f);
        mgr.toastContainer = toastRt;
        mgr.toastCanvasGroup = toast.AddComponent<CanvasGroup>();

        GameObject toastAccent = CreatePanel("Accent", toast.transform, noirCrimson);
        RectTransform taRt = toastAccent.GetComponent<RectTransform>();
        taRt.anchorMin = new Vector2(0, 0);
        taRt.anchorMax = new Vector2(0, 1);
        taRt.pivot = new Vector2(0, 0.5f);
        taRt.sizeDelta = new Vector2(8, 0);
        mgr.toastAccentBar = toastAccent.GetComponent<Image>();
        
        TMP_Text toastTitle = CreateText("ToastTitle", toast.transform, "CLUE VERIFIED", 16, noirGold, TextAlignmentOptions.Left);
        toastTitle.fontStyle = FontStyles.Bold;
        PositionInCard(toastTitle.rectTransform, 22, -12, 420, 22);
        mgr.toastTitleText = toastTitle;

        TMP_Text toastMsg = CreateText("ToastMsg", toast.transform, "Lip-sync mismatch logged.", 16, Color.white, TextAlignmentOptions.Left);
        PositionInCard(toastMsg.rectTransform, 22, -38, 420, 26);
        mgr.toastMessageText = toastMsg;

        Selection.activeGameObject = root;
        Debug.Log("Midnight Payoff Feedback & Reward UI built! Press Play and hit F1, F2, F3, or F4 to test.");
    }
    // Helper methods for creating UI elements
    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }
    // Helper method to create TextMeshProUGUI text elements
    private static TMP_Text CreateText(string name, Transform parent, string content, float size, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }
    // Helper method to add an outline effect to a UI element
    private static void AddOutline(GameObject go, Color color, float thickness)
    {
        Outline o = go.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(thickness, -thickness);
    }
    // Helper method to stretch a RectTransform to fill its parent
    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
    // Helper method to position a RectTransform within a card-like UI element
    private static void PositionInCard(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }
}