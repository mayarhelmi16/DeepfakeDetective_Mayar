using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class VillainCallManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text characterName;
    public TMP_Text dialogueText;
    public Button continueButton;

    [Header("Character Portraits")]
    public Image mayaPortrait;
    public Image villainPortrait;

    [Header("Choice UI")]
    public GameObject choicePanel;
    public Button rejectBribeButton;
    public Button acceptBribeButton;

    private int currentLine = 0;
    private bool showingChoices = false;

    private string[] names =
    {
        "MAYA",
        "MAYA",
        "VILLAIN",
        "MAYA",
        "VILLAIN",
        "MAYA",
        "VILLAIN"
    };

    private string[] dialogues =
    {
        "I managed to secure the original evidence. Now I just need to expose whoever is behind this.",
        "Wait... an unknown number?",
        "Good evening, Maya. I believe you have something that belongs to me.",
        "Who is this? How do you know about my investigation?",
        "Let's not waste time. I know you have the original files. I also know what you're planning to do with them.",
        "You're the one behind the leaked video, aren't you?",
        "Smart girl. Here's my offer. Keep those files to yourself, don't publish anything, and I'll make sure you never have to worry about money again."
    };

    void Start()
    {
        dialoguePanel.SetActive(true);
        choicePanel.SetActive(false);

        continueButton.gameObject.SetActive(true);

        continueButton.onClick.AddListener(NextDialogue);
        rejectBribeButton.onClick.AddListener(RejectBribe);
        acceptBribeButton.onClick.AddListener(AcceptBribe);

        currentLine = 0;
        ShowDialogue();
    }

    void ShowDialogue()
    {
        characterName.text = names[currentLine];
        dialogueText.text = dialogues[currentLine];

        // Keep both portraits visible and highlight the speaker.
        Color activeColor = Color.white;
        Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        if (names[currentLine] == "MAYA")
        {
            mayaPortrait.color = activeColor;
            villainPortrait.color = inactiveColor;
        }
        else
        {
            mayaPortrait.color = inactiveColor;
            villainPortrait.color = activeColor;
        }
    }

    public void NextDialogue()
    {
        if (showingChoices) return;

        currentLine++;

        if (currentLine < dialogues.Length)
        {
            ShowDialogue();
        }
        else
        {
            ShowChoices();
        }
    }

    void ShowChoices()
    {
        showingChoices = true;

        dialoguePanel.SetActive(true);
        dialogueText.text =
            "Will you accept the villain's offer or expose the truth?";

        characterName.text = "MAYA";

        continueButton.gameObject.SetActive(false);
        choicePanel.SetActive(true);
    }

    public void RejectBribe()
    {
        SceneManager.LoadScene("GoodEnding");
    }

    public void AcceptBribe()
    {
        SceneManager.LoadScene("BadEnding");
    }
}
