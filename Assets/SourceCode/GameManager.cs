using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private const float PickupBobAmplitude = 0.045f;
    private const float PickupBobAngularSpeed = 3f;

    private struct PickupBobState
    {
        public Transform target;
        public Vector3 restingPosition;
        public float phase;
        public float amplitude;
    }

    [Header("UI Elements")]
    public Text trashText;
    public Text timerText;
    public Text winStarsText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Star Objectives")]
    [Tooltip("Disable this to remove the time limit for the first star.")]
    public bool hasTimeLimitForStar1 = true;
    [Min(0f)]
    public float star1TimeLimitSeconds = 60f;
    [Tooltip("Number of pickups required, including bears.")]
    [Min(0)]
    public int star2TrashRequired = 1;
    [Min(0)]
    [FormerlySerializedAs("moveLimit")]
    public int star3DirectionLimit = 10;

    private int totalTrash;
    private int collectedTrash = 0;
    private int totalBears;
    private int collectedBears;
    private int movesTaken;
    private bool gameEnded;
    private float levelStartTime;
    private bool timerStarted;
    private int lastDisplayedTime = -1;
    private Text electricStatusText;
    private int lastElectricTime = -1;
    private FigmaGameUI figmaGameUI;
    private readonly List<PickupBobState> bobbingPickups = new List<PickupBobState>();

    public int StarsAwarded { get; private set; }
    public bool IsGameEnded => gameEnded;
    public int CollectedItemCount => collectedTrash + collectedBears;
    public int TotalItemCount => totalTrash + totalBears;
    public int MovesTaken => movesTaken;
    public int DirectionLimit => star3DirectionLimit;
    public bool HasTimeLimit => hasTimeLimitForStar1;
    public float TimeStarLimitSeconds => star1TimeLimitSeconds;
    public int PickupStarRequirement => star2TrashRequired;
    public bool TimeStarEarned { get; private set; }
    public bool PickupStarEarned { get; private set; }
    public bool DirectionStarEarned { get; private set; }
    public int RemainingTimeSeconds => GetRemainingTimeSeconds();

    void Start()
    {
        AudioManager.EnsureInstance();
        UiAudioFeedback.AttachToScene();
        Canvas gameplayCanvas = ResolveGameplayCanvas();
        figmaGameUI = FigmaGameUI.Attach(gameplayCanvas, this);
        if (figmaGameUI == null)
            CreateElectricStatusText();

        if (timerText != null)
            timerText.gameObject.SetActive(figmaGameUI == null && hasTimeLimitForStar1);

        RoombaHazard.ConfigureSceneObjects();
        GameObject[] trashItems = GameObject.FindGameObjectsWithTag("Trash");
        for (int i = 0; i < trashItems.Length; i++)
        {
            bool isBear = RoombaHazard.IsBearObject(trashItems[i].transform);
            if (isBear)
                totalBears++;
            else
                totalTrash++;

            bobbingPickups.Add(new PickupBobState
            {
                target = trashItems[i].transform,
                restingPosition = trashItems[i].transform.position,
                phase = Mathf.Repeat(i * 2.39996323f, Mathf.PI * 2f),
                amplitude = isBear ? PickupBobAmplitude / 8f : PickupBobAmplitude
            });
        }

        winPanel.SetActive(false);
        if (losePanel != null)
            losePanel.SetActive(false);
        ConfigureNextLevelButton();
        FigmaUITheme.StyleResultPanels(winPanel, losePanel);
        UpdateUI();
        UpdateTimerUI();
        if (figmaGameUI != null)
            figmaGameUI.ShowFirstAppearanceTutorials();
    }

    void Update()
    {
        if (!gameEnded && hasTimeLimitForStar1)
            UpdateTimerUI();

    }

    private void LateUpdate()
    {
        float animationTime = Time.unscaledTime;
        for (int i = 0; i < bobbingPickups.Count; i++)
        {
            PickupBobState item = bobbingPickups[i];
            if (item.target == null)
                continue;

            float bob = Mathf.Sin(animationTime * PickupBobAngularSpeed + item.phase) * item.amplitude;
            item.target.position = item.restingPosition + Vector3.up * bob;
        }
    }

    public void CollectTrash()
    {
        if (gameEnded)
            return;

        collectedTrash++;
        AudioManager.PlayPickup();
        UpdateUI();
    }

    public void CollectBear()
    {
        if (gameEnded)
            return;

        collectedBears++;
        AudioManager.PlayPickup();
        UpdateUI();
    }

    public bool IsAllTrashCollected()
    {
        return collectedTrash >= totalTrash;
    }

    public void RegisterMove()
    {
        if (gameEnded)
            return;

        if (hasTimeLimitForStar1 && !timerStarted)
        {
            levelStartTime = Time.time;
            timerStarted = true;
        }

        movesTaken++;
        UpdateUI();
        UpdateTimerUI();
    }

    public void WinGame()
    {
        if (gameEnded)
            return;

        UpdateTimerUI();
        gameEnded = true;
        TimeStarEarned = !hasTimeLimitForStar1 || !timerStarted ||
            Time.time - levelStartTime <= star1TimeLimitSeconds;
        PickupStarEarned = collectedTrash + collectedBears >= star2TrashRequired;
        DirectionStarEarned = movesTaken <= star3DirectionLimit;
        StarsAwarded =
            (TimeStarEarned ? 1 : 0) +
            (PickupStarEarned ? 1 : 0) +
            (DirectionStarEarned ? 1 : 0);

        SaveProgress();
        UpdateUI();
        AudioManager.PlayWin();
        FigmaUITheme.UpdateResultContent(winPanel, true, GetCurrentLevelNumber(), this);
        winPanel.SetActive(true);
    }

    public void LoseGame()
    {
        if (gameEnded)
            return;

        UpdateTimerUI();
        gameEnded = true;
        AudioManager.PlayLose();
        FigmaUITheme.UpdateResultContent(losePanel, false, GetCurrentLevelNumber(), this);
        if (losePanel != null)
            losePanel.SetActive(true);
        else
            Debug.LogWarning("GameManager: Assign a lose panel to show the game-over screen.", this);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadNextLevel()
    {
        int nextLevel = GetCurrentLevelNumber() + 1;
        string nextSceneName = LevelSceneUtility.ResolveLevelSceneName(nextLevel);
        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning("GameManager: next level scene '" + nextSceneName +
                "' is not included in Build Profiles.", this);
            return;
        }

        PlayerPrefs.SetInt("CurrentLevel", nextLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene(nextSceneName);
    }

    private void ConfigureNextLevelButton()
    {
        Button[] buttons = winPanel.GetComponentsInChildren<Button>(true);
        Button menuButton = null;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].gameObject.name == "MenuButton")
            {
                menuButton = buttons[i];
                break;
            }
        }

        if (menuButton == null)
        {
            Debug.LogWarning("GameManager: WinPanel needs a MenuButton to create the Next Level button.", winPanel);
            return;
        }

        string nextSceneName = LevelSceneUtility.ResolveLevelSceneName(GetCurrentLevelNumber() + 1);
        bool hasNextLevel = !string.IsNullOrWhiteSpace(nextSceneName);
        Button nextLevelButton = Instantiate(menuButton, menuButton.transform.parent, false);
        nextLevelButton.gameObject.name = "NextLevelButton";
        UiAudioFeedback.Attach(nextLevelButton.gameObject);
        for (int i = 0; i < nextLevelButton.onClick.GetPersistentEventCount(); i++)
        {
            nextLevelButton.onClick.SetPersistentListenerState(
                i,
                UnityEngine.Events.UnityEventCallState.Off);
        }
        nextLevelButton.onClick.RemoveAllListeners();
        nextLevelButton.onClick.AddListener(LoadNextLevel);

        Text label = nextLevelButton.GetComponentInChildren<Text>(true);
        if (label != null)
            label.text = "Next Level  >";
        else
            Debug.LogWarning("GameManager: The cloned Next Level button has no Text label.", nextLevelButton);

        FigmaUITheme.StyleButton(nextLevelButton, FigmaUITheme.Green, Color.white);
        RectTransform menuRect = menuButton.GetComponent<RectTransform>();
        RectTransform nextLevelRect = nextLevelButton.GetComponent<RectTransform>();
        menuRect.sizeDelta = new Vector2(728f, 78f);
        menuRect.anchoredPosition = new Vector2(0f, hasNextLevel ? -260f : -168f);
        nextLevelRect.sizeDelta = new Vector2(728f, 78f);
        nextLevelRect.anchoredPosition = new Vector2(0f, -168f);
        Text menuLabel = menuButton.GetComponentInChildren<Text>(true);
        if (menuLabel != null)
        {
            menuLabel.text = "Main Menu";
            FigmaUITheme.ApplyTextFit(menuLabel);
        }
        if (label != null)
            FigmaUITheme.ApplyTextFit(label);

        nextLevelButton.gameObject.SetActive(hasNextLevel);
    }

    private int GetCurrentLevelNumber()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        const string levelPrefix = "Level ";
        if (sceneName.StartsWith(levelPrefix, System.StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(sceneName.Substring(levelPrefix.Length), out int sceneLevel) &&
            sceneLevel > 0)
            return sceneLevel;

        int savedLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
        return savedLevel > 0 ? savedLevel : Mathf.Max(1, SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateUI()
    {
        if (trashText != null)
        {
            trashText.text = "Trash: " + CollectedItemCount + " / " + TotalItemCount +
                " | Directions: " + movesTaken + " / " + star3DirectionLimit;

            if (hasTimeLimitForStar1 && timerText == null)
                trashText.text += " | Time: " + FormatTime(GetRemainingTimeSeconds());

            if (gameEnded)
                trashText.text += " | Stars: " + StarsAwarded + " / 3";
        }

        if (figmaGameUI != null)
            figmaGameUI.RefreshHud();
    }

    private void UpdateTimerUI()
    {
        if (!hasTimeLimitForStar1)
            return;

        int remainingSeconds = GetRemainingTimeSeconds();
        if (remainingSeconds == lastDisplayedTime)
            return;

        lastDisplayedTime = remainingSeconds;
        if (timerText != null)
            timerText.text = "Time: " + FormatTime(remainingSeconds);
        else
        {
            UpdateUI();
            return;
        }

        if (figmaGameUI != null)
            figmaGameUI.RefreshHud();
    }

    private int GetRemainingTimeSeconds()
    {
        if (!timerStarted)
            return Mathf.Max(0, Mathf.CeilToInt(star1TimeLimitSeconds));

        return Mathf.Max(
            0,
            Mathf.CeilToInt(star1TimeLimitSeconds - (Time.time - levelStartTime)));
    }

    private static string FormatTime(int totalSeconds)
    {
        return (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
    }

    private void SaveProgress()
    {
        string starsKey = "LevelStars_" + SceneManager.GetActiveScene().name;
        int bestStars = PlayerPrefs.GetInt(starsKey, 0);
        if (StarsAwarded > bestStars)
            PlayerPrefs.SetInt(starsKey, StarsAwarded);

        int currentLevel = PlayerPrefs.GetInt(
            "CurrentLevel",
            SceneManager.GetActiveScene().buildIndex);
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (currentLevel > 0 && currentLevel + 1 > unlockedLevel)
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);

        PlayerPrefs.Save();
    }

    public void SetElectricStatus(float secondsRemaining, float totalDuration)
    {
        if (figmaGameUI != null)
            figmaGameUI.SetElectricStatus(secondsRemaining, totalDuration);

        if (electricStatusText == null)
            return;

        int remaining = Mathf.Max(0, Mathf.CeilToInt(secondsRemaining));
        bool isActive = remaining > 0;
        if (electricStatusText.gameObject.activeSelf != isActive)
            electricStatusText.gameObject.SetActive(isActive);
        if (!isActive || remaining == lastElectricTime)
            return;

        lastElectricTime = remaining;
        electricStatusText.text = "ELECTRIFIED: " + FormatTime(remaining);
    }

    private void CreateElectricStatusText()
    {
        Canvas canvas = ResolveGameplayCanvas();
        if (canvas == null)
        {
            Debug.LogWarning("GameManager: No Canvas was found for the electric-status countdown.", this);
            return;
        }

        GameObject statusObject = new GameObject(
            "ElectricStatusText",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        statusObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = statusObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(36f * 1.2f, -140f * 1.2f);
        rect.sizeDelta = new Vector2(220f * 1.2f, 40f * 1.2f);
        Image statusBackground = statusObject.GetComponent<Image>();
        FigmaUITheme.StyleCard(statusBackground);
        statusBackground.color = new Color(0.98f, 0.88f, 0.59f, 1f);
        statusBackground.raycastTarget = false;

        GameObject statusLabel = new GameObject(
            "ElectricStatusLabel",
            typeof(RectTransform),
            typeof(Text));
        statusLabel.transform.SetParent(statusObject.transform, false);
        RectTransform labelRect = statusLabel.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        electricStatusText = statusLabel.GetComponent<Text>();
        FigmaUITheme.ApplyFont(electricStatusText);
        if (electricStatusText.font == null)
        {
            Debug.LogError("GameManager: No UI font could be loaded for the electric countdown.", this);
            Destroy(statusObject);
            electricStatusText = null;
            return;
        }

        electricStatusText.fontSize = 20;
        electricStatusText.fontStyle = FontStyle.Bold;
        electricStatusText.alignment = TextAnchor.MiddleCenter;
        electricStatusText.color = FigmaUITheme.Ink;
        electricStatusText.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(electricStatusText);
        statusObject.SetActive(false);
    }

    private Canvas ResolveGameplayCanvas()
    {
        Canvas canvas = trashText != null ? trashText.GetComponentInParent<Canvas>() : null;
        if (canvas == null && timerText != null)
            canvas = timerText.GetComponentInParent<Canvas>();
        if (canvas == null && winPanel != null)
            canvas = winPanel.GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindAnyObjectByType<Canvas>();
        return canvas;
    }
}