using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private const int TotalLevels = 50;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;

    [Header("Level Scenes")]
    public string[] levelSceneNames = new string[TotalLevels];

    [Header("Level Buttons")]
    public Button[] levelButtons;

    [Header("Level Select Pages")]
    public GameObject[] levelPages;
    public Text pageIndicator;

    private int currentPage;
    private FigmaMainMenuUI figmaMainMenu;

    void Start()
    {
        AudioManager.EnsureInstance();
        UiAudioFeedback.AttachToScene();
        Canvas menuCanvas = GetComponent<Canvas>();
        if (menuCanvas == null)
            menuCanvas = GetComponentInParent<Canvas>();
        AudioSettingsUI audioSettings = AudioSettingsUI.AttachTo(menuCanvas, false);

        EnsureLevelSceneNames();
        ConfigureLevelButtons();

        CheckUnlockedLevels();
        SetLevelPage(0);
        FigmaUITheme.StyleMenu(mainMenuPanel, levelSelectPanel, levelButtons, pageIndicator);
        figmaMainMenu = FigmaMainMenuUI.Attach(menuCanvas, this, audioSettings);
        FigmaMenuScreens.Attach(
            menuCanvas,
            this,
            figmaMainMenu != null ? figmaMainMenu.ScreenRoot : mainMenuPanel);
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(false);
        if (figmaMainMenu != null)
            figmaMainMenu.SetVisible(true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ShowLevelSelect()
    {
        if (figmaMainMenu != null)
            figmaMainMenu.SetVisible(false);
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        EnsureLevelSceneNames();
        ConfigureLevelButtons();
        CheckUnlockedLevels();
        SetLevelPage(currentPage);
    }


    public void PlayHighestLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        for (int levelID = unlockedLevel; levelID > 0; levelID--)
        {
            if (IsLevelAvailable(levelID))
            {
                LoadLevel(levelID);
                return;
            }
        }

        Debug.LogWarning("MenuManager: no unlocked level has a scene included in Build Settings.", this);
    }

    public void LoadLevel(int levelID)
    {
        string sceneName = LevelSceneUtility.ResolveLevelSceneName(levelID, levelSceneNames);
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("MenuManager: level " + levelID +
                " has no scene included in Build Settings.", this);
            return;
        }

        PlayerPrefs.SetInt("CurrentLevel", levelID);
        PlayerPrefs.Save();
        SceneManager.LoadScene(sceneName);
    }

    private bool IsLevelAvailable(int levelID)
    {
        return LevelSceneUtility.IsLevelAvailable(levelID, levelSceneNames);
    }

    private void CheckUnlockedLevels()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (levelButtons == null)
            return;

        int buttonsPerPage = GetButtonsPerPage();
        if (buttonsPerPage == 0)
        {
            Debug.LogWarning("MenuManager: level buttons cannot be displayed without level pages.", this);
            return;
        }

        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button button = levelButtons[i];
            if (button == null)
                continue;

            int levelID = GetLevelIdForButton(i);
            bool isCurrentPageButton = GetButtonPage(i) == GetCurrentPhysicalPage();
            bool isVisible = isCurrentPageButton && levelID <= TotalLevels;
            button.gameObject.SetActive(isVisible);
            if (!isVisible)
                continue;

            button.interactable = levelID <= unlockedLevel && IsLevelAvailable(levelID);

            string sceneName = levelSceneNames[levelID - 1];
            int stars = string.IsNullOrWhiteSpace(sceneName)
                ? 0
                : Mathf.Clamp(PlayerPrefs.GetInt("LevelStars_" + sceneName, 0), 0, 3);
            FigmaUITheme.StyleLevelButton(
                button,
                levelID,
                i % buttonsPerPage,
                button.interactable && levelID < unlockedLevel,
                button.interactable && levelID == unlockedLevel,
                stars);
        }
    }

    public void NextLevelPage()
    {
        SetLevelPage(currentPage + 1);
    }

    public void PreviousLevelPage()
    {
        SetLevelPage(currentPage - 1);
    }

    private void SetLevelPage(int pageIndex)
    {
        int pageCount = GetLevelPageCount();
        if (pageCount == 0)
            return;

        currentPage = Mathf.Clamp(pageIndex, 0, pageCount - 1);
        if (levelPages != null)
        {
            int physicalPage = GetCurrentPhysicalPage();
            for (int i = 0; i < levelPages.Length; i++)
            {
                if (levelPages[i] != null)
                    levelPages[i].SetActive(i == physicalPage);
            }
        }

        CheckUnlockedLevels();
        if (pageIndicator != null)
        {
            pageIndicator.text = "Page " + (currentPage + 1) + " / " + pageCount;
            FigmaUITheme.ApplyTextFit(pageIndicator);
        }
    }

    private void EnsureLevelSceneNames()
    {
        if (levelSceneNames == null)
            levelSceneNames = new string[TotalLevels];
        else if (levelSceneNames.Length < TotalLevels)
            System.Array.Resize(ref levelSceneNames, TotalLevels);

        for (int i = 0; i < TotalLevels; i++)
        {
            if (string.IsNullOrWhiteSpace(levelSceneNames[i]))
                levelSceneNames[i] = "Level " + (i + 1);
        }
    }

    private void ConfigureLevelButtons()
    {
        if (levelButtons == null)
            return;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button button = levelButtons[i];
            if (button == null)
                continue;

            int buttonIndex = i;
            button.onClick.RemoveAllListeners();
            for (int listenerIndex = 0;
                listenerIndex < button.onClick.GetPersistentEventCount();
                listenerIndex++)
            {
                button.onClick.SetPersistentListenerState(
                    listenerIndex,
                    UnityEngine.Events.UnityEventCallState.Off);
            }
            button.onClick.AddListener(() => LoadLevel(GetLevelIdForButton(buttonIndex)));
        }
    }

    private int GetButtonsPerPage()
    {
        int physicalPageCount = levelPages == null ? 0 : levelPages.Length;
        if (physicalPageCount == 0 || levelButtons == null || levelButtons.Length == 0)
            return 0;

        return Mathf.CeilToInt((float)levelButtons.Length / physicalPageCount);
    }

    private int GetLevelPageCount()
    {
        int buttonsPerPage = GetButtonsPerPage();
        return buttonsPerPage == 0
            ? 0
            : Mathf.CeilToInt((float)TotalLevels / buttonsPerPage);
    }

    private int GetButtonPage(int buttonIndex)
    {
        int buttonsPerPage = GetButtonsPerPage();
        return buttonsPerPage == 0 ? 0 : buttonIndex / buttonsPerPage;
    }

    private int GetLevelIdForButton(int buttonIndex)
    {
        int buttonsPerPage = GetButtonsPerPage();
        if (buttonsPerPage == 0)
            return 0;

        return currentPage * buttonsPerPage + buttonIndex % buttonsPerPage + 1;
    }

    private int GetCurrentPhysicalPage()
    {
        int physicalPageCount = levelPages == null ? 0 : levelPages.Length;
        return physicalPageCount == 0 ? 0 : currentPage % physicalPageCount;
    }
}