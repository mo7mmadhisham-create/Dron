using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class uimanager : MonoBehaviour
{
    [System.Serializable]
    public class LevelCard
    {
        public Button button;
        public Image accent;
        public Image[] stars;
        public TMP_Text status;
    }

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject levelPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject failPanel;
    [SerializeField] private GameObject winPanel;

    [Header("Fail Screen")]
    [SerializeField] private TMP_Text failReasonText;
    [SerializeField] private Button checkpointButton;

    [Header("Win Screen")]
    [SerializeField] private TMP_Text winStatsText;
    [SerializeField] private Image[] winStars;

    [Header("Levels")]
    public LevelCard[] cards = System.Array.Empty<LevelCard>();
    public UnityEvent<int> levelSelected = new UnityEvent<int>();
    public int CurrentLevel { get; private set; }

    [SerializeField, Min(1)] private int unlockedLevel = 1;
    private int[] bestStars = System.Array.Empty<int>();

    public bool IsPaused => pausePanel && pausePanel.activeSelf;
    public bool IsPlaying { get; private set; }

    private void Awake()
    {
        if (startPanel) ShowStart();
        else StartSelectedLevel();
    }

    private void ShowPanel(GameObject panel)
    {
        if (startPanel) startPanel.SetActive(panel == startPanel);
        if (levelPanel) levelPanel.SetActive(panel == levelPanel);
        if (pausePanel) pausePanel.SetActive(panel == pausePanel);
        if (failPanel) failPanel.SetActive(panel == failPanel);
        if (winPanel) winPanel.SetActive(panel == winPanel);

        IsPlaying = panel == null;
        Time.timeScale = IsPlaying ? 1f : 0f;
    }

    public void BackToStart() => ShowStart();
    public void OpenLevelPanel() => ShowLevels();

    public void ShowStart()
    {
        if (startPanel) ShowPanel(startPanel);
    }

    public void ShowLevels()
    {
        if (!levelPanel) return;
        ShowPanel(levelPanel);
        for (int i = 0; i < cards.Length; i++)
        {
            LevelCard card = cards[i];
            if (card == null || !card.button) continue;

            bool open = i < unlockedLevel;
            card.button.interactable = open;
            if (card.status) card.status.text = open ? "PLAY" : "LOCKED";
            Color accent = open
                ? new Color32(83, 239, 227, 255) : new Color32(157, 170, 188, 255);
            if (card.status) card.status.color = accent;
            if (card.accent) card.accent.color = accent;
            if (card.stars == null) continue;

            int best = i < bestStars.Length ? bestStars[i] : 0;
            for (int j = 0; j < card.stars.Length; j++)
                if (card.stars[j]) card.stars[j].color = j < best
                    ? new Color32(255, 207, 90, 255) : new Color32(81, 98, 119, 255);
        }
    }

    public void SelectLevel(int level)
    {
        if (level < 1 || level > cards.Length || level > unlockedLevel) return;
        CurrentLevel = level;
        ShowPanel(null);
        levelSelected.Invoke(level);
    }

    public void SetLevelProgress(int unlocked, int[] stars)
    {
        unlockedLevel = Mathf.Clamp(unlocked, 1, Mathf.Max(1, cards.Length));
        bestStars = stars != null ? (int[])stars.Clone() : System.Array.Empty<int>();
        if (levelPanel && levelPanel.activeSelf) ShowLevels();
    }

    public void StartSelectedLevel() => SelectLevel(Mathf.Max(1, CurrentLevel));

    public void TogglePause()
    {
        if (IsPaused) ResumeGame();
        else if (IsPlaying && pausePanel) ShowPanel(pausePanel);
    }

    public void ResumeGame()
    {
        if (IsPaused) ShowPanel(null);
    }

    public void ShowFail(bool cargoDestroyed)
    {
        if (!IsPlaying || !failPanel) return;

        if (failReasonText)
            failReasonText.text = cargoDestroyed ? "Cargo Destroyed!" : "Battery Empty!";
        if (checkpointButton)
            checkpointButton.gameObject.SetActive(cargoDestroyed);

        ShowPanel(failPanel);
    }

    public void ShowWin(float batteryLeft, float integrityPercent)
    {
        DisplayWin(batteryLeft, integrityPercent);
    }

    public void PreviewWin(float batteryLeft, float integrityPercent)
    {
        DisplayWin(batteryLeft, integrityPercent);
    }

    private void DisplayWin(float batteryLeft, float integrityPercent)
    {
        if (!IsPlaying || !winPanel) return;

        batteryLeft = Mathf.Max(0f, batteryLeft);
        integrityPercent = Mathf.Clamp(integrityPercent, 0f, 100f);

        int earnedStars = 1;
        if (integrityPercent >= 50f) earnedStars++;
        if (batteryLeft >= 20f && integrityPercent >= 80f) earnedStars++;

        if (winStatsText)
            winStatsText.text = $"Battery Left: {Mathf.CeilToInt(batteryLeft)}s  |  Integrity: {Mathf.RoundToInt(integrityPercent)}%";

        if (winStars != null)
        {
            for (int i = 0; i < winStars.Length; i++)
            {
                if (winStars[i])
                    winStars[i].color = i < earnedStars ? Color.yellow : Color.gray;
            }
        }

        ShowPanel(winPanel);
    }

    public void RestartLevel() => StartSelectedLevel();

    public void QuitGame()
    {
        Application.Quit();
    }
}
