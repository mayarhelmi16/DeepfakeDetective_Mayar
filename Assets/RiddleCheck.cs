
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class RiddleCheck : MonoBehaviour
{
    public TMP_InputField answerInput;
    public Button publishButton;
    public TMP_Text feedbackText;

    public string correctAnswer = "CAMERA";
    public string nextSceneName = "VillainCall";

    void Start()
    {
        if (publishButton != null)
            publishButton.interactable = false;

        if (answerInput != null)
            answerInput.onValueChanged.AddListener(CheckTyping);

        if (feedbackText != null)
            feedbackText.text = "";
    }

    void CheckTyping(string userInput)
    {
        bool isCorrect = string.Equals(
            userInput.Trim(),
            correctAnswer.Trim(),
            System.StringComparison.OrdinalIgnoreCase
        );

        if (publishButton != null)
            publishButton.interactable = isCorrect;

        if (feedbackText != null)
            feedbackText.text = isCorrect
                ? "Access granted! Click Publish."
                : "";
    }

    public void OnPublishClicked()
    {
        if (answerInput == null) return;

        bool isCorrect = string.Equals(
            answerInput.text.Trim(),
            correctAnswer.Trim(),
            System.StringComparison.OrdinalIgnoreCase
        );

        if (!isCorrect)
        {
            if (feedbackText != null)
                feedbackText.text = "Wrong answer. Try again.";
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
