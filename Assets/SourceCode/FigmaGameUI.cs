using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FigmaGameUI : MonoBehaviour
{
    private const float FigmaCanvasScale = 1.2f;

    private GameManager gameManager;
    private AudioSettingsUI audioSettings;
    private GameObject pauseOverlay;
    private GameObject tutorialOverlay;
    private GameObject timeBadge;
    private GameObject keyboardControlsIllustration;
    private GameObject trashIllustration;
    private GameObject trashCounterIllustration;
    private Text trashValueText;
    private Text movesValueText;
    private Text timeValueText;
    private GameObject electricStatusBadge;
    private Text electricStatusTitleText;
    private Text electricStatusValueText;
    private Image electricStatusProgressFill;
    private Image mechanicIllustrationImage;
    private Text mechanicIllustrationText;
    private Text mechanicTitleText;
    private Text mechanicDescriptionText;
    private Text mechanicProgressText;
    private Button tutorialBackButton;
    private Button tutorialNextButton;
    private readonly List<FigmaMenuScreens.TutorialPageData> tutorialQueue =
        new List<FigmaMenuScreens.TutorialPageData>();
    private int currentTutorialIndex;
    private float timeScaleBeforeTutorial = 1f;
    private bool isPaused;
    private bool isShowingSettings;
    private bool isShowingTutorial;

    public static FigmaGameUI Attach(Canvas canvas, GameManager manager)
    {
        if (canvas == null || manager == null)
        {
            Debug.LogWarning("FigmaGameUI: A gameplay Canvas and GameManager are required.");
            return null;
        }

        FigmaGameUI gameUI = canvas.GetComponent<FigmaGameUI>();
        if (gameUI == null)
            gameUI = canvas.gameObject.AddComponent<FigmaGameUI>();

        gameUI.gameManager = manager;
        gameUI.BuildUI(canvas);
        return gameUI;
    }

    private void BuildUI(Canvas canvas)
    {
        if (pauseOverlay != null)
            return;

        audioSettings = AudioSettingsUI.AttachTo(canvas, false);
        StyleHud(canvas);
        CreateGameplayControls(canvas.transform);
        CreateElectricStatusBadge(canvas.transform);
        pauseOverlay = CreatePauseOverlay(canvas.transform);
        pauseOverlay.SetActive(false);
        tutorialOverlay = CreateTutorialOverlay(canvas.transform);
        tutorialOverlay.SetActive(false);
        RefreshHud();
    }

    private void Update()
    {
        if (gameManager == null)
            return;

        if (isShowingTutorial)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                AdvanceTutorialPage();
            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape) || gameManager.IsGameEnded)
            return;

        if (isShowingSettings)
            audioSettings.HideSettings();
        else if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void RefreshHud()
    {
        if (gameManager == null)
            return;

        if (trashValueText != null)
            trashValueText.text = gameManager.CollectedItemCount + " / " + gameManager.TotalItemCount;
        if (movesValueText != null)
            movesValueText.text = gameManager.MovesTaken + " / " + gameManager.DirectionLimit;
        if (timeValueText != null)
        {
            int seconds = gameManager.RemainingTimeSeconds;
            timeValueText.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }
        if (timeBadge != null)
            timeBadge.SetActive(gameManager.HasTimeLimit);
    }

    public void SetElectricStatus(float secondsRemaining, float totalDuration)
    {
        if (electricStatusBadge == null ||
            electricStatusTitleText == null ||
            electricStatusValueText == null ||
            electricStatusProgressFill == null)
            return;

        int seconds = Mathf.Max(0, Mathf.CeilToInt(secondsRemaining));
        electricStatusBadge.SetActive(seconds > 0);
        if (seconds <= 0)
            return;

        electricStatusTitleText.text = "ELECTRIFIED";
        electricStatusValueText.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        electricStatusProgressFill.fillAmount = totalDuration <= 0f
            ? 0f
            : Mathf.Clamp01(secondsRemaining / totalDuration);
    }

    private void CreateElectricStatusBadge(Transform parent)
    {
        GameObject badge = new GameObject(
            "ElectricStatusBadge",
            typeof(RectTransform),
            typeof(Image),
            typeof(Outline),
            typeof(Shadow));
        badge.transform.SetParent(parent, false);
        SetTopLeftRect(
            badge.GetComponent<RectTransform>(),
            36f * FigmaCanvasScale,
            -118f * FigmaCanvasScale,
            250f * FigmaCanvasScale,
            54f * FigmaCanvasScale);
        Image badgeImage = badge.GetComponent<Image>();
        badgeImage.sprite = FigmaUITheme.RoundedSprite;
        badgeImage.type = Image.Type.Sliced;
        badgeImage.color = FigmaUITheme.FigmaCream;
        badgeImage.raycastTarget = false;
        Outline outline = badge.GetComponent<Outline>();
        outline.effectColor = FigmaUITheme.FigmaInk;
        outline.effectDistance = new Vector2(2f, -2f);
        Shadow shadow = badge.GetComponent<Shadow>();
        shadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        shadow.effectDistance = new Vector2(0f, -5f);
        electricStatusBadge = badge;

        GameObject iconObject = new GameObject(
            "ElectricStatusIcon",
            typeof(RectTransform),
            typeof(Image));
        iconObject.transform.SetParent(badge.transform, false);
        SetTopLeftRect(
            iconObject.GetComponent<RectTransform>(),
            10f * FigmaCanvasScale,
            -10f * FigmaCanvasScale,
            24f * FigmaCanvasScale,
            24f * FigmaCanvasScale);
        Image icon = iconObject.GetComponent<Image>();
        FigmaUITheme.SetResourceSprite(icon, "UI/FigmaOverlays/ShopBoltIcon");
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        electricStatusTitleText = CreateElectricStatusText(
            badge.transform,
            "ELECTRIFIED",
            15,
            FigmaUITheme.FigmaInk,
            new Rect(42f, 4f, 130f, 22f),
            TextAnchor.MiddleLeft);
        electricStatusValueText = CreateElectricStatusText(
            badge.transform,
            "00:20",
            16,
            FigmaUITheme.FigmaInk,
            new Rect(169f, 4f, 69f, 22f),
            TextAnchor.MiddleRight);
        CreateElectricStatusBar(
            badge.transform,
            "ElectricStatusProgressBackground",
            new Rect(42f, 32f, 196f, 9f),
            FigmaUITheme.Line);
        GameObject progressObject = new GameObject(
            "ElectricStatusProgressFill",
            typeof(RectTransform),
            typeof(Image));
        progressObject.transform.SetParent(badge.transform, false);
        SetTopLeftRect(progressObject.GetComponent<RectTransform>(),
            42f * FigmaCanvasScale,
            -32f * FigmaCanvasScale,
            196f * FigmaCanvasScale,
            9f * FigmaCanvasScale);
        electricStatusProgressFill = progressObject.GetComponent<Image>();
        electricStatusProgressFill.sprite = FigmaUITheme.RoundedSprite;
        electricStatusProgressFill.type = Image.Type.Filled;
        electricStatusProgressFill.fillMethod = Image.FillMethod.Horizontal;
        electricStatusProgressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        electricStatusProgressFill.fillAmount = 1f;
        electricStatusProgressFill.color = FigmaUITheme.FigmaGold;
        electricStatusProgressFill.raycastTarget = false;
        electricStatusBadge.SetActive(false);
    }

    private static Text CreateElectricStatusText(
        Transform parent,
        string value,
        int fontSize,
        Color color,
        Rect bounds,
        TextAnchor alignment)
    {
        GameObject textObject = new GameObject(
            value,
            typeof(RectTransform),
            typeof(Text));
        textObject.transform.SetParent(parent, false);
        SetTopLeftRect(
            textObject.GetComponent<RectTransform>(),
            bounds.x * FigmaCanvasScale,
            -bounds.y * FigmaCanvasScale,
            bounds.width * FigmaCanvasScale,
            bounds.height * FigmaCanvasScale);
        Text text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = FigmaUITheme.RuntimeFont;
        text.fontSize = Mathf.RoundToInt(fontSize * FigmaCanvasScale);
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }

    private static Image CreateElectricStatusBar(
        Transform parent,
        string objectName,
        Rect bounds,
        Color color)
    {
        GameObject barObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image));
        barObject.transform.SetParent(parent, false);
        SetTopLeftRect(
            barObject.GetComponent<RectTransform>(),
            bounds.x * FigmaCanvasScale,
            -bounds.y * FigmaCanvasScale,
            bounds.width * FigmaCanvasScale,
            bounds.height * FigmaCanvasScale);
        Image bar = barObject.GetComponent<Image>();
        bar.sprite = FigmaUITheme.RoundedSprite;
        bar.type = Image.Type.Sliced;
        bar.color = color;
        bar.raycastTarget = false;
        return bar;
    }

    public void ShowFirstAppearanceTutorials()
    {
        StartCoroutine(QueueFirstAppearanceTutorials());
    }

    private void OnDestroy()
    {
        if (isShowingTutorial)
            Time.timeScale = timeScaleBeforeTutorial;
        else if (isPaused)
            Time.timeScale = 1f;
    }

    private IEnumerator QueueFirstAppearanceTutorials()
    {
        yield return null;
        if (gameManager == null || gameManager.IsGameEnded)
            yield break;

        HashSet<RoombaHazard.HazardType> presentMechanics =
            new HashSet<RoombaHazard.HazardType>();
        RoombaHazard[] hazards = FindObjectsByType<RoombaHazard>();
        for (int i = 0; i < hazards.Length; i++)
        {
            if (hazards[i] != null)
                presentMechanics.Add(hazards[i].Type);
        }

        int currentLevel = GetCurrentLevelNumber();
        bool recordedFirstSeenLevel = false;
        foreach (RoombaHazard.HazardType mechanicType in presentMechanics)
        {
            if (!FigmaMenuScreens.TryGetMechanicPage(mechanicType, out FigmaMenuScreens.TutorialPageData page) ||
                page.FirstLevel > 0)
                continue;

            string firstSeenLevelKey = FigmaMenuScreens.GetMechanicFirstSeenLevelKey(mechanicType);
            if (PlayerPrefs.GetInt(firstSeenLevelKey, 0) > 0)
                continue;

            PlayerPrefs.SetInt(firstSeenLevelKey, currentLevel);
            recordedFirstSeenLevel = true;
        }
        if (recordedFirstSeenLevel)
            PlayerPrefs.Save();

        int tutorialProgress = Mathf.Max(
            currentLevel,
            PlayerPrefs.GetInt("UnlockedLevel", 1));
        List<FigmaMenuScreens.TutorialPageData> unlockedPages =
            FigmaMenuScreens.GetTutorialPages(tutorialProgress);
        for (int i = 0; i < unlockedPages.Count; i++)
        {
            FigmaMenuScreens.TutorialPageData page = unlockedPages[i];
            if (PlayerPrefs.GetInt(FigmaMenuScreens.GetTutorialIntroSeenKey(page), 0) != 0)
                continue;

            if (page.IsMechanic)
            {
                if (page.FirstLevel > currentLevel || !presentMechanics.Contains(page.MechanicType))
                    continue;
            }
            else if (currentLevel != 1 ||
                (page.Id != "controls" && page.Id != "movement" && page.Id != "camera"))
            {
                continue;
            }

            tutorialQueue.Add(page);
        }

        if (tutorialQueue.Count == 0)
            yield break;

        timeScaleBeforeTutorial = Time.timeScale;
        Time.timeScale = 0f;
        isShowingTutorial = true;
        currentTutorialIndex = 0;
        ShowTutorialPage();
    }

    private int GetCurrentLevelNumber()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (LevelSceneUtility.TryGetLevelNumber(sceneName, out int sceneLevel))
            return sceneLevel;

        return PlayerPrefs.GetInt("CurrentLevel", 1);
    }

    private void ShowTutorialPage()
    {
        FigmaMenuScreens.TutorialPageData page =
            tutorialQueue[currentTutorialIndex];
        mechanicTitleText.text = page.Title;
        mechanicDescriptionText.text = page.Description;
        mechanicIllustrationText.text = page.Illustration;
        mechanicIllustrationImage.color = FigmaMenuScreens.GetIllustrationColor(page);
        mechanicProgressText.text =
            "STEP " + (currentTutorialIndex + 1) + " / " + tutorialQueue.Count;
        bool showControlsIllustration = page.Id == "controls";
        bool showTrashIllustration = page.Id == "goal";
        keyboardControlsIllustration.SetActive(showControlsIllustration);
        trashIllustration.SetActive(showTrashIllustration);
        trashCounterIllustration.SetActive(showTrashIllustration);
        mechanicIllustrationText.color = showTrashIllustration
            ? Color.white
            : FigmaUITheme.FigmaMuted;
        mechanicIllustrationText.fontSize = Mathf.RoundToInt(
            (showTrashIllustration ? 26f : 21f) * FigmaCanvasScale);
        RectTransform illustrationTextRect = mechanicIllustrationText.GetComponent<RectTransform>();
        illustrationTextRect.anchoredPosition = showTrashIllustration
            ? new Vector2(205f * FigmaCanvasScale, 0f)
            : new Vector2(
                0f,
                (showControlsIllustration ? -80f : -28.5f) * FigmaCanvasScale);
        illustrationTextRect.sizeDelta = showTrashIllustration
            ? new Vector2(330f * FigmaCanvasScale, 54f * FigmaCanvasScale)
            : new Vector2(724f * FigmaCanvasScale, 30f * FigmaCanvasScale);
        tutorialBackButton.GetComponentInChildren<Text>(true).text = "Back";
        tutorialNextButton.GetComponentInChildren<Text>(true).text =
            currentTutorialIndex == tutorialQueue.Count - 1 ? "Done" : "Next";

        FigmaUITheme.ApplyTextFit(mechanicTitleText);
        FigmaUITheme.ApplyTextFit(mechanicDescriptionText);
        FigmaUITheme.ApplyTextFit(mechanicIllustrationText);
        FigmaUITheme.ApplyTextFit(mechanicProgressText);
        FigmaUITheme.ApplyTextFit(tutorialBackButton.GetComponentInChildren<Text>(true));
        FigmaUITheme.ApplyTextFit(tutorialNextButton.GetComponentInChildren<Text>(true));
        tutorialOverlay.SetActive(true);
        tutorialOverlay.transform.SetAsLastSibling();
    }

    private void AdvanceTutorialPage()
    {
        if (!isShowingTutorial)
            return;

        FigmaMenuScreens.TutorialPageData page =
            tutorialQueue[currentTutorialIndex];
        PlayerPrefs.SetInt(FigmaMenuScreens.GetTutorialIntroSeenKey(page), 1);
        PlayerPrefs.Save();

        if (currentTutorialIndex < tutorialQueue.Count - 1)
        {
            currentTutorialIndex++;
            ShowTutorialPage();
            return;
        }

        FinishTutorial();
    }

    private void PreviousTutorialPage()
    {
        if (!isShowingTutorial)
            return;

        if (currentTutorialIndex == 0)
        {
            FinishTutorial();
            return;
        }

        currentTutorialIndex--;
        ShowTutorialPage();
    }

    private void FinishTutorial()
    {
        tutorialOverlay.SetActive(false);
        isShowingTutorial = false;
        Time.timeScale = timeScaleBeforeTutorial;
        if (isPaused && !gameManager.IsGameEnded)
            pauseOverlay.SetActive(true);
    }

    private void DismissTutorial()
    {
        if (isShowingTutorial && currentTutorialIndex < tutorialQueue.Count)
        {
            FigmaMenuScreens.TutorialPageData page =
                tutorialQueue[currentTutorialIndex];
            PlayerPrefs.SetInt(FigmaMenuScreens.GetTutorialIntroSeenKey(page), 1);
            PlayerPrefs.Save();
        }

        FinishTutorial();
    }

    private GameObject CreateTutorialOverlay(Transform parent)
    {
        GameObject overlay = new GameObject("MechanicTutorialOverlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(parent, false);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        Image overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = new Color(FigmaUITheme.Ink.r, FigmaUITheme.Ink.g, FigmaUITheme.Ink.b, 0.66f);
        overlayImage.raycastTarget = true;

        GameObject card = new GameObject("MechanicTutorialCard", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(overlay.transform, false);
        SetCenteredRect(
            card.GetComponent<RectTransform>(),
            Vector2.zero,
            new Vector2(840f * FigmaCanvasScale, 638f * FigmaCanvasScale));
        FigmaUITheme.StyleVisibleModalPanel(card.GetComponent<Image>());

        CreateText(
            card.transform,
            "TUTORIAL",
            17,
            FigmaUITheme.FigmaMuted,
            new Vector2(0f, 271f * FigmaCanvasScale),
            new Vector2(764f * FigmaCanvasScale, 20f * FigmaCanvasScale));
        Text heading = CreateText(
            card.transform,
            "How to play",
            56,
            new Color(1f, 0.875f, 0.533f, 1f),
            new Vector2(0f, 222.5f * FigmaCanvasScale),
            new Vector2(640f * FigmaCanvasScale, 63f * FigmaCanvasScale));
        FigmaUITheme.ApplyFont(heading, FigmaUITheme.LilitaOneFont);
        heading.fontSize = Mathf.RoundToInt(56f * FigmaCanvasScale);
        heading.fontStyle = FontStyle.Normal;
        AddTextOutline(heading);

        Button closeButton = CreateButton(
            card.transform,
            "TutorialCloseButton",
            string.Empty,
            new Vector2(1f, 1f),
            new Vector2(-26f * FigmaCanvasScale, -26f * FigmaCanvasScale),
            new Vector2(48f * FigmaCanvasScale, 48f * FigmaCanvasScale),
            FigmaUITheme.FigmaCoral,
            FigmaUITheme.FigmaInk,
            DismissTutorial);
        AddButtonIcon(closeButton, "UI/FigmaOverlays/CloseIcon", 32f, 0f);

        GameObject illustration = new GameObject(
            "MechanicIllustration",
            typeof(RectTransform),
            typeof(Image));
        illustration.transform.SetParent(card.transform, false);
        SetCenteredRect(
            illustration.GetComponent<RectTransform>(),
            new Vector2(0f, 47f * FigmaCanvasScale),
            new Vector2(764f * FigmaCanvasScale, 244f * FigmaCanvasScale));
        mechanicIllustrationImage = illustration.GetComponent<Image>();
        mechanicIllustrationImage.sprite = FigmaUITheme.RoundedSprite;
        mechanicIllustrationImage.type = Image.Type.Sliced;
        mechanicIllustrationImage.color = FigmaUITheme.FigmaTurquoise;
        mechanicIllustrationImage.raycastTarget = false;
        Outline illustrationOutline = illustration.AddComponent<Outline>();
        illustrationOutline.effectColor = FigmaUITheme.FigmaInk;
        illustrationOutline.effectDistance = new Vector2(2.5f, -2.5f);
        Shadow illustrationShadow = illustration.AddComponent<Shadow>();
        illustrationShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        illustrationShadow.effectDistance = new Vector2(0f, -5f);

        keyboardControlsIllustration =
            FigmaUITheme.CreateTutorialControlsIllustration(illustration.transform, FigmaCanvasScale);
        trashIllustration = FigmaUITheme.CreateRoundedImageMask(
            illustration.transform,
            "TrashIllustration",
            "UI/TutorialTrash",
            new Vector2(-285f * FigmaCanvasScale, 0f),
            new Vector2(154f * FigmaCanvasScale, 154f * FigmaCanvasScale));
        trashIllustration.SetActive(false);
        trashCounterIllustration = FigmaUITheme.CreateRoundedImageMask(
            illustration.transform,
            "TrashCounterIllustration",
            "UI/TutorialTrashCounter",
            new Vector2(-83f * FigmaCanvasScale, 0f),
            new Vector2(174f * FigmaCanvasScale, 96f * FigmaCanvasScale));
        trashCounterIllustration.SetActive(false);
        mechanicIllustrationText = CreateText(
            illustration.transform,
            "Choose a direction",
            21,
            FigmaUITheme.FigmaMuted,
            new Vector2(0f, -80f * FigmaCanvasScale),
            new Vector2(724f * FigmaCanvasScale, 30f * FigmaCanvasScale));
        FigmaUITheme.ApplyFont(mechanicIllustrationText, FigmaUITheme.RuntimeFont);

        GameObject stepCard = new GameObject("TutorialStepCard", typeof(RectTransform), typeof(Image));
        stepCard.transform.SetParent(card.transform, false);
        SetCenteredRect(
            stepCard.GetComponent<RectTransform>(),
            new Vector2(0f, -149.5f * FigmaCanvasScale),
            new Vector2(764f * FigmaCanvasScale, 105f * FigmaCanvasScale));
        Image stepImage = stepCard.GetComponent<Image>();
        stepImage.sprite = FigmaUITheme.RoundedSprite;
        stepImage.type = Image.Type.Sliced;
        stepImage.color = FigmaUITheme.FigmaCream;
        stepImage.raycastTarget = false;
        Outline stepOutline = stepCard.AddComponent<Outline>();
        stepOutline.effectColor = FigmaUITheme.FigmaInk;
        stepOutline.effectDistance = new Vector2(2.5f, -2.5f);
        Shadow stepShadow = stepCard.AddComponent<Shadow>();
        stepShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        stepShadow.effectDistance = new Vector2(0f, -5f);

        mechanicTitleText = CreateText(
            stepCard.transform,
            "New mechanic",
            31,
            FigmaUITheme.FigmaInk,
            new Vector2(0f, 18f * FigmaCanvasScale),
            new Vector2(724f * FigmaCanvasScale, 34f * FigmaCanvasScale));
        mechanicTitleText.fontSize = Mathf.RoundToInt(31f * FigmaCanvasScale);

        mechanicDescriptionText = CreateText(
            stepCard.transform,
            string.Empty,
            20,
            FigmaUITheme.FigmaMuted,
            new Vector2(0f, -17f * FigmaCanvasScale),
            new Vector2(724f * FigmaCanvasScale, 48f * FigmaCanvasScale));
        mechanicDescriptionText.fontSize = Mathf.RoundToInt(20f * FigmaCanvasScale);

        mechanicProgressText = CreateText(
            card.transform,
            string.Empty,
            19,
            FigmaUITheme.FigmaMuted,
            new Vector2(0f, -252.5f * FigmaCanvasScale),
            new Vector2(200f * FigmaCanvasScale, 24f * FigmaCanvasScale));
        mechanicProgressText.fontSize = Mathf.RoundToInt(19f * FigmaCanvasScale);

        tutorialBackButton = CreateButton(
            card.transform,
            "TutorialBackButton",
            "Back",
            new Vector2(0.5f, 0.5f),
            new Vector2(-312f * FigmaCanvasScale, -252.5f * FigmaCanvasScale),
            new Vector2(140f * FigmaCanvasScale, 57f * FigmaCanvasScale),
            FigmaUITheme.FigmaCream,
            FigmaUITheme.FigmaInk,
            PreviousTutorialPage);
        AddButtonIcon(tutorialBackButton, "UI/FigmaOverlays/TutorialBackIcon", 32f, -25.5f);

        tutorialNextButton = CreateButton(
            card.transform,
            "TutorialNextButton",
            "Next",
            new Vector2(0.5f, 0.5f),
            new Vector2(312f * FigmaCanvasScale, -252.5f * FigmaCanvasScale),
            new Vector2(140f * FigmaCanvasScale, 57f * FigmaCanvasScale),
            FigmaUITheme.FigmaGreen,
            Color.white,
            AdvanceTutorialPage);
        AddButtonIcon(tutorialNextButton, "UI/FigmaOverlays/TutorialNextIcon", 32f, -25f);
        AddButtonTrim(tutorialNextButton, "UI/FigmaOverlays/TutorialNextTrim");
        return overlay;
    }

    private void StyleHud(Canvas canvas)
    {
        Transform hud = FindChildByName(canvas.transform, "HUD");
        if (hud != null)
        {
            Image image = hud.GetComponent<Image>();
            if (image != null)
            {
                image.enabled = false;
                image.raycastTarget = false;
            }
        }

        if (gameManager.trashText != null)
            gameManager.trashText.gameObject.SetActive(false);
        if (gameManager.timerText != null)
            gameManager.timerText.gameObject.SetActive(false);

        float left = 36f * FigmaCanvasScale;
        float top = -30f * FigmaCanvasScale;
        float gap = 10f * FigmaCanvasScale;
        float trashWidth = 150f * FigmaCanvasScale;
        float movesWidth = 184f * FigmaCanvasScale;
        float timeWidth = 160f * FigmaCanvasScale;

        CreateHudBadge(
            canvas.transform,
            "TrashBadge",
            "Trash",
            "UI/FigmaOverlays/HudTrashIcon",
            FigmaUITheme.FigmaGreen,
            left,
            top,
            trashWidth,
            out trashValueText);
        CreateHudBadge(
            canvas.transform,
            "DirectionsBadge",
            "Moves",
            "UI/FigmaOverlays/HudRouteIcon",
            FigmaUITheme.FigmaTurquoise,
            left + trashWidth + gap,
            top,
            movesWidth,
            out movesValueText);
        timeBadge = CreateHudBadge(
            canvas.transform,
            "TimeBadge",
            "Time",
            "UI/FigmaOverlays/HudClockIcon",
            FigmaUITheme.FigmaGold,
            left + trashWidth + gap + movesWidth + gap,
            top,
            timeWidth,
            out timeValueText);
    }

    private GameObject CreateHudBadge(
        Transform parent,
        string objectName,
        string title,
        string iconResource,
        Color iconFill,
        float left,
        float top,
        float width,
        out Text valueText)
    {
        const float height = 76f * FigmaCanvasScale;
        GameObject badge = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        badge.transform.SetParent(parent, false);
        SetTopLeftRect(badge.GetComponent<RectTransform>(), left, top, width, height);

        Image border = badge.GetComponent<Image>();
        border.sprite = FigmaUITheme.RoundedSprite;
        border.type = Image.Type.Sliced;
        border.color = FigmaUITheme.Line;
        border.raycastTarget = false;
        Shadow badgeShadow = badge.AddComponent<Shadow>();
        badgeShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        badgeShadow.effectDistance = new Vector2(0f, -6f * FigmaCanvasScale);

        GameObject fillObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(badge.transform, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);
        Image fill = fillObject.GetComponent<Image>();
        fill.sprite = FigmaUITheme.RoundedSprite;
        fill.type = Image.Type.Sliced;
        fill.color = FigmaUITheme.FigmaCream;
        fill.raycastTarget = false;

        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(badge.transform, false);
        SetTopLeftRect(
            iconObject.GetComponent<RectTransform>(),
            15f * FigmaCanvasScale,
            -16f * FigmaCanvasScale,
            40f * FigmaCanvasScale,
            40f * FigmaCanvasScale);
        Image iconBackground = iconObject.GetComponent<Image>();
        iconBackground.sprite = FigmaUITheme.RoundedSprite;
        iconBackground.type = Image.Type.Sliced;
        iconBackground.color = iconFill;
        iconBackground.raycastTarget = false;
        Outline iconOutline = iconObject.AddComponent<Outline>();
        iconOutline.effectColor = FigmaUITheme.FigmaInk;
        iconOutline.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject glyphObject = new GameObject("Glyph", typeof(RectTransform), typeof(Image));
        glyphObject.transform.SetParent(iconObject.transform, false);
        SetCenteredRect(
            glyphObject.GetComponent<RectTransform>(),
            Vector2.zero,
            new Vector2(34f * FigmaCanvasScale, 34f * FigmaCanvasScale));
        Image iconImage = glyphObject.GetComponent<Image>();
        bool hasIcon = FigmaUITheme.SetResourceSprite(iconImage, iconResource);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;
        if (!hasIcon)
        {
            FigmaUITheme.CreateIconFallback(
                glyphObject.transform,
                "FallbackGlyph",
                iconResource,
                Vector2.zero,
                new Vector2(34f, 34f) * FigmaCanvasScale,
                Mathf.RoundToInt(30f * FigmaCanvasScale));
        }

        CreateHudText(
            badge.transform,
            title,
            17,
            FigmaUITheme.FigmaInk,
            new Vector2(69f * FigmaCanvasScale, -12f * FigmaCanvasScale),
            new Vector2((width / FigmaCanvasScale - 78f) * FigmaCanvasScale, 22f * FigmaCanvasScale),
            FontStyle.Bold);
        valueText = CreateHudText(
            badge.transform,
            string.Empty,
            29,
            FigmaUITheme.FigmaInk,
            new Vector2(69f * FigmaCanvasScale, -33f * FigmaCanvasScale),
            new Vector2((width / FigmaCanvasScale - 78f) * FigmaCanvasScale, 31f * FigmaCanvasScale),
            FontStyle.Bold);
        return badge;
    }

    private void CreateGameplayControls(Transform parent)
    {
        CreateControlButton(
            parent,
            "PauseButton",
            "Pause",
            "UI/FigmaOverlays/HudPauseIcon",
            FigmaUITheme.FigmaOrange,
            -168f * FigmaCanvasScale,
            142f * FigmaCanvasScale,
            PauseGame);
        CreateControlButton(
            parent,
            "GameplaySettingsButton",
            "Settings",
            "UI/FigmaOverlays/HudSettingsIcon",
            FigmaUITheme.FigmaSettingsButton,
            -36f * FigmaCanvasScale,
            122f * FigmaCanvasScale,
            OpenGameplaySettings);
    }

    private void CreateControlButton(
        Transform parent,
        string objectName,
        string label,
        string iconResource,
        Color fill,
        float rightOffset,
        float width,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        SetTopRightRect(
            buttonObject.GetComponent<RectTransform>(),
            rightOffset,
            -30f * FigmaCanvasScale,
            width,
            56f * FigmaCanvasScale);

        Button button = buttonObject.GetComponent<Button>();
        FigmaUITheme.StyleButton(button, fill, FigmaUITheme.FigmaInk);
        button.onClick.AddListener(onClick);

        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(buttonObject.transform, false);
        float iconX = label == "Pause" ? -49f : -40f;
        float iconSize = 32f;
        SetCenteredRect(
            iconObject.GetComponent<RectTransform>(),
            new Vector2(iconX * FigmaCanvasScale, 0f),
            new Vector2(iconSize * FigmaCanvasScale, iconSize * FigmaCanvasScale));
        Image icon = iconObject.GetComponent<Image>();
        bool hasIcon = FigmaUITheme.SetResourceSprite(icon, iconResource);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        if (!hasIcon)
        {
            FigmaUITheme.CreateIconFallback(
                buttonObject.transform,
                "FallbackIcon",
                iconResource,
                new Vector2(iconX * FigmaCanvasScale, 0f),
                new Vector2(32f, 32f) * FigmaCanvasScale,
                Mathf.RoundToInt(28f * FigmaCanvasScale));
        }

        Text buttonLabel = CreateText(
            buttonObject.transform,
            label,
            15,
            FigmaUITheme.FigmaInk,
            new Vector2(10f * FigmaCanvasScale, 0f),
            new Vector2((width / FigmaCanvasScale - 52f) * FigmaCanvasScale, 44f * FigmaCanvasScale));
        buttonLabel.fontStyle = FontStyle.Bold;
        buttonLabel.fontSize = Mathf.RoundToInt(19f * FigmaCanvasScale);
        FigmaUITheme.ApplyFont(buttonLabel, FigmaUITheme.RuntimeFont);
        UiAudioFeedback.Attach(buttonObject);
    }

    private GameObject CreatePauseOverlay(Transform parent)
    {
        GameObject overlay = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(parent, false);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        Image overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = new Color(FigmaUITheme.Ink.r, FigmaUITheme.Ink.g, FigmaUITheme.Ink.b, 0.42f);
        overlayImage.raycastTarget = true;

        GameObject card = new GameObject("PauseCard", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(overlay.transform, false);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(552f * FigmaCanvasScale, 414f * FigmaCanvasScale);
        FigmaUITheme.StyleVisibleModalPanel(card.GetComponent<Image>());

        CreatePauseIcon(card.transform);
        Text title = CreateText(card.transform, "Pause", 51, FigmaUITheme.FigmaCream,
            new Vector2(0f, 79f * FigmaCanvasScale), new Vector2(460f * FigmaCanvasScale, 57f * FigmaCanvasScale));
        FigmaUITheme.ApplyFont(title, FigmaUITheme.LilitaOneFont);
        title.fontStyle = FontStyle.Normal;
        title.fontSize = Mathf.RoundToInt(51f * FigmaCanvasScale);
        AddTextOutline(title);
        CreateButton(card.transform, "ContinueButton", "Continue",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -5.5f * FigmaCanvasScale), new Vector2(469f * FigmaCanvasScale, 56f * FigmaCanvasScale),
            FigmaUITheme.FigmaGreen, Color.white, ResumeGame);
        AddButtonIcon(
            card.transform.Find("ContinueButton").GetComponent<Button>(),
            "UI/FigmaOverlays/PausePlayIcon",
            40f,
            -45f);
        AddButtonTrim(
            card.transform.Find("ContinueButton").GetComponent<Button>(),
            "UI/FigmaOverlays/PauseButtonTrim");
        CreateButton(card.transform, "PauseSettingsButton", "Settings",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -73.5f * FigmaCanvasScale), new Vector2(469f * FigmaCanvasScale, 56f * FigmaCanvasScale),
            FigmaUITheme.FigmaSettingsButton, FigmaUITheme.FigmaInk, OpenAudioSettings);
        AddButtonIcon(
            card.transform.Find("PauseSettingsButton").GetComponent<Button>(),
            "UI/FigmaOverlays/HudSettingsIcon",
            32f,
            -50f);
        CreateButton(card.transform, "MainMenuButton", "Main Menu",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -141.5f * FigmaCanvasScale), new Vector2(469f * FigmaCanvasScale, 56f * FigmaCanvasScale),
            FigmaUITheme.FigmaCream, FigmaUITheme.FigmaInk, ReturnToMenu);
        AddButtonIcon(
            card.transform.Find("MainMenuButton").GetComponent<Button>(),
            "UI/FigmaOverlays/PauseHomeIcon",
            48f,
            -50f);
        return overlay;
    }

    private static void CreatePauseIcon(Transform parent)
    {
        GameObject icon = new GameObject("PauseIcon", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(parent, false);
        RectTransform iconRect = icon.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = new Vector2(0f, 145.5f * FigmaCanvasScale);
        iconRect.sizeDelta = new Vector2(52f * FigmaCanvasScale, 52f * FigmaCanvasScale);
        Image iconImage = icon.GetComponent<Image>();
        iconImage.sprite = FigmaUITheme.RoundedSprite;
        iconImage.type = Image.Type.Sliced;
        iconImage.color = FigmaUITheme.FigmaOrange;
        iconImage.raycastTarget = false;
        Outline iconOutline = icon.AddComponent<Outline>();
        iconOutline.effectColor = FigmaUITheme.FigmaInk;
        iconOutline.effectDistance = new Vector2(2f, -2f);
        Shadow iconShadow = icon.AddComponent<Shadow>();
        iconShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        iconShadow.effectDistance = new Vector2(0f, -5f);

        for (int i = 0; i < 2; i++)
        {
            GameObject bar = new GameObject("PauseBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(icon.transform, false);
            RectTransform barRect = bar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0.5f, 0.5f);
            barRect.anchorMax = new Vector2(0.5f, 0.5f);
            barRect.pivot = new Vector2(0.5f, 0.5f);
            barRect.anchoredPosition = new Vector2((i == 0 ? -6f : 6f) * FigmaCanvasScale, 0f);
            barRect.sizeDelta = new Vector2(5f * FigmaCanvasScale, 20f * FigmaCanvasScale);
            Image barImage = bar.GetComponent<Image>();
            barImage.sprite = FigmaUITheme.RoundedSprite;
            barImage.type = Image.Type.Sliced;
            barImage.color = FigmaUITheme.FigmaInk;
            barImage.raycastTarget = false;
        }
    }

    private void PauseGame()
    {
        if (gameManager.IsGameEnded || isPaused)
            return;

        isPaused = true;
        Time.timeScale = 0f;
        pauseOverlay.SetActive(true);
    }

    private void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;
        pauseOverlay.SetActive(false);
    }

    private void OpenGameplaySettings()
    {
        if (gameManager.IsGameEnded)
            return;

        if (!isPaused)
            PauseGame();
        OpenAudioSettings();
    }

    private void OpenAudioSettings()
    {
        if (audioSettings == null)
        {
            Debug.LogWarning("FigmaGameUI: Audio settings could not be opened because no settings UI is available.", this);
            return;
        }

        pauseOverlay.SetActive(false);
        isShowingSettings = true;
        audioSettings.ShowSettings(() =>
        {
            isShowingSettings = false;
            if (!gameManager.IsGameEnded)
                pauseOverlay.SetActive(true);
        }, true);
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        gameManager.ReturnToMainMenu();
    }

    private Text CreateHudText(
        Transform parent,
        string content,
        int size,
        Color color,
        Vector2 position,
        Vector2 dimensions,
        FontStyle fontStyle)
    {
        GameObject textObject = new GameObject(content, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        FigmaUITheme.ApplyFont(text, FigmaUITheme.RuntimeFont);
        text.fontSize = Mathf.RoundToInt(size * FigmaCanvasScale);
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAnchor.MiddleLeft;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }

    private static void AddButtonIcon(Button button, string resourcePath, float size, float offsetX)
    {
        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(button.transform, false);
        SetCenteredRect(
            iconObject.GetComponent<RectTransform>(),
            new Vector2(offsetX * FigmaCanvasScale, 0f),
            new Vector2(size * FigmaCanvasScale, size * FigmaCanvasScale));
        Image icon = iconObject.GetComponent<Image>();
        bool hasIcon = FigmaUITheme.SetResourceSprite(icon, resourcePath);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        if (!hasIcon)
        {
            FigmaUITheme.CreateIconFallback(
                button.transform,
                "FallbackIcon",
                resourcePath,
                new Vector2(offsetX * FigmaCanvasScale, 0f),
                new Vector2(size, size) * FigmaCanvasScale,
                Mathf.RoundToInt(size * FigmaCanvasScale));
        }

        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null && !string.IsNullOrEmpty(label.text))
        {
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(16.5f * FigmaCanvasScale, 0f);
        }
    }

    private static void AddButtonTrim(Button button, string resourcePath)
    {
        GameObject trimObject = new GameObject("FigmaButtonTrim", typeof(RectTransform), typeof(Image));
        trimObject.transform.SetParent(button.transform, false);
        RectTransform rect = trimObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(-5f, -5f);
        rect.offsetMax = new Vector2(5f, 5f);
        Image trim = trimObject.GetComponent<Image>();
        FigmaUITheme.SetResourceSprite(trim, resourcePath);
        trim.preserveAspect = false;
        trim.raycastTarget = false;
        trimObject.transform.SetAsFirstSibling();
    }

    private static void AddTextOutline(Text text)
    {
        if (text == null)
            return;

        Outline outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = FigmaUITheme.FigmaInk;
        outline.effectDistance = new Vector2(2.5f, -2.5f);
        Shadow shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        shadow.effectDistance = new Vector2(2f, -4f);
    }

    private static void SetTopLeftRect(RectTransform rect, float left, float top, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(left, top);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void SetTopRightRect(RectTransform rect, float right, float top, float width, float height)
    {
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(right, top);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static Transform FindChildByName(Transform root, string childName)
    {
        Transform[] children = root.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            if (children[i].name == childName)
                return children[i];
        }

        return null;
    }

    private static Button CreateButton(
        Transform parent,
        string objectName,
        string label,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        Color fill,
        Color textColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Button button = buttonObject.GetComponent<Button>();
        FigmaUITheme.StyleButton(button, fill, textColor);
        button.onClick.AddListener(onClick);
        Text buttonLabel = CreateText(
            buttonObject.transform,
            label,
            23,
            textColor,
            Vector2.zero,
            size);
        buttonLabel.fontSize = Mathf.RoundToInt(23f * FigmaCanvasScale);
        FigmaUITheme.ApplyFont(buttonLabel, FigmaUITheme.RuntimeFont);
        UiAudioFeedback.Attach(buttonObject);
        return button;
    }

    private static Text CreateText(
        Transform parent,
        string content,
        int size,
        Color color,
        Vector2 position,
        Vector2 dimensions)
    {
        GameObject textObject = new GameObject(content, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        FigmaUITheme.ApplyFont(text, FigmaUITheme.RuntimeFont);
        text.fontSize = Mathf.RoundToInt(size * FigmaCanvasScale);
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }
}
