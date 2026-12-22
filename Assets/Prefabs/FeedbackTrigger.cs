using UnityEngine;

public class FeedbackTrigger : MonoBehaviour
{
    [Header("Default Credibility Amounts")]
    public int correctAmount = 15;
    public int wrongAmount = -15;

    [Header("Toast Settings")]
    public string toastTitle = "CLUE VERIFIED";
    public string toastMessage = "New Evidence Logged";
    public bool toastIsPositive = true;

    public void ShowToast()
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.ShowFeedbackToast(toastTitle, toastMessage, toastIsPositive);
    }

    public void ShowToastMessage(string message)
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.ShowFeedbackToast(toastTitle, message, toastIsPositive);
    }

    public void CorrectWithToast()
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.AddCredibility(correctAmount);
        FeedbackRewardManager.Instance.ShowFeedbackToast(toastTitle, toastMessage, true);
    }

    public void Unlock(string achievementId)
    {
        if (FeedbackRewardManager.Instance == null)
        {
            Debug.LogWarning("[FeedbackTrigger] FeedbackRewardManager not found — start Play Mode from MainMenu.");
            return;
        }
        FeedbackRewardManager.Instance.UnlockAchievement(achievementId);
    }

   
    public void ChangeCredibility(int amount)
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.AddCredibility(amount);
    }

    
    public void CorrectAndUnlock(string achievementId)
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.AddCredibility(correctAmount);
        FeedbackRewardManager.Instance.UnlockAchievement(achievementId);
    }

    
    public void WrongChoice()
    {
        if (FeedbackRewardManager.Instance == null) return;
        FeedbackRewardManager.Instance.AddCredibility(wrongAmount);
    }
}