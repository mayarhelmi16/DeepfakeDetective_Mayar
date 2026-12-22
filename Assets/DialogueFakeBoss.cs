using UnityEngine;

using UnityEngine.SceneManagement;

using TMPro;

using UnityEngine.UI;



public class DialogueFakeBoss : MonoBehaviour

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

"Oh no... Someone is trying to frame the Minister. I need to find out who is behind this.",

"(Maya's phone rings)",

"Huh? Why is Chief Editor calling me? I thought he was on vacation.",

"Drop the story. The board is spiking it. A malware payload was just detected on your work laptop—disconnect it from the network and hand it to IT immediately.",

"Wait... This is a fake video call... Your face is glitching! (Immediately hangs up)",

"I need to verify the evidence and publish the story..."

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
        SceneManager.LoadScene("beforeWebGame");
        return;
    }

    currentLine++;

    if (currentLine < dialogues.Length)
    {
        ShowDialogue();
    }
    else
    {
        dialogueText.text = "before the board can bury it...";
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