using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text characterName;
    public TMP_Text dialogueText;
    public Image characterPortrait;

    public Sprite[] mayaExpressions;

    [Header("Feedback & Rewards")]
    public string lastLineAchievementId = "Start";
    private bool _achievementTriggered = false;

    [Header("Scene Transition")]
    public string nextSceneName = "VideoSamples";

    private int currentLine = 0;

    private string[] names =
    {
        "MAYA",
        "MAYA",
        "MAYA",
        "MAYA",
        "MAYA",
        "MAYA"
    };

    private string[] dialogues =
    {
        "Another late night. I really need to stop bringing work home.",
        "Wait... what's this? A leaked video of the Minister accepting a bribe?",
        "It was uploaded just a few hours ago. And it's already everywhere.",
        "The footage looks convincing... but something feels wrong.",
        "If this is real, it could destroy his career. If it's fake, someone wants the public to believe it.",
        "I need to investigate before anyone publishes the wrong story."
    };

    void Start()
    {
        ShowDialogue();
    }

    public void NextDialogue()
    {
        currentLine++;

        if (currentLine < dialogues.Length)
        {
            ShowDialogue();
        }
        else
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }

    void ShowDialogue()
    {
        characterName.text = names[currentLine];
        dialogueText.text = dialogues[currentLine];

        if (mayaExpressions.Length > 0)
        {
            int expressionIndex = Mathf.Min(currentLine, mayaExpressions.Length - 1);

            if (mayaExpressions[expressionIndex] != null)
            {
                characterPortrait.sprite = mayaExpressions[expressionIndex];
            }
        }
    
   if (currentLine == dialogues.Length - 1)
        {
            TriggerLastLineAchievement();
}
    }

    private void TriggerLastLineAchievement()
{
    if (_achievementTriggered || string.IsNullOrEmpty(lastLineAchievementId)) return;
    if (FeedbackRewardManager.Instance == null) return;

    _achievementTriggered = true;
    FeedbackRewardManager.Instance.UnlockAchievement(lastLineAchievementId);
    }
}