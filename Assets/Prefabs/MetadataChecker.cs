// Contributed by Melkha 102678

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MetadataChecker : MonoBehaviour
{
    [Serializable]
    public class LogTab
    {
        public string tabName;
        public Button tabButton;
        public GameObject contentPanel;
    }

    [Serializable]
    public class ClueEntry
    {
        public string shortLabel;
        [Tooltip("Give two contradicting clues the same pairId (e.g. EXIF, HOTEL, FLIGHT). Leave blank for decoys.")]
        public string pairId;
        public Button button;
        [Tooltip("Optional: child highlight Image. Falls back to the Button's own Image if left empty.")]
        public Image highlightImage;
    }

    [Serializable]
    public class PairFinding
    {
        public string pairId;
        [TextArea] public string summaryLine;
    }

    [Header("Tabs")]
    public List<LogTab> tabs = new List<LogTab>();

    [Header("Clues & Findings")]
    public List<ClueEntry> clues = new List<ClueEntry>();
    public List<PairFinding> findings = new List<PairFinding>();
    public int requiredPairsToWin = 3;

    [Header("UI Readouts")]
    public TMP_Text selectionStatusText;
    public TMP_Text progressText;
    public TMP_Text findingsLogText;
    [Tooltip("Enabled once all pairs are verified (e.g. Proceed button or the Wi-Fi hacker trap popup).")]
    public GameObject nextStepObject;

    [Header("Rewards")]
    public string achievementId = "METADATA_SPREE";
    public int correctCredibility = 10;
    public int wrongPenalty = 10;

    // Matches FeedbackRewardManager palette
    private readonly Color colDefault = new Color(0.14f, 0.16f, 0.19f, 0.9f);
    private readonly Color colSelected = new Color(0.91f, 0.78f, 0.56f, 1f);   // #E8C68E
    private readonly Color colSolved = new Color(0.24f, 0.72f, 0.48f, 1f);     // #3DB87A
    private readonly Color colWrong = new Color(0.68f, 0.16f, 0.22f, 1f);      // #AD2938

    private ClueEntry _firstSelected;
    private readonly HashSet<string> _solvedPairs = new HashSet<string>();
    private bool _completed;

    private void Start()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            int idx = i;
            if (tabs[i].tabButton != null)
                tabs[i].tabButton.onClick.AddListener(() => OpenTab(idx));
        }

        foreach (var clue in clues)
        {
            ClueEntry entry = clue;
            if (entry.button != null)
                entry.button.onClick.AddListener(() => SelectClue(entry));
            SetClueColor(entry, colDefault);
        }

        if (nextStepObject != null) nextStepObject.SetActive(false);
        if (findingsLogText != null) findingsLogText.text = "";
        UpdateProgressUI();
        if (selectionStatusText != null) selectionStatusText.text = "Select two contradicting records to cross-check.";

        if (tabs.Count > 0) OpenTab(0);
    }

    public void OpenTab(int index)
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            if (tabs[i].contentPanel != null)
                tabs[i].contentPanel.SetActive(i == index);
        }
    }

    private void SelectClue(ClueEntry clue)
    {
        if (clue == null || IsSolved(clue)) return;

        // First pick
        if (_firstSelected == null)
        {
            _firstSelected = clue;
            SetClueColor(clue, colSelected);
            if (selectionStatusText != null)
                selectionStatusText.text = $"Selected: {clue.shortLabel} — pick a record to compare.";
            return;
        }

        // Clicking the same clue cancels selection
        if (_firstSelected == clue)
        {
            SetClueColor(clue, colDefault);
            _firstSelected = null;
            if (selectionStatusText != null)
                selectionStatusText.text = "Selection cleared.";
            return;
        }

        ClueEntry first = _firstSelected;
        _firstSelected = null;

        bool isMatch = !string.IsNullOrEmpty(clue.pairId) && first.pairId == clue.pairId;

        if (isMatch)
        {
            _solvedPairs.Add(clue.pairId);
            MarkSolved(first);
            MarkSolved(clue);

            string note = GetFindingText(clue.pairId);
            if (findingsLogText != null)
                findingsLogText.text += $"• {note}\n";

            if (selectionStatusText != null)
                selectionStatusText.text = $"MATCH: {note}";

            UpdateProgressUI();

            if (FeedbackRewardManager.Instance != null)
                FeedbackRewardManager.Instance.AddCredibility(correctCredibility, note);

            if (!_completed && _solvedPairs.Count >= requiredPairsToWin)
            {
                _completed = true;
                if (FeedbackRewardManager.Instance != null)
                    FeedbackRewardManager.Instance.UnlockAchievement(achievementId);

                if (nextStepObject != null)
                    nextStepObject.SetActive(true);
            }
        }
        else
        {
            if (selectionStatusText != null)
                selectionStatusText.text = "No contradiction between those two records.";

            if (FeedbackRewardManager.Instance != null)
                FeedbackRewardManager.Instance.AddCredibility(-wrongPenalty, "No contradiction found.");

            StartCoroutine(FlashWrongRoutine(first, clue));
        }
    }

    private IEnumerator FlashWrongRoutine(ClueEntry a, ClueEntry b)
    {
        SetClueColor(a, colWrong);
        SetClueColor(b, colWrong);
        yield return new WaitForSecondsRealtime(0.4f);

        if (!IsSolved(a) && _firstSelected != a) SetClueColor(a, colDefault);
        if (!IsSolved(b) && _firstSelected != b) SetClueColor(b, colDefault);
    }

    private void MarkSolved(ClueEntry entry)
    {
        SetClueColor(entry, colSolved);
        if (entry.button != null) entry.button.interactable = false;
    }

    private bool IsSolved(ClueEntry entry) =>
        !string.IsNullOrEmpty(entry.pairId) && _solvedPairs.Contains(entry.pairId);

    private string GetFindingText(string pairId)
    {
        PairFinding pf = findings.Find(f => f.pairId == pairId);
        return pf != null ? pf.summaryLine : "Contradiction verified!";
    }

    private void SetClueColor(ClueEntry entry, Color color)
    {
        Image img = entry.highlightImage != null
            ? entry.highlightImage
            : (entry.button != null ? entry.button.GetComponent<Image>() : null);
        if (img != null) img.color = color;
    }

    private void UpdateProgressUI()
    {
        if (progressText != null)
            progressText.text = $"VERIFIED: {_solvedPairs.Count} / {requiredPairsToWin}";
    }
}