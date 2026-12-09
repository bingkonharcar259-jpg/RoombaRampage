using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    private Canvas canvas;
    private GameObject settingsPanel;
    private GameObject settingsCard;
    private Slider masterSlider;
    private Slider musicSlider;
    private Slider sfxSlider;
    private Text settingsEyebrow;
    private Text settingsTitle;
    private Text settingsDescription;
    private Text masterTitleLabel;
    private Text musicTitleLabel;
    private Text sfxTitleLabel;
    private Text doneLabel;
    private Text masterValueLabel;
    private Text musicValueLabel;
    private Text sfxValueLabel;
    private AudioManager audioManager;
    private bool isBuilt;
    private bool createEntryButton;
    private System.Action closeCallback;

    public static void AttachTo(Canvas targetCanvas)
    {
        AttachTo(targetCanvas, true);
    }

    public static AudioSettingsUI AttachTo(Canvas targetCanvas, bool showEntryButton)
    {
        if (targetCanvas == null)
        {
            Debug.LogWarning("AudioSettingsUI: A Canvas is required to show the audio settings.");
            return null;
        }

        AudioSettingsUI settings = targetCanvas.GetComponent<AudioSettingsUI>();
        if (settings == null)
            settings = targetCanvas.gameObject.AddComponent<AudioSettingsUI>();

        settings.BuildUI(showEntryButton);
        return settings;
    }

    public void ShowSettings(System.Action onClose = null, bool inGameplay = false)
    {
        if (!isBuilt)
            BuildUI(false);

        closeCallback = onClose;
        ApplySettingsCopy(inGameplay);
        OpenSettings();
    }

    public void HideSettings()
    {
        if (settingsPanel != null && settingsPanel.activeSelf)
            CloseSettings();
    }

    private void BuildUI(bool showEntryButton)
    {
        if (isBuilt)
        {
            if (showEntryButton && !createEntryButton)
                CreateEntryButton();
            return;
        }

        isBuilt = true;
        createEntryButton = showEntryButton;
        canvas = GetComponent<Canvas>();
        audioManager = AudioManager.EnsureInstance();
        if (canvas == null)
        {
            Debug.LogError("AudioSettingsUI: This component must be attached to a Canvas.", this);
            return;
        }

        if (showEntryButton)
            CreateEntryButton();

        settingsPanel = CreatePanel();
        settingsCard = settingsPanel.transform.GetChild(0).gameObject;
        settingsEyebrow = CreateText("AudioSettingsEyebrow", settingsCard.transform, "AUDIO",
            new Vector2(0.5f, 1f), new Vector2(0f, -48f * 1.2f), new Vector2(360f, 24f * 1.2f), 17);
        settingsEyebrow.color = FigmaUITheme.FigmaMuted;
        settingsEyebrow.fontStyle = FontStyle.Bold;
        settingsTitle = CreateText("AudioSettingsTitle", settingsCard.transform, "Settings",
            new Vector2(0.5f, 1f), new Vector2(0f, -80.4f), new Vector2(600f, 63f * 1.2f), 56);
        FigmaUITheme.ApplyFont(settingsTitle, FigmaUITheme.LilitaOneFont);
        settingsTitle.fontStyle = FontStyle.Normal;
        settingsDescription = CreateText("AudioSettingsDescription", settingsCard.transform,
            "Set the volume for your clean-up crew.",
            new Vector2(0.5f, 1f), new Vector2(0f, -164.4f), new Vector2(720f, 27f * 1.2f), 23);
        settingsDescription.color = FigmaUITheme.FigmaMuted;
        settingsDescription.fontStyle = FontStyle.Bold;

        Button closeButton = CreateButton(
            "CloseSettingsButton",
            settingsCard.transform,
            string.Empty,
            new Vector2(1f, 1f),
            new Vector2(-31.2f, -31.2f),
            new Vector2(48f * 1.2f, 48f * 1.2f));
        FigmaUITheme.StyleButton(closeButton, FigmaUITheme.FigmaCoral, FigmaUITheme.FigmaInk);
        AddButtonIcon(closeButton, "UI/FigmaOverlays/CloseIcon", 32f * 1.2f);
        closeButton.onClick.AddListener(CloseSettings);

        masterSlider = CreateVolumeRow(
            "Master", "Master Volume", "UI/FigmaOverlays/VolumeIcon", 194f, FigmaUITheme.FigmaGreen,
            out masterTitleLabel, out masterValueLabel);
        musicSlider = CreateVolumeRow(
            "Music", "Music", "UI/FigmaOverlays/MusicIcon", 298f, FigmaUITheme.FigmaTurquoise,
            out musicTitleLabel, out musicValueLabel);
        sfxSlider = CreateVolumeRow(
            "SFX", "Sound Effects", "UI/FigmaOverlays/SparkIcon", 402f, FigmaUITheme.FigmaOrange,
            out sfxTitleLabel, out sfxValueLabel);

        masterSlider.onValueChanged.AddListener(OnVolumesChanged);
        musicSlider.onValueChanged.AddListener(OnVolumesChanged);
        sfxSlider.onValueChanged.AddListener(OnVolumesChanged);
        masterSlider.SetValueWithoutNotify(audioManager.MasterVolume);
        musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audioManager.SfxVolume);
        UpdateLabels();

        Button doneButton = CreateButton(
            "DoneSettingsButton",
            settingsCard.transform,
            "Done",
            new Vector2(0.5f, 0f),
            new Vector2(0f, 48f * 1.2f),
            new Vector2(246f * 1.2f, 59f * 1.2f));
        FigmaUITheme.StyleButton(doneButton, FigmaUITheme.FigmaGreen, FigmaUITheme.FigmaInk);
        doneLabel = doneButton.GetComponentInChildren<Text>(true);
        FigmaUITheme.ApplyFont(doneLabel, FigmaUITheme.RuntimeFont);
        doneLabel.fontSize = Mathf.RoundToInt(25f * 1.2f);
        doneLabel.color = new Color(1f, 0.957f, 0.808f, 1f);
        Outline doneOutline = doneLabel.gameObject.AddComponent<Outline>();
        doneOutline.effectColor = FigmaUITheme.FigmaInk;
        doneOutline.effectDistance = new Vector2(1.5f, -1.5f);
        Shadow doneShadow = doneLabel.gameObject.AddComponent<Shadow>();
        doneShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        doneShadow.effectDistance = new Vector2(1f, -2f);
        AddButtonTrim(doneButton, "UI/FigmaOverlays/SettingsDoneTrim");
        doneButton.onClick.AddListener(CloseSettings);
        settingsPanel.SetActive(false);
    }

    private GameObject CreatePanel()
    {
        GameObject panel = new GameObject("AudioSettingsOverlay", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image overlay = panel.GetComponent<Image>();
        overlay.color = new Color(FigmaUITheme.Ink.r, FigmaUITheme.Ink.g, FigmaUITheme.Ink.b, 0.42f);
        overlay.raycastTarget = true;

        GameObject card = new GameObject("AudioSettingsCard", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(panel.transform, false);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(716f * 1.2f, 622f * 1.2f);
        FigmaUITheme.StyleVisibleModalPanel(card.GetComponent<Image>());
        return panel;
    }

    private Slider CreateVolumeRow(
        string label,
        string caption,
        string iconResource,
        float top,
        Color fillColor,
        out Text titleLabel,
        out Text valueLabel)
    {
        const float scale = 1.2f;
        GameObject row = new GameObject(label + "VolumeRow", typeof(RectTransform), typeof(Image));
        row.transform.SetParent(settingsCard.transform, false);
        RectTransform rowRect = row.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0f, 1f);
        rowRect.anchorMax = new Vector2(0f, 1f);
        rowRect.pivot = new Vector2(0f, 1f);
        rowRect.anchoredPosition = new Vector2(40f * scale, -top * scale);
        rowRect.sizeDelta = new Vector2(636f * scale, 91f * scale);
        Image rowImage = row.GetComponent<Image>();
        rowImage.sprite = FigmaUITheme.RoundedSprite;
        rowImage.type = Image.Type.Sliced;
        rowImage.color = FigmaUITheme.FigmaCream;
        Outline rowOutline = row.AddComponent<Outline>();
        rowOutline.effectColor = FigmaUITheme.FigmaInk;
        rowOutline.effectDistance = new Vector2(3.2f, -3.2f);
        Shadow rowShadow = row.AddComponent<Shadow>();
        rowShadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.85f);
        rowShadow.effectDistance = new Vector2(0f, -6f);

        CreateRowIcon(row.transform, iconResource, 19f * scale, 18f * scale, 34f * scale);

        titleLabel = CreateText(
            label + "VolumeLabel",
            row.transform,
            caption,
            new Vector2(0f, 1f),
            new Vector2(54f * scale, -19f * scale),
            new Vector2(460f * scale, 34f * scale),
            26);
        titleLabel.alignment = TextAnchor.MiddleLeft;
        titleLabel.fontStyle = FontStyle.Bold;
        titleLabel.color = FigmaUITheme.FigmaInk;
        FigmaUITheme.ApplyFont(titleLabel, FigmaUITheme.RuntimeFont);

        valueLabel = CreateText(
            label + "VolumeValue",
            row.transform,
            "100%",
            new Vector2(1f, 1f),
            new Vector2(-19f * scale, -17f * scale),
            new Vector2(50f * scale, 28f * scale),
            23);
        valueLabel.alignment = TextAnchor.MiddleRight;
        valueLabel.fontStyle = FontStyle.Bold;
        valueLabel.color = FigmaUITheme.FigmaInk;
        FigmaUITheme.ApplyFont(valueLabel, FigmaUITheme.RuntimeFont);

        GameObject sliderObject = new GameObject(
            label + "VolumeSlider",
            typeof(RectTransform),
            typeof(Image),
            typeof(Slider));
        sliderObject.transform.SetParent(row.transform, false);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0f, 1f);
        sliderRect.anchorMax = new Vector2(0f, 1f);
        sliderRect.pivot = new Vector2(0f, 1f);
        sliderRect.anchoredPosition = new Vector2(19f * scale, -60f * scale);
        sliderRect.sizeDelta = new Vector2(598f * scale, 12f * scale);
        Image track = sliderObject.GetComponent<Image>();
        track.sprite = FigmaUITheme.RoundedSprite;
        track.type = Image.Type.Sliced;
        track.color = new Color(0.31f, 0.20f, 0.22f, 1f);

        GameObject fillObject = new GameObject(label + "Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(sliderObject.transform, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.sprite = FigmaUITheme.RoundedSprite;
        fillImage.type = Image.Type.Sliced;
        fillImage.color = fillColor;

        GameObject handleObject = new GameObject(label + "Handle", typeof(RectTransform), typeof(Image));
        handleObject.transform.SetParent(sliderObject.transform, false);
        RectTransform handleRect = handleObject.GetComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(0f, 0.5f);
        handleRect.anchorMax = new Vector2(0f, 0.5f);
        handleRect.sizeDelta = new Vector2(25f * scale, 25f * scale);
        Image handleImage = handleObject.GetComponent<Image>();
        handleImage.sprite = FigmaUITheme.RoundedSprite;
        handleImage.type = Image.Type.Sliced;
        handleImage.color = FigmaUITheme.FigmaGold;
        Outline handleOutline = handleObject.AddComponent<Outline>();
        handleOutline.effectColor = FigmaUITheme.FigmaInk;
        handleOutline.effectDistance = new Vector2(1.5f, -1.5f);

        Text handleMark = CreateText(
            label + "HandleMark",
            handleObject.transform,
            "-",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(12f * scale, 12f * scale),
            11);
        handleMark.color = FigmaUITheme.FigmaInk;

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.direction = Slider.Direction.LeftToRight;
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        UiAudioFeedback.Attach(sliderObject);
        return slider;
    }

    private static void CreateRowIcon(
        Transform parent,
        string resourcePath,
        float x,
        float y,
        float size)
    {
        GameObject iconObject = new GameObject("VolumeIcon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(parent, false);
        RectTransform rect = iconObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(size, size);
        Image icon = iconObject.GetComponent<Image>();
        bool hasIcon = FigmaUITheme.SetResourceSprite(icon, resourcePath);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        if (!hasIcon)
        {
            FigmaUITheme.CreateIconFallback(
                iconObject.transform,
                "FallbackGlyph",
                resourcePath,
                Vector2.zero,
                new Vector2(size, size),
                Mathf.RoundToInt(28f * 1.2f));
        }
    }

    private static void AddButtonIcon(Button button, string resourcePath, float size)
    {
        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null)
            label.text = string.Empty;

        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(button.transform, false);
        RectTransform rect = iconObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(size, size);
        Image icon = iconObject.GetComponent<Image>();
        bool hasIcon = FigmaUITheme.SetResourceSprite(icon, resourcePath);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        if (!hasIcon && label != null)
        {
            FigmaUITheme.CreateIconFallback(
                button.transform,
                "FallbackIcon",
                resourcePath,
                Vector2.zero,
                new Vector2(size, size),
                Mathf.RoundToInt(24f * 1.2f));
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

    private Button CreateButton(
        string objectName,
        Transform parent,
        string label,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = FigmaUITheme.Green;
        image.sprite = FigmaUITheme.RoundedSprite;
        image.type = Image.Type.Sliced;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = FigmaUITheme.Green;
        colors.highlightedColor = FigmaUITheme.GreenHover;
        colors.pressedColor = FigmaUITheme.Ink;
        button.colors = colors;

        Text buttonLabel = CreateText(
            objectName + "Label",
            buttonObject.transform,
            label,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            size,
            20);
        buttonLabel.color = FigmaUITheme.Ink;
        buttonLabel.fontStyle = FontStyle.Bold;
        buttonLabel.raycastTarget = false;
        UiAudioFeedback.Attach(buttonObject);
        return button;
    }

    private Text CreateText(
        string objectName,
        Transform parent,
        string content,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        FigmaUITheme.ApplyFont(text, FigmaUITheme.RuntimeFont);
        text.fontSize = Mathf.RoundToInt(fontSize * 1.2f);
        text.color = FigmaUITheme.Ink;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }

    private static Font GetRuntimeFont()
    {
        Font font = FigmaUITheme.RuntimeFont;
        if (font == null)
            Debug.LogError("AudioSettingsUI: No UI font could be loaded.");
        return font;
    }

    private void OnVolumesChanged(float value)
    {
        audioManager.SetVolumes(masterSlider.value, musicSlider.value, sfxSlider.value);
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        masterValueLabel.text = Mathf.RoundToInt(masterSlider.value * 100f) + "%";
        musicValueLabel.text = Mathf.RoundToInt(musicSlider.value * 100f) + "%";
        sfxValueLabel.text = Mathf.RoundToInt(sfxSlider.value * 100f) + "%";
    }

    private void OpenSettings()
    {
        UpdateLabels();
        settingsPanel.transform.SetAsLastSibling();
        settingsPanel.SetActive(true);
    }

    private void ApplySettingsCopy(bool inGameplay)
    {
        settingsEyebrow.text = "AUDIO";
        settingsTitle.text = "Settings";
        settingsDescription.text = inGameplay
            ? "Adjust audio levels during gameplay."
            : "Set the volume for your clean-up crew.";
        masterTitleLabel.text = "Master Volume";
        musicTitleLabel.text = "Music";
        sfxTitleLabel.text = "Sound Effects";
        doneLabel.text = "Done";
    }

    private void OpenMenuSettings()
    {
        ApplySettingsCopy(false);
        OpenSettings();
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        System.Action callback = closeCallback;
        closeCallback = null;
        if (callback != null)
            callback();
    }

    private void CreateEntryButton()
    {
        createEntryButton = true;
        Button openButton = CreateButton(
            "SettingsButton",
            canvas.transform,
            "Settings",
            new Vector2(1f, 1f),
            new Vector2(-74f, -50f),
            new Vector2(204f, 70f));
        FigmaUITheme.StyleButton(openButton, FigmaUITheme.Turquoise, FigmaUITheme.Ink);
        FigmaUITheme.ApplyFont(openButton.GetComponentInChildren<Text>(true), FigmaUITheme.RuntimeFont);
        openButton.onClick.AddListener(OpenMenuSettings);
    }
}
