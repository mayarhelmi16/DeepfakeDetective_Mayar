using UnityEngine;

public class FeedbackTrigger : MonoBehaviour
{
    [Header("Default Credibility Amounts")]
    public int correctAmount = 15;
    public int wrongAmount = -15;

    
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