using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.VectorGraphics;

public static class FigmaUITheme
{
    private const float CanvasScale = 1.2f;
    private const float LevelSelectScale = 1.04f;

    public static readonly Color Ink = new Color(0.22f, 0.12f, 0.11f, 1f);
    public static readonly Color Green = new Color(0.34f, 0.76f, 0.73f, 1f);
    public static readonly Color GreenHover = new Color(0.43f, 0.84f, 0.80f, 1f);
    public static readonly Color PaleGreen = new Color(0.61f, 0.87f, 0.34f, 1f);
    public static readonly Color Cream = new Color(0.98f, 0.83f, 0.61f, 1f);
    public static readonly Color Line = new Color(0.29f, 0.17f, 0.15f, 1f);
    public static readonly Color Muted = new Color(0.43f, 0.27f, 0.21f, 1f);
    public static readonly Color Orange = new Color(1f, 0.63f, 0.18f, 1f);
    public static readonly Color Gold = new Color(0.98f, 0.76f, 0.34f, 1f);
    public static readonly Color Turquoise = Green;
    public static readonly Color Coral = new Color(0.86f, 0.54f, 0.39f, 1f);
    public static readonly Color Locked = new Color(0.79f, 0.64f, 0.49f, 1f);
    public static readonly Color FigmaInk = new Color(0.208f, 0.122f, 0.125f, 1f);
    public static readonly Color FigmaMuted = new Color(0.318f, 0.208f, 0.153f, 1f);
    public static readonly Color FigmaCream = new Color(1f, 0.886f, 0.659f, 1f);
    public static readonly Color FigmaGreen = new Color(0.522f, 0.769f, 0.329f, 1f);
    public static readonly Color FigmaTurquoise = new Color(0.349f, 0.725f, 0.706f, 1f);
    public static readonly Color FigmaSettingsButton = new Color(0.42f, 0.76f, 0.74f, 1f);
    public static readonly Color FigmaGold = new Color(0.945f, 0.741f, 0.361f, 1f);
    public static readonly Color FigmaOrange = new Color(0.961f, 0.545f, 0.2f, 1f);
    public static readonly Color FigmaCoral = new Color(0.918f, 0.388f, 0.329f, 1f);

    private static Sprite roundedSprite;
    private static Sprite buttonSprite;
    private static Sprite mainMenuLogoSprite;
    private static Sprite playIconSprite;
    private static Sprite levelIconSprite;
    private static Sprite shopIconSprite;
    private static Sprite tutorialIconSprite;
    private static readonly Dictionary<string, Sprite> ResourceSprites = new Dictionary<string, Sprite>();
    private static Font runtimeFont;
    private static bool runtimeFontResolved;
    private static Font nunitoFont;
    private static bool nunitoFontResolved;
    private static Font lilitaOneFont;
    private static bool lilitaOneFontResolved;
    private static readonly HashSet<string> ReportedMissingResourcePaths = new HashSet<string>();

    public static Font RuntimeFont
    {
        get
        {
            if (runtimeFontResolved)
                return runtimeFont;

            runtimeFontResolved = true;
            runtimeFont = Resources.Load<Font>("Fonts/Fredoka");
            if (runtimeFont == null)
            {
                Debug.LogWarning("FigmaUITheme: Fredoka was not found at Resources/Fonts/Fredoka; using Unity's built-in UI font.");
                runtimeFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            if (runtimeFont == null)
                runtimeFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (runtimeFont == null)
                Debug.LogError("FigmaUITheme: No runtime UI font could be loaded.");

            return runtimeFont;
        }
    }

    public static void ApplyFont(Text text)
    {
        if (text != null)
            text.font = RuntimeFont;
    }

    public static Font NunitoFont
    {
        get
        {
            if (nunitoFontResolved)
                return nunitoFont;

            nunitoFontResolved = true;
            nunitoFont = Resources.Load<Font>("Fonts/Nunito-Variable");
            if (nunitoFont == null)
            {
                Debug.LogWarning("FigmaUITheme: Nunito was not found at Resources/Fonts/Nunito-Variable; using Fredoka.");
                nunitoFont = RuntimeFont;
            }

            return nunitoFont;
        }
    }

    public static Font LilitaOneFont
    {
        get
        {
            if (lilitaOneFontResolved)
                return lilitaOneFont;

            lilitaOneFontResolved = true;
            lilitaOneFont = Resources.Load<Font>("Fonts/LilitaOne-Regular");
            if (lilitaOneFont == null)
            {
                Debug.LogWarning("FigmaUITheme: Lilita One was not found at Resources/Fonts/LilitaOne-Regular; using Fredoka.");
                lilitaOneFont = RuntimeFont;
            }

            return lilitaOneFont;
        }
    }

    public static void ApplyFont(Text text, Font font)
    {
        if (text != null)
            text.font = font;
    }

    private static Font FontWithCharacter(char character)
    {
        Font font = NunitoFont;
        if (font != null && font.HasCharacter(character))
            return font;

        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null && font.HasCharacter(character))
            return font;

        return RuntimeFont;
    }

    public static Sprite LoadResourceSprite(string resourcePath)
    {
        Sprite sprite;
        if (ResourceSprites.TryGetValue(resourcePath, out sprite) && sprite != null)
            return sprite;

        sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                if (ReportedMissingResourcePaths.Add(resourcePath))
                    Debug.LogError("FigmaUITheme: Could not load the UI asset at Resources/" + resourcePath + ".");
                return null;
            }

            sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
            sprite.name = resourcePath.Substring(resourcePath.LastIndexOf('/') + 1);
        }

        ResourceSprites[resourcePath] = sprite;
        return sprite;
    }

    public static bool SetResourceSprite(Image image, string resourcePath)
    {
        if (image == null)
            return false;

        Sprite sprite = LoadResourceSprite(resourcePath);
        if (sprite == null)
        {
            image.enabled = false;
            return false;
        }

        if (sprite.texture == null)
        {
            Transform svgTransform = image.transform.Find("SVGGraphic");
            GameObject svgObject = svgTransform != null
                ? svgTransform.gameObject
                : new GameObject("SVGGraphic", typeof(RectTransform), typeof(SVGImage));
            if (svgTransform == null)
                svgObject.transform.SetParent(image.transform, false);

            RectTransform svgRect = svgObject.GetComponent<RectTransform>();
            svgRect.anchorMin = Vector2.zero;
            svgRect.anchorMax = Vector2.one;
            svgRect.offsetMin = Vector2.zero;
            svgRect.offsetMax = Vector2.zero;
            SVGImage svgImage = svgObject.GetComponent<SVGImage>();
            svgImage.sprite = sprite;
            svgImage.color = image.color;
            svgImage.preserveAspect = image.preserveAspect;
            svgImage.raycastTarget = false;
            image.sprite = null;
            image.enabled = false;
            return true;
        }

        image.sprite = sprite;
        image.enabled = true;
        return true;
    }

    public static GameObject CreateRoundedImageMask(
        Transform parent,
        string objectName,
        string resourcePath,
        Vector2 position,
        Vector2 size)
    {
        GameObject maskObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Mask));
        maskObject.transform.SetParent(parent, false);
        RectTransform maskRect = maskObject.GetComponent<RectTransform>();
        maskRect.anchorMin = new Vector2(0.5f, 0.5f);
        maskRect.anchorMax = new Vector2(0.5f, 0.5f);
        maskRect.anchoredPosition = position;
        maskRect.sizeDelta = size;

        Image maskImage = maskObject.GetComponent<Image>();
        maskImage.sprite = RoundedSprite;
        maskImage.type = Image.Type.Sliced;
        maskImage.raycastTarget = false;
        maskObject.GetComponent<Mask>().showMaskGraphic = false;

        GameObject artworkObject = new GameObject(
            "Artwork",
            typeof(RectTransform),
            typeof(Image));
        artworkObject.transform.SetParent(maskObject.transform, false);
        RectTransform artworkRect = artworkObject.GetComponent<RectTransform>();
        artworkRect.anchorMin = Vector2.zero;
        artworkRect.anchorMax = Vector2.one;
        artworkRect.offsetMin = Vector2.zero;
        artworkRect.offsetMax = Vector2.zero;

        Image artworkImage = artworkObject.GetComponent<Image>();
        SetResourceSprite(artworkImage, resourcePath);
        artworkImage.preserveAspect = true;
        artworkImage.raycastTarget = false;
        return maskObject;
    }

    public static void StyleVisibleModalPanel(Image image)
    {
        if (image == null)
            return;

        image.sprite = RoundedSprite;
        image.type = Image.Type.Sliced;
        image.preserveAspect = false;
        image.color = FigmaCream;
        image.raycastTarget = true;
        SetOutline(image.gameObject, FigmaInk, new Vector2(3f, -3f));
        SetShadow(image.gameObject, new Vector2(0f, -12f));
    }

    public static Text CreateIconFallback(
        Transform parent,
        string objectName,
        string resourcePath,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        string glyph = GetIconFallbackGlyph(resourcePath);
        Text icon = CreateText(parent, objectName, glyph, position, size, fontSize, FigmaInk);
        Font font = FontWithCharacter(glyph[0]);
        if (font != null && !font.HasCharacter(glyph[0]))
        {
            glyph = GetAsciiFallbackGlyph(resourcePath);
            font = FontWithCharacter(glyph[0]);
            icon.text = glyph;
        }
        icon.font = font;
        icon.fontStyle = FontStyle.Bold;
        return icon;
    }

    public static GameObject CreateTutorialControlsIllustration(Transform parent, float scale)
    {
        GameObject illustration = new GameObject("KeyboardControlsIllustration", typeof(RectTransform));
        illustration.transform.SetParent(parent, false);
        RectTransform illustrationRect = illustration.GetComponent<RectTransform>();
        illustrationRect.anchorMin = new Vector2(0.5f, 0.5f);
        illustrationRect.anchorMax = new Vector2(0.5f, 0.5f);
        illustrationRect.pivot = new Vector2(0.5f, 0.5f);
        illustrationRect.anchoredPosition = new Vector2(0f, 27f * scale);

        string[] labels = { "W", "A", "S", "D", "↑", "←", "↓", "→" };
        Vector2[] positions =
        {
            new Vector2(-105f, 42f),
            new Vector2(-153f, -6f),
            new Vector2(-105f, -6f),
            new Vector2(-57f, -6f),
            new Vector2(133f, 42f),
            new Vector2(85f, -6f),
            new Vector2(133f, -6f),
            new Vector2(181f, -6f)
        };

        for (int i = 0; i < labels.Length; i++)
        {
            GameObject key = new GameObject("Key_" + labels[i], typeof(RectTransform), typeof(Image));
            key.transform.SetParent(illustration.transform, false);
            RectTransform keyRect = key.GetComponent<RectTransform>();
            keyRect.anchorMin = new Vector2(0.5f, 0.5f);
            keyRect.anchorMax = new Vector2(0.5f, 0.5f);
            keyRect.pivot = new Vector2(0.5f, 0.5f);
            keyRect.anchoredPosition = positions[i] * scale;
            keyRect.sizeDelta = new Vector2(46f, 44f) * scale;

            Image keyImage = key.GetComponent<Image>();
            keyImage.sprite = RoundedSprite;
            keyImage.type = Image.Type.Sliced;
            keyImage.color = FigmaCream;
            keyImage.raycastTarget = false;
            SetOutline(key, FigmaInk, new Vector2(1.5f, -1.5f) * scale);
            SetShadow(key, new Vector2(0f, -2f) * scale);

            Text keyLabel = CreateText(
                key.transform,
                "Label",
                labels[i],
                Vector2.zero,
                keyRect.sizeDelta,
                Mathf.RoundToInt(22f * scale),
                FigmaInk);
            keyLabel.font = FontWithCharacter(labels[i][0]);
            keyLabel.fontStyle = FontStyle.Bold;
        }

        return illustration;
    }

    private static string GetIconFallbackGlyph(string resourcePath)
    {
        if (resourcePath.EndsWith("CloseIcon"))
            return "×";
        if (resourcePath.EndsWith("PausePlayIcon"))
            return "▶";
        if (resourcePath.EndsWith("PauseSettingsIcon") || resourcePath.EndsWith("HudSettingsIcon"))
            return "⚙";
        if (resourcePath.EndsWith("PauseHomeIcon"))
            return "⌂";
        if (resourcePath.EndsWith("TutorialBackIcon") || resourcePath.EndsWith("BackIcon"))
            return "‹";
        if (resourcePath.EndsWith("TutorialNextIcon"))
            return "›";
        if (resourcePath.EndsWith("HudTrashIcon"))
            return "▤";
        if (resourcePath.EndsWith("HudRouteIcon"))
            return "↗";
        if (resourcePath.EndsWith("HudClockIcon"))
            return "◷";
        if (resourcePath.EndsWith("HudPauseIcon"))
            return "Ⅱ";
        if (resourcePath.EndsWith("VolumeIcon"))
            return "◖";
        if (resourcePath.EndsWith("MusicIcon"))
            return "♪";
        if (resourcePath.EndsWith("SparkIcon"))
            return "✦";
        if (resourcePath.EndsWith("TutorialPlaceholderIcon"))
            return "⌨";

        return "•";
    }

    private static string GetAsciiFallbackGlyph(string resourcePath)
    {
        if (resourcePath.EndsWith("PausePlayIcon"))
            return ">";
        if (resourcePath.EndsWith("PauseSettingsIcon") || resourcePath.EndsWith("HudSettingsIcon"))
            return "S";
        if (resourcePath.EndsWith("PauseHomeIcon"))
            return "H";
        if (resourcePath.EndsWith("TutorialBackIcon") || resourcePath.EndsWith("BackIcon"))
            return "<";
        if (resourcePath.EndsWith("TutorialNextIcon"))
            return ">";
        if (resourcePath.EndsWith("HudTrashIcon"))
            return "T";
        if (resourcePath.EndsWith("HudRouteIcon"))
            return "R";
        if (resourcePath.EndsWith("HudClockIcon"))
            return "T";
        if (resourcePath.EndsWith("HudPauseIcon"))
            return "||";
        if (resourcePath.EndsWith("VolumeIcon"))
            return "V";
        if (resourcePath.EndsWith("MusicIcon"))
            return "M";
        if (resourcePath.EndsWith("SparkIcon"))
            return "*";
        if (resourcePath.EndsWith("TutorialPlaceholderIcon"))
            return "K";

        return "X";
    }

    public static void StyleFigmaPanel(Image image, string resourcePath)
    {
        if (image == null)
            return;

        Sprite panel = LoadResourceSprite(resourcePath);
        if (panel == null)
        {
            image.sprite = RoundedSprite;
            image.type = Image.Type.Sliced;
            image.preserveAspect = false;
            image.color = FigmaCream;
            image.raycastTarget = true;
            SetOutline(image.gameObject, FigmaInk, new Vector2(3f, -3f));
            SetShadow(image.gameObject, new Vector2(0f, -12f));
            return;
        }

        if (panel.texture == null)
        {
            StyleVisibleModalPanel(image);

            GameObject artworkObject = new GameObject(
                "SVGPanelArtwork",
                typeof(RectTransform),
                typeof(SVGImage));
            artworkObject.transform.SetParent(image.transform, false);
            RectTransform artworkRect = artworkObject.GetComponent<RectTransform>();
            artworkRect.anchorMin = Vector2.zero;
            artworkRect.anchorMax = Vector2.one;
            artworkRect.offsetMin = Vector2.zero;
            artworkRect.offsetMax = Vector2.zero;
            SVGImage artwork = artworkObject.GetComponent<SVGImage>();
            artwork.sprite = panel;
            artwork.preserveAspect = false;
            artwork.raycastTarget = false;
            return;
        }

        image.sprite = panel;
        image.type = Image.Type.Simple;
        image.preserveAspect = false;
        image.color = Color.white;
        image.raycastTarget = true;
        SetShadow(image.gameObject, new Vector2(0f, -12f));
    }

    public static void ApplyTextFit(Text text)
    {
        if (text == null)
            return;

        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = Mathf.Max(10, Mathf.RoundToInt(text.fontSize * 0.72f));
        text.resizeTextMaxSize = Mathf.Max(text.resizeTextMinSize, text.fontSize);
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
    }

    public static void StyleLevelButton(
        Button button,
        int levelID,
        int positionInPage,
        bool isCompleted,
        bool isReady,
        int stars)
    {
        if (button == null)
            return;

        int column = positionInPage % 5;
        int row = positionInPage / 5;
        SetRect(
            button.GetComponent<RectTransform>(),
            new Vector2((column - 2) * 198.6f, 76.5f - row * 110f) * LevelSelectScale,
            new Vector2(185.6f, 97f) * LevelSelectScale);

        Image background = button.GetComponent<Image>();
        if (background == null)
        {
            Debug.LogWarning("FigmaUITheme: A level button is missing its background image.", button);
            return;
        }

        bool showReady = isReady;
        bool showCompleted = isCompleted && !showReady;
        string cardSprite = showCompleted
            ? "UI/FigmaLevelSelect/FigmaLevelButtonTrim"
            : showReady
                ? "UI/FigmaLevelSelect/FigmaLevelButtonReady"
                : "UI/FigmaLevelSelect/FigmaLevelButtonLocked";
        SetResourceSprite(background, cardSprite);
        if (!background.enabled)
        {
            background.sprite = RoundedSprite;
            background.type = Image.Type.Sliced;
            background.color = showReady
                ? FigmaGreen
                : showCompleted ? FigmaCream : FigmaMuted;
            background.enabled = true;
        }
        background.type = Image.Type.Simple;
        background.color = Color.white;
        background.preserveAspect = false;
        background.raycastTarget = true;

        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color32(255, 250, 235, 255);
        colors.pressedColor = new Color32(239, 220, 187, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = Color.white;
        button.colors = colors;

        DisableCardEffects(button.gameObject);

        Text[] labels = button.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            if (labels[i].name != "FigmaLevelTitle" && labels[i].name != "FigmaLevelStatus")
                labels[i].enabled = false;
        }

        Text title = CreateOrUpdateLevelText(
            button.transform,
            "FigmaLevelTitle",
            "Level " + levelID,
            new Vector2(0f, 14f) * LevelSelectScale,
            new Vector2(160f, 36f) * LevelSelectScale,
            24,
            Ink);
        ApplyFont(title, LilitaOneFont);
        title.fontStyle = FontStyle.Normal;

        for (int star = 0; star < 3; star++)
        {
            Transform oldGlyph = button.transform.Find("FigmaLevelStarGlyph" + (star + 1));
            if (oldGlyph != null)
                oldGlyph.gameObject.SetActive(false);

            SetLevelSelectIcon(
                button.transform,
                "FigmaLevelStar" + (star + 1),
                "UI/FigmaLevelSelect/FigmaLevelStar",
                new Vector2(-24f + star * 24f, -20f) * LevelSelectScale,
                new Vector2(30f, 30f) * LevelSelectScale,
                showCompleted || showReady && stars > 0,
                star < stars ? Color.white : new Color32(190, 174, 151, 255));
        }

        bool showStatus = !showCompleted;
        SetLevelSelectIcon(
            button.transform,
            "FigmaLevelStatusIcon",
            showReady
                ? "UI/FigmaLevelSelect/FigmaLevelPlay"
                : "UI/FigmaLevelSelect/FigmaLevelLock",
            showReady ? new Vector2(-27f, -17f) : new Vector2(-30f, -17f),
            showReady ? new Vector2(19f, 19f) : new Vector2(20f, 20f),
            showStatus,
            Color.white);

        Text status = CreateOrUpdateLevelText(
            button.transform,
            "FigmaLevelStatus",
            showReady ? "Ready" : "Locked",
            showReady ? new Vector2(12f, -17f) : new Vector2(10f, -17f),
            showReady ? new Vector2(72f, 26f) : new Vector2(74f, 26f),
            19,
            Ink);
        status.gameObject.SetActive(showStatus);
        ApplyFont(status, LilitaOneFont);
        status.fontStyle = FontStyle.Normal;

        for (int star = 0; star < 3; star++)
        {
            Transform starGlyph = button.transform.Find("FigmaLevelStar" + (star + 1));
            if (starGlyph != null)
                starGlyph.SetAsLastSibling();
        }
    }

    public static void StyleMenu(
        GameObject mainMenu,
        GameObject levelSelect,
        Button[] levelButtons,
        Text pageIndicator)
    {
        StyleScreenBackground(mainMenu, Color.white);
        StyleLevelSelectBackground(levelSelect);

        StyleBacking(mainMenu, new Vector2(760f, 360f), new Vector2(0f, -290f));
        StyleLevelSelectBacking(levelSelect);

        if (mainMenu != null)
        {
            Sprite logoSprite = LoadMainMenuLogo();
            Transform logoTransform = logoSprite != null
                ? CreateMainMenuLogo(mainMenu, logoSprite)
                : null;
            Text[] labels = mainMenu.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                ApplyFont(labels[i]);
                string text = labels[i].text;
                if (text.IndexOf("ROOMBA RAMPAGE", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (logoTransform != null)
                    {
                        logoTransform.SetSiblingIndex(labels[i].transform.GetSiblingIndex());
                        labels[i].gameObject.SetActive(false);
                        continue;
                    }

                    labels[i].fontSize = 68;
                    labels[i].fontStyle = FontStyle.Bold;
                    labels[i].color = Ink;
                }
                else if (text.IndexOf("TINY CLEANING", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    labels[i].text = "A tiny cleaning adventure";
                    labels[i].fontSize = 30;
                    labels[i].fontStyle = FontStyle.Bold;
                    labels[i].color = Ink;
                    SetRect(labels[i].rectTransform, new Vector2(0f, -158f), new Vector2(700f, 42f));
                }
                else if (text.IndexOf("Collect every piece of trash", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    labels[i].gameObject.SetActive(false);
                }
            }

            Button[] buttons = mainMenu.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                Text label = GetButtonLabel(buttons[i]);
                string buttonText = label != null ? label.text : buttons[i].gameObject.name;
                bool primary = buttonText.Equals("PLAY", System.StringComparison.OrdinalIgnoreCase);
                bool selectLevel = buttonText.IndexOf("SELECT LEVEL", System.StringComparison.OrdinalIgnoreCase) >= 0;
                Color buttonFill = primary
                    ? Orange
                    : selectLevel
                        ? Gold
                        : buttonText.IndexOf("SHOP", System.StringComparison.OrdinalIgnoreCase) >= 0
                            ? Turquoise
                            : buttonText.IndexOf("TUTORIAL", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                              buttonText.IndexOf("HOW TO", System.StringComparison.OrdinalIgnoreCase) >= 0
                                ? Coral
                                : Cream;
                StyleButton(buttons[i], buttonFill, Ink);
                if (primary)
                {
                    if (label != null)
                        label.text = "Play";
                    SetRect(buttons[i].GetComponent<RectTransform>(), new Vector2(0f, -235f), new Vector2(560f, 82f));
                    if (label != null)
                    {
                        SetRect(label.rectTransform, new Vector2(15f, 0f), new Vector2(460f, 82f));
                        label.fontSize = 32;
                    }
                    AddMenuButtonIcon(buttons[i], "Play", new Vector2(-32f, 0f), new Vector2(20f, 20f));
                }
                else if (selectLevel)
                {
                    if (label != null)
                        label.text = "Select level";
                    SetRect(buttons[i].GetComponent<RectTransform>(), new Vector2(0f, -322f), new Vector2(560f, 68f));
                    if (label != null)
                    {
                        SetRect(label.rectTransform, new Vector2(17f, 0f), new Vector2(460f, 68f));
                        label.fontSize = 28;
                    }
                    AddMenuButtonIcon(buttons[i], "Level", new Vector2(-61f, 0f), new Vector2(20f, 20f));
                }
            }
        }

        if (levelSelect != null)
        {
            CreateLevelSelectEyebrow(levelSelect.transform);
            Text[] labels = levelSelect.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                if (IsLevelButton(labels[i].GetComponentInParent<Button>(), levelButtons))
                    continue;

                ApplyFont(labels[i]);
                if (labels[i].name == "LevelSelectEyebrow")
                {
                    labels[i].text = "LEVEL SELECT";
                    ApplyFont(labels[i], NunitoFont);
                    labels[i].fontSize = 16;
                    labels[i].fontStyle = FontStyle.Bold;
                    labels[i].color = Muted;
                    labels[i].alignment = TextAnchor.MiddleCenter;
                    SetRect(labels[i].rectTransform,
                        new Vector2(0f, 264f) * LevelSelectScale,
                        new Vector2(250f, 20f) * LevelSelectScale);
                }
                else if (labels[i].name == "CHOOSE A LEVEL")
                {
                    labels[i].text = "Choose a level";
                    ApplyFont(labels[i], LilitaOneFont);
                    labels[i].fontSize = 56;
                    labels[i].fontStyle = FontStyle.Normal;
                    labels[i].color = new Color32(255, 216, 139, 255);
                    labels[i].alignment = TextAnchor.MiddleCenter;
                    SetRect(labels[i].rectTransform,
                        new Vector2(0f, 215.5f) * LevelSelectScale,
                        new Vector2(334f, 63f) * LevelSelectScale);
                    SetOutline(labels[i].gameObject, Ink, new Vector2(2.2f, -2.2f) * LevelSelectScale);
                    SetShadow(labels[i].gameObject, new Vector2(1.5f, -2.5f) * LevelSelectScale);
                }
                else if (labels[i].name == "Complete a level to unlock the next one")
                {
                    labels[i].text = "Complete a level to unlock the next one.";
                    ApplyFont(labels[i], NunitoFont);
                    labels[i].fontSize = 20;
                    labels[i].fontStyle = FontStyle.Bold;
                    labels[i].color = Muted;
                    labels[i].alignment = TextAnchor.MiddleCenter;
                    SetRect(labels[i].rectTransform,
                        new Vector2(0f, 163.5f) * LevelSelectScale,
                        new Vector2(430f, 27f) * LevelSelectScale);
                }
            }

            Button[] buttons = levelSelect.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (IsLevelButton(buttons[i], levelButtons))
                    continue;

                string buttonName = buttons[i].gameObject.name;
                if (buttonName == "BACK")
                {
                    StyleButton(buttons[i], Cream, Ink);
                    Text label = GetButtonLabel(buttons[i]);
                    if (label != null)
                    {
                        label.text = "Back";
                        ApplyFont(label, NunitoFont);
                        label.fontSize = 20;
                        label.fontStyle = FontStyle.Bold;
                        label.color = Ink;
                        label.alignment = TextAnchor.MiddleCenter;
                        SetRect(label.rectTransform,
                            new Vector2(18f, 0f) * LevelSelectScale,
                            new Vector2(58f, 32f) * LevelSelectScale);
                    }

                    SetRect(
                        buttons[i].GetComponent<RectTransform>(),
                        new Vector2(-418f, -248f) * LevelSelectScale,
                        new Vector2(145f, 64f) * LevelSelectScale);
                    Transform oldArrow = buttons[i].transform.Find("FigmaLevelBackArrow");
                    if (oldArrow != null)
                        oldArrow.gameObject.SetActive(false);
                    SetLevelSelectArrowGlyph(
                        buttons[i].transform,
                        "FigmaLevelBackArrowGlyph",
                        "\u2039",
                        new Vector2(-31f, 0f) * LevelSelectScale,
                        new Vector2(30f, 42f) * LevelSelectScale,
                        30);
                }
                else if (buttonName == "PreviousPage" || buttonName == "PREVIOUS")
                {
                    StyleNavigationArrowButton(
                        buttons[i],
                        "\u2039",
                        new Vector2(302f, -247f) * LevelSelectScale);
                }
                else if (buttonName == "NextPage" || buttonName == "NEXT")
                {
                    StyleNavigationArrowButton(
                        buttons[i],
                        "\u203A",
                        new Vector2(467f, -247f) * LevelSelectScale);
                }
            }
        }

        if (pageIndicator != null)
        {
            ApplyFont(pageIndicator, NunitoFont);
            pageIndicator.color = Muted;
            pageIndicator.fontSize = 22;
            pageIndicator.fontStyle = FontStyle.Bold;
            pageIndicator.alignment = TextAnchor.MiddleCenter;
            SetRect(pageIndicator.rectTransform,
                new Vector2(386f, -247f) * LevelSelectScale,
                new Vector2(110f, 30f) * LevelSelectScale);
        }

        ApplyTextFitToTree(mainMenu);
        ApplyTextFitToTree(levelSelect);
    }

    private static Sprite LoadMainMenuLogo()
    {
        if (mainMenuLogoSprite != null)
            return mainMenuLogoSprite;

        const string resourcePath = "UI/Figma_RoombaLogo";
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogWarning("FigmaUITheme: Could not load the main-menu logo from Resources/" + resourcePath + ".");
            return null;
        }

        // The Figma export has transparent margins; use the artwork bounds in normalized canvas coordinates.
        const float canvasWidth = 3200f;
        const float canvasHeight = 1592f;
        const float artworkX = 877f;
        const float artworkYFromTop = 135f;
        const float artworkWidth = 1439f;
        const float artworkHeight = 891f;
        Rect artworkRect = new Rect(
            texture.width * (artworkX / canvasWidth),
            texture.height * (1f - (artworkYFromTop + artworkHeight) / canvasHeight),
            texture.width * (artworkWidth / canvasWidth),
            texture.height * (artworkHeight / canvasHeight));
        mainMenuLogoSprite = Sprite.Create(
            texture,
            artworkRect,
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
        mainMenuLogoSprite.name = "Figma Roomba Logo";
        return mainMenuLogoSprite;
    }

    private static Transform CreateMainMenuLogo(GameObject mainMenu, Sprite sprite)
    {
        Transform logoTransform = mainMenu.transform.Find("FigmaMenuLogo");
        if (logoTransform == null)
        {
            GameObject logoObject = new GameObject(
                "FigmaMenuLogo",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            logoObject.transform.SetParent(mainMenu.transform, false);
            logoTransform = logoObject.transform;
        }

        RectTransform rect = logoTransform.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 205f);
        rect.sizeDelta = new Vector2(850f, 510f);

        Image image = logoTransform.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return logoTransform;
    }

    public static void StyleResultPanels(GameObject winPanel, GameObject losePanel)
    {
        StyleResultPanel(winPanel, true);
        StyleResultPanel(losePanel, false);
    }

    public static void UpdateResultContent(GameObject panel, bool won, int levelNumber, GameManager gameManager)
    {
        if (panel == null)
            return;
        if (gameManager == null)
        {
            Debug.LogWarning("FigmaUITheme: Game result data is unavailable.", panel);
            return;
        }

        Transform card = panel.transform.Find("ResultCard");
        if (card == null)
        {
            Debug.LogWarning("FigmaUITheme: A result panel is missing its ResultCard.", panel);
            return;
        }

        Text levelLabel = card.Find("ResultLevel/ResultLevelLabel")?.GetComponent<Text>();
        Text eyebrow = card.Find("ResultEyebrow")?.GetComponent<Text>();
        Text headline = card.Find("ResultHeadline")?.GetComponent<Text>();
        Text description = card.Find("ResultDescription")?.GetComponent<Text>();
        if (levelLabel == null || headline == null || description == null || eyebrow == null)
        {
            Debug.LogWarning("FigmaUITheme: The result panel content could not be found.", panel);
            return;
        }

        levelLabel.text = "LEVEL " + Mathf.Max(1, levelNumber).ToString("00");
        eyebrow.text = won ? "CLEAN-UP COMPLETE" : "CLEAN-UP INCOMPLETE";
        headline.text = won ? "Room cleaned!" : "Try again?";
        description.text = won
            ? "Nice work! You collected all the trash."
            : "A little mess is left. Give it another go!";
        ApplyFont(levelLabel, NunitoFont);
        ApplyFont(eyebrow, NunitoFont);
        ApplyFont(headline, LilitaOneFont);
        ApplyFont(description, NunitoFont);
        headline.fontStyle = FontStyle.Normal;
        ApplyTextFit(levelLabel);
        ApplyTextFit(eyebrow);
        ApplyTextFit(headline);
        ApplyTextFit(description);

        if (won)
        {
            bool[] awardedStars =
            {
                gameManager.TimeStarEarned,
                gameManager.PickupStarEarned,
                gameManager.DirectionStarEarned
            };
            for (int i = 0; i < 3; i++)
            {
                Transform star = card.Find("ResultStars/Star" + (i + 1));
                Image starImage = star != null ? star.GetComponent<Image>() : null;
                if (starImage == null)
                {
                    Debug.LogWarning("FigmaUITheme: A result star image is missing.", panel);
                    continue;
                }

                starImage.color = awardedStars[i]
                    ? Color.white
                    : new Color(0.65f, 0.62f, 0.58f, 0.58f);
            }

            UpdateResultStarObjectives(card, gameManager);
        }
    }

    public static Sprite RoundedSprite
    {
        get
        {
            if (roundedSprite != null)
                return roundedSprite;

            roundedSprite = CreateSlicedSprite("Figma Paper UI", false);
            return roundedSprite;
        }
    }

    private static Sprite ButtonSprite
    {
        get
        {
            if (buttonSprite == null)
                buttonSprite = CreateSlicedSprite("Figma Gradient Button", true);
            return buttonSprite;
        }
    }

    private static Sprite CreateSlicedSprite(string spriteName, bool gradient)
    {
        const int textureSize = 256;
        const float cornerRadius = 18f;
        Vector2 center = new Vector2(textureSize * 0.5f, textureSize * 0.5f);
        Vector2 halfSize = new Vector2(textureSize * 0.5f, textureSize * 0.5f);
        Vector2 inset = Vector2.one * cornerRadius;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.name = spriteName;
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                Vector2 point = new Vector2(x + 0.5f, y + 0.5f);
                Vector2 q = new Vector2(
                    Mathf.Abs(point.x - center.x),
                    Mathf.Abs(point.y - center.y)) - (halfSize - inset);
                float outsideDistance = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude;
                float insideDistance = Mathf.Min(Mathf.Max(q.x, q.y), 0f);
                float signedDistance = outsideDistance + insideDistance - cornerRadius;
                float alpha = Mathf.Clamp01(0.5f - signedDistance);
                float shade = gradient ? Mathf.Lerp(0.88f, 1f, y / (float)(textureSize - 1)) : 1f;
                float value = shade;
                texture.SetPixel(x, y, new Color(value, value, value, alpha));
            }
        }

        texture.Apply(false, true);
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(cornerRadius, cornerRadius, cornerRadius, cornerRadius));
        sprite.name = spriteName;
        return sprite;
    }

    public static void StyleButton(Button button, Color fill, Color textColor)
    {
        if (button == null)
            return;

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = ButtonSprite;
            image.type = Image.Type.Sliced;
            image.color = fill;
        }

        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = fill;
        colors.highlightedColor = Color.Lerp(fill, Color.white, 0.16f);
        colors.pressedColor = Color.Lerp(fill, Ink, 0.14f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(fill.r, fill.g, fill.b, 0.62f);
        button.colors = colors;

        Text[] labels = button.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            ApplyFont(labels[i]);
            labels[i].color = textColor;
            labels[i].fontStyle = FontStyle.Bold;
        }

        SetOutline(button.gameObject, Line, new Vector2(2f, -2f));
        SetShadow(button.gameObject, new Vector2(0f, -4f));
    }

    public static void AddMenuButtonIcon(Button button, string iconName, Vector2 position, Vector2 size)
    {
        if (button == null)
            return;

        Sprite sprite = LoadMenuIcon(iconName);
        if (sprite == null)
            return;

        string objectName = "FigmaIcon_" + iconName;
        Transform existing = button.transform.Find(objectName);
        if (existing != null)
            return;

        GameObject iconObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(button.transform, false);
        SetRect(iconObject.GetComponent<RectTransform>(), position, size);
        Image icon = iconObject.GetComponent<Image>();
        icon.sprite = sprite;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
    }

    private static Sprite LoadMenuIcon(string iconName)
    {
        string resourcePath = "UI/Figma_MenuIcon_" + iconName;
        Sprite cachedSprite;
        if (iconName == "Play")
        {
            if (playIconSprite != null)
                return playIconSprite;
            cachedSprite = null;
        }
        else if (iconName == "Level")
        {
            if (levelIconSprite != null)
                return levelIconSprite;
            cachedSprite = null;
        }
        else if (iconName == "Shop")
        {
            if (shopIconSprite != null)
                return shopIconSprite;
            cachedSprite = null;
        }
        else if (iconName == "Tutorial")
        {
            if (tutorialIconSprite != null)
                return tutorialIconSprite;
            cachedSprite = null;
        }
        else
        {
            Debug.LogWarning("FigmaUITheme: Unknown main-menu icon '" + iconName + "'.");
            return null;
        }

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogWarning("FigmaUITheme: Could not load the menu icon at Resources/" + resourcePath + ".");
            return null;
        }

        cachedSprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
        cachedSprite.name = "Figma " + iconName + " Icon";

        if (iconName == "Play")
            playIconSprite = cachedSprite;
        else if (iconName == "Level")
            levelIconSprite = cachedSprite;
        else if (iconName == "Shop")
            shopIconSprite = cachedSprite;
        else
            tutorialIconSprite = cachedSprite;

        return cachedSprite;
    }

    public static void StyleCard(Image image)
    {
        if (image == null)
            return;

        image.sprite = RoundedSprite;
        image.type = Image.Type.Sliced;
        image.color = Cream;
        SetOutline(image.gameObject, Line, new Vector2(2f, -2f));
        SetShadow(image.gameObject, new Vector2(4f, -5f));
    }

    private static void StyleScreenBackground(GameObject root, Color tint)
    {
        if (root == null)
            return;

        Image image = root.GetComponent<Image>();
        if (image != null)
            image.color = tint;
    }

    private static void StyleLevelSelectBackground(GameObject root)
    {
        if (root == null)
            return;

        Image background = root.GetComponent<Image>();
        if (background == null)
        {
            Debug.LogWarning("FigmaUITheme: The level-select root is missing its background image.", root);
            return;
        }

        SetResourceSprite(background, "UI/FigmaLevelSelect/FigmaKitchenArtwork");
        background.type = Image.Type.Simple;
        background.color = Color.white;
        background.preserveAspect = false;
        background.raycastTarget = false;

        Image dim = GetOrCreateImage(root.transform, "FigmaLevelSelectDim");
        dim.sprite = null;
        dim.type = Image.Type.Simple;
        dim.color = new Color32(36, 25, 34, 132);
        dim.raycastTarget = true;

        RectTransform dimRect = dim.rectTransform;
        dimRect.anchorMin = Vector2.zero;
        dimRect.anchorMax = Vector2.one;
        dimRect.pivot = new Vector2(0.5f, 0.5f);
        dimRect.offsetMin = Vector2.zero;
        dimRect.offsetMax = Vector2.zero;
        dim.transform.SetAsFirstSibling();
    }

    private static void StyleLevelSelectBacking(GameObject root)
    {
        if (root == null)
            return;

        Transform backing = root.transform.Find("ContentBacking");
        if (backing == null)
        {
            Debug.LogWarning("FigmaUITheme: The level-select panel is missing ContentBacking.", root);
            return;
        }

        Image image = backing.GetComponent<Image>();
        if (image == null)
        {
            Debug.LogWarning("FigmaUITheme: ContentBacking is missing its image component.", backing);
            return;
        }

        SetResourceSprite(image, "UI/FigmaLevelSelect/FigmaLevelSelectPanel");
        if (!image.enabled)
        {
            image.sprite = RoundedSprite;
            image.type = Image.Type.Sliced;
            image.color = FigmaCream;
            image.enabled = true;
        }
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.preserveAspect = false;
        image.raycastTarget = false;
        DisableCardEffects(backing.gameObject);
        SetRect(
            backing.GetComponent<RectTransform>(),
            Vector2.zero,
            new Vector2(1060f, 628f) * LevelSelectScale);
    }

    private static void StyleNavigationArrowButton(
        Button button,
        string glyph,
        Vector2 position)
    {
        if (button == null)
            return;

        StyleButton(button, Cream, Ink);
        Image background = button.GetComponent<Image>();
        if (background != null)
        {
            background.raycastTarget = true;
        }

        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;
        Text label = GetButtonLabel(button);
        if (label != null)
            label.enabled = false;

        SetRect(
            button.GetComponent<RectTransform>(),
            position,
            new Vector2(52f, 58f) * LevelSelectScale);
        Transform oldArrow = button.transform.Find(
            glyph == "\u2039" ? "FigmaLevelPreviousArrow" : "FigmaLevelNextArrow");
        if (oldArrow != null)
            oldArrow.gameObject.SetActive(false);
        SetLevelSelectArrowGlyph(
            button.transform,
            "FigmaLevelNavigationArrowGlyph",
            glyph,
            Vector2.zero,
            new Vector2(34f, 42f) * LevelSelectScale,
            30);
    }

    private static Text SetLevelSelectArrowGlyph(
        Transform parent,
        string objectName,
        string glyph,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        Text label = CreateOrUpdateLevelText(
            parent,
            objectName,
            glyph,
            position,
            size,
            fontSize,
            Ink);
        ApplyFont(label, FontWithCharacter(glyph[0]));
        label.fontStyle = FontStyle.Bold;
        return label;
    }

    private static void SetLevelSelectIcon(
        Transform parent,
        string objectName,
        string resourcePath,
        Vector2 position,
        Vector2 size,
        bool active,
        Color color)
    {
        Image image = GetOrCreateImage(parent, objectName);
        SetResourceSprite(image, resourcePath);
        image.type = Image.Type.Simple;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
        SetRect(image.rectTransform, position, size);
        image.gameObject.SetActive(active);
    }

    private static Image GetOrCreateImage(Transform parent, string objectName)
    {
        Transform existing = parent.Find(objectName);
        GameObject imageObject = existing != null
            ? existing.gameObject
            : new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        if (existing == null)
            imageObject.transform.SetParent(parent, false);

        return imageObject.GetComponent<Image>();
    }

    private static Text CreateOrUpdateLevelText(
        Transform parent,
        string objectName,
        string content,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        Text text = parent.Find(objectName) != null
            ? parent.Find(objectName).GetComponent<Text>()
            : null;
        if (text == null)
            text = CreateText(parent, objectName, content, position, size, fontSize, color);

        text.text = content;
        ApplyFont(text, NunitoFont);
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        SetRect(text.rectTransform, position, size);
        ApplyTextFit(text);
        return text;
    }

    private static bool IsLevelButton(Button candidate, Button[] levelButtons)
    {
        if (candidate == null || levelButtons == null)
            return false;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] == candidate)
                return true;
        }

        return false;
    }

    private static void DisableCardEffects(GameObject target)
    {
        if (target == null)
            return;

        Outline outline = target.GetComponent<Outline>();
        if (outline != null)
            outline.enabled = false;

        Shadow shadow = target.GetComponent<Shadow>();
        if (shadow != null)
            shadow.enabled = false;
    }

    private static void StyleBacking(GameObject root, Vector2 size, Vector2 position)
    {
        if (root == null)
            return;

        Transform backing = root.transform.Find("ContentBacking");
        if (backing == null)
            return;

        Image image = backing.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = RoundedSprite;
            image.type = Image.Type.Sliced;
            image.color = Cream;
        }
        SetOutline(backing.gameObject, Line, new Vector2(2f, -2f));
        SetShadow(backing.gameObject, new Vector2(4f, -5f));

        RectTransform rect = backing.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }
    }

    private static void StyleResultPanel(GameObject panel, bool won)
    {
        if (panel == null)
            return;

        Image overlay = panel.GetComponent<Image>();
        if (overlay != null)
        {
            overlay.sprite = null;
            overlay.type = Image.Type.Simple;
            overlay.color = Color.clear;
            overlay.preserveAspect = false;
            overlay.raycastTarget = false;
        }

        Transform dim = panel.transform.Find("FigmaResultDim");
        if (dim == null)
        {
            GameObject dimObject = new GameObject(
                "FigmaResultDim",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            dimObject.transform.SetParent(panel.transform, false);
            dim = dimObject.transform;
        }

        RectTransform dimRect = dim.GetComponent<RectTransform>();
        dimRect.anchorMin = Vector2.zero;
        dimRect.anchorMax = Vector2.one;
        dimRect.offsetMin = Vector2.zero;
        dimRect.offsetMax = Vector2.zero;
        dim.SetAsFirstSibling();
        Image dimImage = dim.GetComponent<Image>();
        dimImage.color = new Color(Ink.r, Ink.g, Ink.b, 0.4f);
        dimImage.raycastTarget = true;

        Transform card = panel.transform.Find("ResultCard");
        if (card == null)
        {
            Debug.LogWarning("FigmaUITheme: A result panel is missing its ResultCard.", panel);
            return;
        }

        Image cardImage = card.GetComponent<Image>();
        SetResourceSprite(
            cardImage,
            won ? "UI/FigmaResults/VictoryFrame_Alpha" : "UI/FigmaResults/TryAgainFrame_Alpha");
        if (!cardImage.enabled)
        {
            cardImage.sprite = RoundedSprite;
            cardImage.type = Image.Type.Sliced;
            cardImage.color = FigmaCream;
            cardImage.enabled = true;
        }
        cardImage.type = Image.Type.Simple;
        cardImage.color = Color.white;
        cardImage.preserveAspect = true;
        cardImage.raycastTarget = false;
        RectTransform cardRect = card.GetComponent<RectTransform>();
        SetRect(cardRect, new Vector2(-8f, 0f), new Vector2(692f * CanvasScale, 583f * CanvasScale));
        Outline cardOutline = card.GetComponent<Outline>();
        if (cardOutline != null)
            cardOutline.enabled = false;
        Shadow cardShadow = GetOrAddShadow(card.gameObject);
        if (!(cardShadow is Outline))
            cardShadow.enabled = false;

        Text headline = card.Find("ResultHeadline") != null
            ? card.Find("ResultHeadline").GetComponent<Text>()
            : null;
        Text[] labels = card.GetComponentsInChildren<Text>(true);
        for (int i = 0; headline == null && i < labels.Length; i++)
        {
            if (labels[i].text.IndexOf("LEVEL COMPLETE", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                labels[i].text.IndexOf("GAME OVER", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                labels[i].text.IndexOf("YOU WIN", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                labels[i].text.IndexOf("YOU LOSE", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                headline = labels[i];
            }
        }

        if (headline != null)
        {
            headline.gameObject.name = "ResultHeadline";
            ApplyFont(headline, LilitaOneFont);
            headline.color = new Color32(255, 232, 163, 255);
            headline.fontSize = Mathf.RoundToInt(44f * CanvasScale);
            headline.fontStyle = FontStyle.Normal;
            SetRect(headline.rectTransform, new Vector2(0f, -23.5f * CanvasScale), new Vector2(378f * CanvasScale, 68f * CanvasScale));
            SetOutline(headline.gameObject, Ink, new Vector2(2f, -2f) * CanvasScale);
            SetShadow(headline.gameObject, new Vector2(3f, -4f) * CanvasScale);
            ApplyTextFit(headline);
        }
        else
        {
            headline = CreateText(card, "ResultHeadline", string.Empty,
                new Vector2(0f, -23.5f * CanvasScale),
                new Vector2(378f * CanvasScale, 68f * CanvasScale),
                Mathf.RoundToInt(44f * CanvasScale),
                new Color32(255, 232, 163, 255));
            ApplyFont(headline, LilitaOneFont);
            headline.fontStyle = FontStyle.Normal;
            SetOutline(headline.gameObject, Ink, new Vector2(2f, -2f) * CanvasScale);
            SetShadow(headline.gameObject, new Vector2(3f, -4f) * CanvasScale);
        }

        CreateResultLevelBadge(card, won);
        CreateResultStarsTray(card, won);
        CreateResultText(card, "ResultEyebrow",
            won ? "CLEAN-UP COMPLETE" : "CLEAN-UP INCOMPLETE",
            new Vector2(0f, 27.5f * CanvasScale), new Vector2(210f * CanvasScale, 20f * CanvasScale),
            Mathf.RoundToInt(14f * CanvasScale), new Color32(81, 53, 39, 255));
        Text resultDescription = CreateResultText(card, "ResultDescription",
            won ? "Nice work! You collected all the trash." : "A little mess is left. Give it another go!",
            new Vector2(0f, -78f * CanvasScale), new Vector2(402f * CanvasScale, 27f * CanvasScale),
            Mathf.RoundToInt(18f * CanvasScale), new Color32(81, 53, 39, 255));
        resultDescription.gameObject.SetActive(!won);
        resultDescription.fontStyle = FontStyle.Bold;
        if (won)
            CreateResultStarObjectives(card);

        Button[] buttons = panel.GetComponentsInChildren<Button>(true);
        bool hasNextLevelButton = false;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].gameObject.name == "NextLevelButton" && buttons[i].gameObject.activeSelf)
            {
                hasNextLevelButton = true;
                break;
            }
        }
        bool stackedWinButtons = won && hasNextLevelButton;

        for (int i = 0; i < buttons.Length; i++)
        {
            string buttonName = buttons[i].gameObject.name;
            if (won && buttonName == "RetryButton")
            {
                buttons[i].gameObject.SetActive(false);
                continue;
            }
            if (!won && buttonName == "NextLevelButton")
            {
                buttons[i].gameObject.SetActive(false);
                continue;
            }

            bool menuButton = buttonName == "MenuButton";
            Color buttonColor = menuButton ? Cream : won ? PaleGreen : Orange;
            Color buttonTextColor = menuButton ? Ink : new Color32(255, 244, 218, 255);
            StyleButton(buttons[i], buttonColor, buttonTextColor);
            RectTransform buttonRect = buttons[i].GetComponent<RectTransform>();
            float buttonY = stackedWinButtons
                ? menuButton ? -233.5f : -166f
                : menuButton
                    ? -220.5f
                    : won ? -186f : -148f;
            float buttonWidth = stackedWinButtons ? 460f : 510f;
            float buttonHeight = stackedWinButtons ? 46f : menuButton ? 52f : 60f;
            SetRect(buttonRect,
                new Vector2(0f, buttonY * CanvasScale),
                new Vector2(buttonWidth * CanvasScale, buttonHeight * CanvasScale));

            Text buttonLabel = GetButtonLabel(buttons[i]);
            if (buttonLabel != null)
            {
                buttonLabel.text = menuButton ? "Main menu" : won ? "Next level" : "Retry";
                ApplyFont(buttonLabel, NunitoFont);
                buttonLabel.fontSize = Mathf.RoundToInt(
                    (stackedWinButtons ? 19f : 18f) * CanvasScale);
                buttonLabel.fontStyle = FontStyle.Bold;
                buttonLabel.color = buttonTextColor;
                float labelX = stackedWinButtons
                    ? menuButton ? 15f : -12f
                    : buttonName == "NextLevelButton" ? -12f : 12f;
                float labelWidth = stackedWinButtons
                    ? 170f
                    : buttonName == "NextLevelButton" ? 150f :
                        menuButton ? 170f : 110f;
                SetRect(buttonLabel.rectTransform, new Vector2(labelX * CanvasScale, 0f),
                    new Vector2(labelWidth * CanvasScale, 32f * CanvasScale));
                if (!menuButton)
                {
                    SetOutline(buttonLabel.gameObject, Ink, new Vector2(1.5f, -1.5f) * CanvasScale);
                    SetShadow(buttonLabel.gameObject, new Vector2(2f, -2f) * CanvasScale);
                }
                ApplyTextFit(buttonLabel);
            }

            AddResultButtonIcon(
                buttons[i],
                buttonName == "MenuButton"
                    ? "UI/FigmaResults/ResultHomeGlyph"
                    : buttonName == "RetryButton"
                        ? "UI/FigmaResults/RetryGlyph"
                        : "UI/FigmaResults/ResultNextGlyph",
                stackedWinButtons
                        ? menuButton ? -45f : 56f
                    : buttonName == "NextLevelButton" ? 60f : menuButton ? -60f : -35f);
        }
    }

    private static void CreateLevelSelectEyebrow(Transform parent)
    {
        Text eyebrow = parent.Find("LevelSelectEyebrow") != null
            ? parent.Find("LevelSelectEyebrow").GetComponent<Text>()
            : null;
        if (eyebrow == null)
            eyebrow = CreateText(parent, "LevelSelectEyebrow", "LEVEL SELECT",
                new Vector2(0f, 316.8f), new Vector2(300f, 24f), 14, Muted);

        eyebrow.text = "LEVEL SELECT";
        ApplyFont(eyebrow, NunitoFont);
        eyebrow.fontSize = 14;
        eyebrow.fontStyle = FontStyle.Bold;
        eyebrow.color = Muted;
        eyebrow.alignment = TextAnchor.MiddleCenter;
        SetRect(eyebrow.rectTransform, new Vector2(0f, 316.8f), new Vector2(300f, 24f));
        ApplyTextFit(eyebrow);
    }

    private static void CreateResultLevelBadge(Transform parent, bool won)
    {
        Transform existing = parent.Find("ResultLevel");
        GameObject badge = existing != null
            ? existing.gameObject
            : new GameObject("ResultLevel", typeof(RectTransform), typeof(Image));
        if (existing == null)
            badge.transform.SetParent(parent, false);
        SetRect(badge.GetComponent<RectTransform>(),
            new Vector2(0f, 228.5f * CanvasScale), new Vector2(125f * CanvasScale, 40f * CanvasScale));
        Image image = badge.GetComponent<Image>();
        image.sprite = RoundedSprite;
        image.type = Image.Type.Sliced;
        image.color = won ? PaleGreen : Coral;
        image.raycastTarget = false;
        SetOutline(badge, Line, new Vector2(1.5f, -1.5f) * CanvasScale);
        Text label = badge.transform.Find("ResultLevelLabel") != null
            ? badge.transform.Find("ResultLevelLabel").GetComponent<Text>()
            : CreateText(badge.transform, "ResultLevelLabel", "LEVEL 01",
                Vector2.zero, new Vector2(152f * CanvasScale, 38f * CanvasScale),
                Mathf.RoundToInt(18f * CanvasScale), Ink);
        ApplyFont(label, NunitoFont);
        label.fontStyle = FontStyle.Bold;
        label.fontSize = Mathf.RoundToInt(18f * CanvasScale);
        SetRect(label.rectTransform, Vector2.zero, new Vector2(118f * CanvasScale, 38f * CanvasScale));
        ApplyTextFit(label);
    }

    private static void CreateResultStarsTray(Transform parent, bool won)
    {
        Transform existing = parent.Find("ResultStars");
        GameObject tray = existing != null
            ? existing.gameObject
            : new GameObject("ResultStars", typeof(RectTransform), typeof(Image));
        if (existing == null)
            tray.transform.SetParent(parent, false);
        SetRect(tray.GetComponent<RectTransform>(),
            new Vector2(0f, 123f * CanvasScale), new Vector2(606f * CanvasScale, 123f * CanvasScale));
        Image image = tray.GetComponent<Image>();
        SetResourceSprite(
            image,
            won ? "UI/FigmaResults/VictorySparkles" : "UI/FigmaResults/TryAgainSparkles");
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;

        Transform oldLabel = tray.transform.Find("ResultStarsLabel");
        if (oldLabel != null)
            oldLabel.gameObject.SetActive(false);
        Transform oldRetry = tray.transform.Find("RetryIcon");
        if (oldRetry != null)
            oldRetry.gameObject.SetActive(false);

        if (won)
        {
            CreateResultImage(tray.transform, "Star1", "UI/FigmaResults/VictoryStar_Clean",
                new Vector2(-91.5f * CanvasScale, 0f), new Vector2(65f * CanvasScale, 65f * CanvasScale));
            CreateResultImage(tray.transform, "Star2", "UI/FigmaResults/VictoryStar_Clean",
                Vector2.zero, new Vector2(86f * CanvasScale, 86f * CanvasScale));
            CreateResultImage(tray.transform, "Star3", "UI/FigmaResults/VictoryStar_Clean",
                new Vector2(91.5f * CanvasScale, 0f), new Vector2(65f * CanvasScale, 65f * CanvasScale));
        }
        else
        {
            CreateResultImage(tray.transform, "RetryBadge", "UI/FigmaResults/RetryBadge",
                Vector2.zero, new Vector2(83f * CanvasScale, 83f * CanvasScale));
        }
    }

    private static void CreateResultStarObjectives(Transform parent)
    {
        string[] labels = { "ResultStarObjective1", "ResultStarObjective2", "ResultStarObjective3" };
        for (int i = 0; i < labels.Length; i++)
        {
            Text row = CreateResultText(
                parent,
                labels[i],
                string.Empty,
                new Vector2(0f, -(75.5f + i * 20f) * CanvasScale),
                new Vector2(460f * CanvasScale, 22f * CanvasScale),
                Mathf.RoundToInt(18f * CanvasScale),
                Ink);
            row.alignment = TextAnchor.MiddleLeft;
            row.fontStyle = FontStyle.Bold;
            SetShadow(row.gameObject, new Vector2(0.8f, -0.8f) * CanvasScale);
        }
    }

    private static void UpdateResultStarObjectives(Transform card, GameManager gameManager)
    {
        SetResultStarObjective(
            card,
            "ResultStarObjective1",
            "STAR 1",
            gameManager.TimeStarEarned,
            gameManager.HasTimeLimit
                ? "Finish within " + FormatObjectiveTime(gameManager.TimeStarLimitSeconds)
                : "No time limit");
        SetResultStarObjective(
            card,
            "ResultStarObjective2",
            "STAR 2",
            gameManager.PickupStarEarned,
            "Collect at least " + gameManager.PickupStarRequirement +
                (gameManager.PickupStarRequirement == 1 ? " item" : " items"));
        SetResultStarObjective(
            card,
            "ResultStarObjective3",
            "STAR 3",
            gameManager.DirectionStarEarned,
            "Use " + gameManager.DirectionLimit +
                (gameManager.DirectionLimit == 1 ? " direction or fewer" : " directions or fewer"));
    }

    private static void SetResultStarObjective(
        Transform card,
        string objectName,
        string starLabel,
        bool earned,
        string condition)
    {
        Text row = card.Find(objectName)?.GetComponent<Text>();
        if (row == null)
        {
            Debug.LogWarning("FigmaUITheme: A star objective label is missing.", card);
            return;
        }

        string statusColor = earned ? "#2D602B" : "#8A3026";
        row.text = starLabel + "  <color=" + statusColor + ">" +
            (earned ? "EARNED" : "NOT EARNED") + "</color>  " + condition;
    }

    private static string FormatObjectiveTime(float seconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(seconds));
        return (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
    }

    private static Image CreateResultImage(
        Transform parent,
        string objectName,
        string resourcePath,
        Vector2 position,
        Vector2 size)
    {
        Transform existing = parent.Find(objectName);
        GameObject imageObject = existing != null
            ? existing.gameObject
            : new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        if (existing == null)
            imageObject.transform.SetParent(parent, false);

        SetRect(imageObject.GetComponent<RectTransform>(), position, size);
        Image image = imageObject.GetComponent<Image>();
        SetResourceSprite(image, resourcePath);
        image.preserveAspect = true;
        image.color = Color.white;
        image.raycastTarget = false;
        return image;
    }

    private static void AddResultButtonIcon(Button button, string resourcePath, float horizontalPosition)
    {
        Transform existing = button.transform.Find("ResultActionIcon");
        GameObject iconObject = existing != null
            ? existing.gameObject
            : new GameObject("ResultActionIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        if (existing == null)
            iconObject.transform.SetParent(button.transform, false);

        SetRect(iconObject.GetComponent<RectTransform>(),
            new Vector2(horizontalPosition * CanvasScale, 0f),
            new Vector2(22f * CanvasScale, 22f * CanvasScale));
        Image icon = iconObject.GetComponent<Image>();
        SetResourceSprite(icon, resourcePath);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
    }

    private static Text CreateResultText(
        Transform parent,
        string objectName,
        string content,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        Text existing = parent.Find(objectName)?.GetComponent<Text>();
        Text text = existing != null
            ? existing
            : CreateText(parent, objectName, content, position, size, fontSize, color);
        text.text = content;
        ApplyFont(text, NunitoFont);
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.raycastTarget = false;
        SetRect(text.rectTransform, position, size);
        ApplyTextFit(text);
        return text;
    }

    private static Text CreateText(
        Transform parent,
        string objectName,
        string content,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        ApplyFont(text);
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        ApplyTextFit(text);
        return text;
    }

    private static Text GetButtonLabel(Button button)
    {
        return button != null ? button.GetComponentInChildren<Text>(true) : null;
    }

    private static void ApplyTextFitToTree(GameObject root)
    {
        if (root == null)
            return;

        Text[] labels = root.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < labels.Length; i++)
            ApplyTextFit(labels[i]);
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        if (rect == null)
            return;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void SetOutline(GameObject target, Color color, Vector2 distance)
    {
        Outline outline = target.GetComponent<Outline>();
        if (outline == null)
            outline = target.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
    }

    private static void SetShadow(GameObject target, Vector2 distance)
    {
        Shadow shadow = GetOrAddShadow(target);
        shadow.effectColor = new Color(0.22f, 0.12f, 0.11f, 0.35f);
        shadow.effectDistance = distance;
    }

    private static Shadow GetOrAddShadow(GameObject target)
    {
        Shadow[] shadows = target.GetComponents<Shadow>();
        for (int i = 0; i < shadows.Length; i++)
        {
            if (!(shadows[i] is Outline))
                return shadows[i];
        }

        return target.AddComponent<Shadow>();
    }
}
