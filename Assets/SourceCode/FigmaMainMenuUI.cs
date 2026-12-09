using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class FigmaMainMenuUI : MonoBehaviour
{
    private const float CanvasScale = 1.2f;
    private const string AssetRoot = "UI/FigmaMainMenu/";

    private static readonly Color Ink = new Color(0.208f, 0.122f, 0.125f, 1f);
    private static readonly Color PlayTop = new Color32(255, 206, 87, 255);
    private static readonly Color PlayBottom = new Color32(245, 139, 51, 255);
    private static readonly Color LevelTop = new Color32(255, 230, 140, 255);
    private static readonly Color LevelBottom = new Color32(241, 189, 92, 255);
    private static readonly Color ShopTop = new Color32(162, 226, 218, 255);
    private static readonly Color ShopBottom = new Color32(89, 185, 180, 255);
    private static readonly Color TutorialTop = new Color32(239, 180, 136, 255);
    private static readonly Color TutorialBottom = new Color32(214, 140, 98, 255);
    private static readonly Color Cream = new Color(1f, 0.957f, 0.808f, 1f);

    private static readonly Dictionary<string, Sprite> LoadedSprites = new Dictionary<string, Sprite>();
    private static TMP_FontAsset runtimeFont;
    private static TMP_FontAsset playFont;

    [SerializeField] private GameObject screenRoot;
    [SerializeField] private TextMeshProUGUI taglineText;
    [SerializeField] private TextMeshProUGUI playText;
    [SerializeField] private TextMeshProUGUI selectLevelText;
    [SerializeField] private TextMeshProUGUI shopText;
    [SerializeField] private TextMeshProUGUI tutorialText;
    [SerializeField] private TextMeshProUGUI settingsText;
    [SerializeField] private TextMeshProUGUI exitText;

    private MenuManager menuManager;
    private AudioSettingsUI audioSettings;
    private RectTransform logoArtworkRect;
    private Vector2 logoArtworkBasePosition;

    public GameObject ScreenRoot
    {
        get { return screenRoot; }
    }

    public TextMeshProUGUI TaglineText
    {
        get { return taglineText; }
    }

    public TextMeshProUGUI PlayText
    {
        get { return playText; }
    }

    public TextMeshProUGUI SelectLevelText
    {
        get { return selectLevelText; }
    }

    public TextMeshProUGUI ShopText
    {
        get { return shopText; }
    }

    public TextMeshProUGUI TutorialText
    {
        get { return tutorialText; }
    }

    public TextMeshProUGUI SettingsText
    {
        get { return settingsText; }
    }

    public TextMeshProUGUI ExitText
    {
        get { return exitText; }
    }

    private void Update()
    {
        if (logoArtworkRect == null)
            return;

        float offset = Mathf.Sin(Time.unscaledTime * 1.4f) * 8f * CanvasScale;
        logoArtworkRect.anchoredPosition = logoArtworkBasePosition + Vector2.up * offset;
    }

    public static FigmaMainMenuUI Attach(
        Canvas canvas,
        MenuManager manager,
        AudioSettingsUI settings)
    {
        if (canvas == null || manager == null)
        {
            Debug.LogWarning("FigmaMainMenuUI: A Canvas and MenuManager are required.");
            return null;
        }

        FigmaMainMenuUI mainMenu = canvas.GetComponent<FigmaMainMenuUI>();
        if (mainMenu == null)
            mainMenu = canvas.gameObject.AddComponent<FigmaMainMenuUI>();

        mainMenu.menuManager = manager;
        mainMenu.audioSettings = settings;
        mainMenu.BuildIfNeeded(canvas);
        mainMenu.BindButtons();
        return mainMenu;
    }

    public void SetVisible(bool visible)
    {
        if (screenRoot != null)
            screenRoot.SetActive(visible);
    }

    private void BuildIfNeeded(Canvas canvas)
    {
        if (screenRoot != null)
            return;

        screenRoot = new GameObject("FigmaMainMenuRoot", typeof(RectTransform));
        screenRoot.transform.SetParent(canvas.transform, false);
        StretchToParent(screenRoot.GetComponent<RectTransform>());

        CreateBackgroundLayer(
            screenRoot.transform,
            "EnvironmentBackground",
            "BackgroundLayerA",
            0f,
            0f,
            1600f,
            900f,
            false);
        CreateBackgroundLayer(
            screenRoot.transform,
            "LogoArtwork",
            "BackgroundLayerB",
            -33f,
            -348f,
            1666f,
            1144f,
            false);

        CreateMenuCard(screenRoot.transform);
        CreateExitButton(screenRoot.transform);
        CreateSettingsButton(screenRoot.transform);
        screenRoot.transform.SetAsLastSibling();
    }

    private void CreateBackgroundLayer(
        Transform parent,
        string objectName,
        string assetName,
        float left,
        float top,
        float width,
        float height,
        bool cover)
    {
        Image image = CreateImage(parent, objectName, assetName, false);
        image.type = Image.Type.Simple;
        float imageWidth = width;
        float imageHeight = height;
        if (cover && image.sprite != null)
        {
            float scale = Mathf.Max(
                width / image.sprite.rect.width,
                height / image.sprite.rect.height);
            imageWidth = image.sprite.rect.width * scale;
            imageHeight = image.sprite.rect.height * scale;
            left -= (imageWidth - width) * 0.5f;
            top -= (imageHeight - height) * 0.5f;
        }

        if (objectName == "EnvironmentBackground")
        {
            StretchToParent(image.rectTransform);
        }
        else
        {
            SetTopLeftRect(
                image.rectTransform,
                left * CanvasScale,
                -top * CanvasScale,
                imageWidth * CanvasScale,
                imageHeight * CanvasScale);
        }
        image.preserveAspect = false;
        image.raycastTarget = false;
        if (objectName == "LogoArtwork")
        {
            logoArtworkRect = image.rectTransform;
            logoArtworkBasePosition = logoArtworkRect.anchoredPosition;
        }
    }

    private void CreateMenuCard(Transform parent)
    {
        GameObject card = new GameObject(
            "MainMenuControls",
            typeof(RectTransform),
            typeof(Image),
            typeof(Shadow));
        card.transform.SetParent(parent, false);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        SetCenteredRect(
            cardRect,
            new Vector2(0f, -240f * CanvasScale),
            new Vector2(524f * CanvasScale, 304f * CanvasScale));

        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = FigmaUITheme.RoundedSprite;
        cardImage.type = Image.Type.Sliced;
        cardImage.color = new Color32(249, 218, 163, 255);
        cardImage.raycastTarget = false;
        Shadow shadow = card.GetComponent<Shadow>();
        shadow.effectColor = new Color(0.18f, 0.094f, 0.13f, 0.38f);
        shadow.effectDistance = new Vector2(0f, -18f * CanvasScale);
        shadow.useGraphicAlpha = true;

        Image frame = CreateImage(card.transform, "PaperFrame", "MainMenuControlsFrame", false);
        StretchToParent(frame.rectTransform);
        frame.raycastTarget = false;

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
        content.transform.SetParent(card.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        StretchToParent(contentRect);
        contentRect.offsetMin = new Vector2(29f, 29f) * CanvasScale;
        contentRect.offsetMax = new Vector2(-29f, -29f) * CanvasScale;

        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.spacing = 13f * CanvasScale;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        taglineText = CreateText(
            content.transform,
            "Tagline",
            "A tiny cleaning adventure",
            26f,
            Ink,
            31f,
            305f);

        Button playButton = CreateMenuButton(
            content.transform,
            "PlayButton",
            "PlayTrim",
            "PlayIcon",
            "Play",
            66f,
            5f,
            PlayTop,
            PlayBottom,
            38f,
            80f,
            42f,
            Cream,
            out playText,
            PlayFontAsset());
        playText.fontStyle = FontStyles.Normal;
        playText.enableAutoSizing = false;
        playText.overflowMode = TextOverflowModes.Overflow;
        playText.maskable = false;
        playText.transform.SetAsLastSibling();
        Shadow playTextShadow = playText.gameObject.AddComponent<Shadow>();
        playTextShadow.effectColor = new Color(0.18f, 0.094f, 0.13f, 0.8f);
        playTextShadow.effectDistance = new Vector2(2f, -2f) * CanvasScale;
        playTextShadow.useGraphicAlpha = true;
        Button selectLevelButton = CreateMenuButton(
            content.transform,
            "SelectLevelButton",
            "SelectLevelTrim",
            "GridIcon",
            "Select level",
            56f,
            3.5f,
            LevelTop,
            LevelBottom,
            23f,
            122f,
            23f,
            Ink,
            out selectLevelText);
        AddButtonHeight(playButton.gameObject, 66f);
        AddButtonHeight(selectLevelButton.gameObject, 56f);

        GameObject links = new GameObject(
            "ShopAndTutorialLinks",
            typeof(RectTransform),
            typeof(HorizontalLayoutGroup),
            typeof(LayoutElement));
        links.transform.SetParent(content.transform, false);
        LayoutElement linksLayout = links.GetComponent<LayoutElement>();
        linksLayout.preferredHeight = 54f * CanvasScale;
        linksLayout.minHeight = 54f * CanvasScale;
        HorizontalLayoutGroup linksGroup = links.GetComponent<HorizontalLayoutGroup>();
        linksGroup.padding = new RectOffset(0, 0, 0, 0);
        linksGroup.spacing = 12f * CanvasScale;
        linksGroup.childAlignment = TextAnchor.MiddleCenter;
        linksGroup.childControlWidth = true;
        linksGroup.childControlHeight = true;
        linksGroup.childForceExpandWidth = true;
        linksGroup.childForceExpandHeight = false;

        Button shopButton = CreateMenuButton(
            links.transform,
            "ShopButton",
            "ShopTrim",
            "ShopIcon",
            "Shop",
            54f,
            3.5f,
            ShopTop,
            ShopBottom,
            26f,
            47f,
            21f,
            Ink,
            out shopText);
        Button tutorialButton = CreateMenuButton(
            links.transform,
            "HowToPlayButton",
            "TutorialTrim",
            "HelpIcon",
            "How to play",
            54f,
            3.5f,
            TutorialTop,
            TutorialBottom,
            23f,
            145f,
            21f,
            Ink,
            out tutorialText);
        AddButtonWidth(shopButton.gameObject, 227f);
        AddButtonWidth(tutorialButton.gameObject, 227f);
    }

    private void CreateSettingsButton(Transform parent)
    {
        Button settingsButton = CreateMenuButton(
            parent,
            "SettingsButton",
            "SettingsButton",
            "SettingsIcon",
            "Settings",
            58f,
            3.5f,
            ShopTop,
            ShopBottom,
            23f,
            90f,
            21f,
            Ink,
            out settingsText);
        SetTopRightRect(
            settingsButton.GetComponent<RectTransform>(),
            -50f * CanvasScale,
            -42f * CanvasScale,
            170f * CanvasScale,
            58f * CanvasScale);
    }

    private void CreateExitButton(Transform parent)
    {
        Button exitButton = CreateMenuButton(
            parent,
            "ExitButton",
            "SettingsButton",
            null,
            "Exit",
            58f,
            3.5f,
            TutorialTop,
            TutorialBottom,
            0f,
            90f,
            21f,
            Ink,
            out exitText);
        SetTopLeftRect(
            exitButton.GetComponent<RectTransform>(),
            50f * CanvasScale,
            -42f * CanvasScale,
            170f * CanvasScale,
            58f * CanvasScale);
    }

    private Button CreateMenuButton(
        Transform parent,
        string objectName,
        string trimSprite,
        string iconSprite,
        string label,
        float height,
        float border,
        Color fillTop,
        Color fillBottom,
        float iconSize,
        float labelWidth,
        float fontSize,
        Color textColor,
        out TextMeshProUGUI labelText,
        TMP_FontAsset labelFont = null)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button),
            typeof(Outline),
            typeof(Shadow),
            typeof(LayoutElement));
        buttonObject.transform.SetParent(parent, false);
        Image borderImage = buttonObject.GetComponent<Image>();
        borderImage.sprite = FigmaUITheme.RoundedSprite;
        borderImage.type = Image.Type.Sliced;
        borderImage.color = Ink;
        borderImage.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = borderImage;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Ink;
        colors.highlightedColor = new Color(0.32f, 0.20f, 0.20f, 1f);
        colors.pressedColor = new Color(0.15f, 0.08f, 0.09f, 1f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        Outline outline = buttonObject.GetComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(2f, -2f) * CanvasScale;
        outline.useGraphicAlpha = true;
        Shadow shadow = buttonObject.GetComponent<Shadow>();
        shadow.effectColor = new Color(0.18f, 0.094f, 0.13f, 0.55f);
        shadow.effectDistance = new Vector2(0f, -7f) * CanvasScale;
        shadow.useGraphicAlpha = true;

        LayoutElement buttonLayout = buttonObject.GetComponent<LayoutElement>();
        buttonLayout.preferredHeight = height * CanvasScale;
        buttonLayout.minHeight = height * CanvasScale;

        Image fillImage = CreateImage(buttonObject.transform, "Fill", null, false);
        fillImage.sprite = FigmaUITheme.RoundedSprite;
        fillImage.type = Image.Type.Sliced;
        fillImage.color = Color.Lerp(fillTop, fillBottom, 0.5f);
        fillImage.raycastTarget = false;
        StretchToParent(fillImage.rectTransform);
        fillImage.rectTransform.offsetMin = Vector2.one * border * CanvasScale;
        fillImage.rectTransform.offsetMax = Vector2.one * -border * CanvasScale;

        Image trimImage = CreateImage(buttonObject.transform, "FrameHighlights", trimSprite, false);
        StretchToParent(trimImage.rectTransform);
        trimImage.raycastTarget = false;

        GameObject contents = new GameObject(
            "ButtonContents",
            typeof(RectTransform));
        contents.transform.SetParent(buttonObject.transform, false);
        StretchToParent(contents.GetComponent<RectTransform>());

        Image icon = CreateImage(contents.transform, "Icon", iconSprite, false);
        float iconWidth = iconSize * CanvasScale;
        float labelPixelWidth = labelWidth * CanvasScale;
        float contentsWidth;
        if (iconSize > 0f)
        {
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            contentsWidth = iconWidth + 10f * CanvasScale + labelPixelWidth;
            SetCenteredRect(
                icon.rectTransform,
                new Vector2(-contentsWidth * 0.5f + iconWidth * 0.5f, 0f),
                new Vector2(iconWidth, iconWidth));
        }
        else
        {
            icon.gameObject.SetActive(false);
            contentsWidth = labelPixelWidth;
        }

        labelText = CreateText(
            contents.transform,
            "Label",
            label,
            fontSize,
            textColor,
            32f,
            labelWidth,
            labelFont);
        RectTransform labelRect = labelText.rectTransform;
        labelRect.anchorMin = new Vector2(0.5f, 0.5f);
        labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        if (iconSize > 0f)
        {
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = new Vector2(
                -contentsWidth * 0.5f + iconWidth + 10f * CanvasScale,
                0f);
        }
        else
        {
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
        }
        labelRect.sizeDelta = new Vector2(labelPixelWidth, 32f * CanvasScale);

        UiAudioFeedback.Attach(buttonObject);
        return button;
    }

    private TextMeshProUGUI CreateText(
        Transform parent,
        string objectName,
        string value,
        float fontSize,
        Color color,
        float height,
        float width,
        TMP_FontAsset fontAsset = null)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI),
            typeof(LayoutElement));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = fontAsset != null ? fontAsset : RuntimeFontAsset();
        text.text = value;
        text.fontSize = fontSize * CanvasScale;
        text.fontStyle = FontStyles.Bold;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(12f, fontSize * CanvasScale * 0.72f);
        text.fontSizeMax = fontSize * CanvasScale;
        text.overflowMode = TextOverflowModes.Truncate;
        text.raycastTarget = false;

        LayoutElement layout = textObject.GetComponent<LayoutElement>();
        layout.preferredHeight = height * CanvasScale;
        layout.minHeight = height * CanvasScale;
        layout.preferredWidth = width * CanvasScale;
        layout.minWidth = width * CanvasScale;
        return text;
    }

    private Image CreateImage(Transform parent, string objectName, string spriteName, bool raycastTarget)
    {
        GameObject imageObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        imageObject.transform.SetParent(parent, false);

        Image image = imageObject.GetComponent<Image>();
        image.raycastTarget = raycastTarget;
        if (!string.IsNullOrEmpty(spriteName))
            image.sprite = LoadSprite(spriteName);
        return image;
    }

    private static Sprite LoadSprite(string assetName)
    {
        string resourcePath = AssetRoot + assetName;
        Sprite sprite;
        if (LoadedSprites.TryGetValue(resourcePath, out sprite) && sprite != null)
            return sprite;

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogError("FigmaMainMenuUI: Missing menu image at Resources/" + resourcePath + ".png.");
            return null;
        }

        texture.wrapMode = TextureWrapMode.Clamp;
        sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
        sprite.name = assetName;
        LoadedSprites[resourcePath] = sprite;
        return sprite;
    }

    private static TMP_FontAsset RuntimeFontAsset()
    {
        if (runtimeFont != null)
            return runtimeFont;

        Font sourceFont = Resources.Load<Font>("Fonts/Fredoka");
        if (sourceFont == null)
        {
            Debug.LogError("FigmaMainMenuUI: Fredoka was not found at Resources/Fonts/Fredoka.ttf.");
            return TMP_Settings.defaultFontAsset;
        }

        runtimeFont = TMP_FontAsset.CreateFontAsset(sourceFont);
        if (runtimeFont == null)
        {
            Debug.LogError("FigmaMainMenuUI: Could not create a TextMeshPro font asset from Fredoka.");
            return TMP_Settings.defaultFontAsset;
        }

        runtimeFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        return runtimeFont;
    }

    private static TMP_FontAsset PlayFontAsset()
    {
        if (playFont != null)
            return playFont;

        Font sourceFont = Resources.Load<Font>("Fonts/LilitaOne-Regular");
        if (sourceFont == null)
        {
            Debug.LogError("FigmaMainMenuUI: Lilita One was not found at Resources/Fonts/LilitaOne-Regular.ttf.");
            return RuntimeFontAsset();
        }

        playFont = TMP_FontAsset.CreateFontAsset(sourceFont);
        if (playFont == null)
        {
            Debug.LogError("FigmaMainMenuUI: Could not create a TextMeshPro font asset from Lilita One.");
            return RuntimeFontAsset();
        }

        playFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        return playFont;
    }

    private void BindButtons()
    {
        Button playButton = FindButton("MainMenuControls/Content/PlayButton");
        Button selectLevelButton = FindButton("MainMenuControls/Content/SelectLevelButton");
        Button shopButton = FindButton("MainMenuControls/Content/ShopAndTutorialLinks/ShopButton");
        Button tutorialButton = FindButton("MainMenuControls/Content/ShopAndTutorialLinks/HowToPlayButton");
        Button settingsButton = FindButton("SettingsButton");
        Button exitButton = FindButton("ExitButton");

        Bind(playButton, menuManager.PlayHighestLevel);
        Bind(selectLevelButton, menuManager.ShowLevelSelect);
        Bind(shopButton, OpenShop);
        Bind(tutorialButton, OpenTutorial);
        Bind(settingsButton, OpenSettings);
        Bind(exitButton, menuManager.QuitGame);

        taglineText = FindText("MainMenuControls/Content/Tagline");
        playText = FindText("MainMenuControls/Content/PlayButton/ButtonContents/Label");
        selectLevelText = FindText("MainMenuControls/Content/SelectLevelButton/ButtonContents/Label");
        shopText = FindText("MainMenuControls/Content/ShopAndTutorialLinks/ShopButton/ButtonContents/Label");
        tutorialText = FindText("MainMenuControls/Content/ShopAndTutorialLinks/HowToPlayButton/ButtonContents/Label");
        settingsText = FindText("SettingsButton/ButtonContents/Label");
        exitText = FindText("ExitButton/ButtonContents/Label");
    }

    private Button FindButton(string relativePath)
    {
        Transform target = screenRoot.transform.Find(relativePath);
        return target != null ? target.GetComponent<Button>() : null;
    }

    private TextMeshProUGUI FindText(string relativePath)
    {
        Transform target = screenRoot.transform.Find(relativePath);
        return target != null ? target.GetComponent<TextMeshProUGUI>() : null;
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    private void OpenShop()
    {
        FigmaMenuScreens screens = GetComponent<FigmaMenuScreens>();
        if (screens == null)
        {
            Debug.LogWarning("FigmaMainMenuUI: The shop screen is unavailable.", this);
            return;
        }

        screens.ShowShop();
    }

    private void OpenTutorial()
    {
        FigmaMenuScreens screens = GetComponent<FigmaMenuScreens>();
        if (screens == null)
        {
            Debug.LogWarning("FigmaMainMenuUI: The tutorial screen is unavailable.", this);
            return;
        }

        screens.ShowTutorial();
    }

    private void OpenSettings()
    {
        if (audioSettings == null)
        {
            Debug.LogWarning("FigmaMainMenuUI: Audio settings are unavailable.", this);
            return;
        }

        audioSettings.ShowSettings();
    }

    private static void AddButtonHeight(GameObject buttonObject, float height)
    {
        LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
        layout.preferredHeight = height * CanvasScale;
        layout.minHeight = height * CanvasScale;
    }

    private static void AddButtonWidth(GameObject buttonObject, float width)
    {
        LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
        layout.preferredWidth = width * CanvasScale;
        layout.minWidth = width * CanvasScale;
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetTopLeftRect(
        RectTransform rect,
        float left,
        float top,
        float width,
        float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(left, top);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void SetTopRightRect(
        RectTransform rect,
        float right,
        float top,
        float width,
        float height)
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
}
