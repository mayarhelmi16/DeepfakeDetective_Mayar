using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Act3ClueCheckController : MonoBehaviour
{
    [Header("Panel & Buttons")]
    public GameObject act3Panel;
    public Button officeCheckButton;
    public Button clubVipCheckButton;
    public Button litteringCheckButton;
    public Button continueToAct4Button;

    [Header("Feedback UI")]
    public TMP_Text statusText;
    public TMP_Text officeResultText;
    public TMP_Text clubVipResultText;
    public TMP_Text litteringResultText;

    [Header("Act 4 Handoff")]
    public GameObject act4Panel;

    [Header("Optional Achievement")]
    public string act3AchievementId = "EvidenceVerified";

    private bool _officeChecked;
    private bool _clubVipChecked;
    private bool _litteringChecked;
    private bool _achievementTriggered;

    private void Awake()
    {
        if (officeCheckButton != null)
            officeCheckButton.onClick.AddListener(VerifyOfficeClip);

        if (clubVipCheckButton != null)
            clubVipCheckButton.onClick.AddListener(VerifyClubVipClip);

        if (litteringCheckButton != null)
            litteringCheckButton.onClick.AddListener(VerifyLitteringClip);

        if (continueToAct4Button != null)
        {
            continueToAct4Button.interactable = false;
            continueToAct4Button.onClick.AddListener(ProceedToAct4);
        }

        ResetChecks();
    }

    public void OpenAct3()
    {
        if (act3Panel != null)
            act3Panel.SetActive(true);
    }

    public void ResetChecks()
    {
        _officeChecked = false;
        _clubVipChecked = false;
        _litteringChecked = false;
        _achievementTriggered = false;

        if (officeResultText != null)
            officeResultText.text = "Office Bribery Clip: Unchecked — Compare with work log";
        if (clubVipResultText != null)
            clubVipResultText.text = "Club VIP Clip: Unchecked — Compare with confrontation record";
        if (litteringResultText != null)
            litteringResultText.text = "Littering Clip: Unchecked — Compare with cleanup event";
        if (statusText != null)
            statusText.text = "Verified: 0 / 3";

        if (continueToAct4Button != null)
            continueToAct4Button.interactable = false;
    }

    public void VerifyOfficeClip()
    {
        _officeChecked = true;
        if (officeResultText != null)
            officeResultText.text = "FAKE / MISMATCH: Original shows normal office work (no lobbyist).";
        EvaluateCompletion();
    }

    public void VerifyClubVipClip()
    {
        _clubVipChecked = true;
        if (clubVipResultText != null)
            clubVipResultText.text = "FAKE / MISMATCH: Original is an anti-corruption confrontation.";
        EvaluateCompletion();
    }

    public void VerifyLitteringClip()
    {
        _litteringChecked = true;
        if (litteringResultText != null)
            litteringResultText.text = "TRUE / MATCH: Matches the real cleanup event.";
        EvaluateCompletion();
    }

    private void EvaluateCompletion()
    {
        int verifiedCount = (_officeChecked ? 1 : 0)
                          + (_clubVipChecked ? 1 : 0)
                          + (_litteringChecked ? 1 : 0);

        if (statusText != null)
            statusText.text = $"Verified: {verifiedCount} / 3";

        if (_officeChecked && _clubVipChecked && _litteringChecked)
        {
            if (continueToAct4Button != null)
                continueToAct4Button.interactable = true;

            TriggerAchievementOnce();
        }
    }

    private void TriggerAchievementOnce()
    {
        if (_achievementTriggered || string.IsNullOrEmpty(act3AchievementId)) return;
        if (FeedbackRewardManager.Instance == null) return;

        _achievementTriggered = true;
        FeedbackRewardManager.Instance.UnlockAchievement(act3AchievementId);
    }

    private void ProceedToAct4()
    {
        if (!(_officeChecked && _clubVipChecked && _litteringChecked)) return;

        if (act3Panel != null)
            act3Panel.SetActive(false);

        if (act4Panel != null)
            act4Panel.SetActive(true);
    }
}