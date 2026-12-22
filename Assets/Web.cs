using UnityEngine;

using UnityEngine.SceneManagement;

using TMPro;

using UnityEngine.UI;



public class Web : MonoBehaviour

{

public TMP_Text characterName;

public TMP_Text dialogueText;

public Image characterPortrait;



public Sprite[] mayaExpressions;



[Header("Feedback & Rewards")]

public string lastLineAchievementId = "Start";

private bool _achievementTriggered = false;



private int currentLine = 0;



private string[] names =

{

"MAYA",

"MAYA",

"MAYA",

"(VIDEO CALL) CHIEF EDITOR",

"MAYA",

"MAYA"

};



private string[] dialogues =

{

"Help me publish the story before the board can suppress it.",

"Oh no... The backup server is encrypted!",

"Help me solve the riddle to publish the truth!",

};



void Start()

{

ShowDialogue();

}



private bool _dialogueFinished = false;

public void NextDialogue()
{
    // Press after the final message: go to the video scene
    if (_dialogueFinished)
    {
        SceneManager.LoadScene("WebGame");
        return;
    }

    currentLine++;

    if (currentLine < dialogues.Length)
    {
        ShowDialogue();
    }
    else
    {
        dialogueText.text = "Enter the correct password to unlock the backup server before the board can bury the story...";
        TriggerLastLineAchievement();
        _dialogueFinished = true;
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

}

private void TriggerLastLineAchievement()

{

if (_achievementTriggered || string.IsNullOrEmpty(lastLineAchievementId)) return;

if (FeedbackRewardManager.Instance == null) return;



_achievementTriggered = true;

FeedbackRewardManager.Instance.UnlockAchievement(lastLineAchievementId);

}



}