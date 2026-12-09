using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FigmaMenuScreens : MonoBehaviour
{
    private const float CanvasScale = 1.2f;

    public struct TutorialPageData
    {
        public string Id;
        public string Title;
        public string Description;
        public string Illustration;
        public int FirstLevel;
        public bool IsMechanic;
        public RoombaHazard.HazardType MechanicType;

        public TutorialPageData(
            string id,
            string title,
            string description,
            string illustration,
            int firstLevel,
            bool isMechanic,
            RoombaHazard.HazardType mechanicType)
        {
            Id = id;
            Title = title;
            Description = description;
            Illustration = illustration;
            FirstLevel = firstLevel;
            IsMechanic = isMechanic;
            MechanicType = mechanicType;
        }
    }

    private static readonly TutorialPageData[] CoreTutorialPages =
    {
        new TutorialPageData(
            "controls",
            "Choose a direction",
            "Use W, A, S, D or the arrow keys to steer the vacuum.",
            "W A S D  /  ARROW KEYS",
            1,
            false,
            RoombaHazard.HazardType.FrictionMat),
        new TutorialPageData(
            "movement",
            "Move around the room",
            "The vacuum keeps rolling straight until an obstacle stops it. Plan where to stop so you can turn toward the trash and cushion.",
            "ROLL  /  STOP  /  TURN",
            1,
            false,
            RoombaHazard.HazardType.FrictionMat),
        new TutorialPageData(
            "camera",
            "Adjust the camera",
            "Hold the right mouse button and drag to move the camera. Scroll the mouse wheel to zoom in or out.",
            "RIGHT-DRAG  /  SCROLL",
            1,
            false,
            RoombaHazard.HazardType.FrictionMat),
        new TutorialPageData(
            "goal",
            "Collect everything",
            "Pick up all the trash and help the bear, then reach the cushion to finish.",
            "FULL TRASH  ->  STAR",
            1,
            false,
            RoombaHazard.HazardType.FrictionMat)
    };

    private static readonly TutorialPageData[] MechanicTutorialPages =
    {
        new TutorialPageData(
            "friction-mat",
            "Rugs make you stop",
            "Rolling onto a rug makes the vacuum pause at its center tile. Plan your next move.",
            "RUG  =  PAUSE",
            0,
            true,
            RoombaHazard.HazardType.FrictionMat),
        new TutorialPageData(
            "breakable-vase",
            "Avoid flower pots",
            "Bumping a flower pot breaks it and ends the level. Give each pot a wide berth.",
            "FLOWER POT  =  DANGER",
            0,
            true,
            RoombaHazard.HazardType.BreakableVase),
        new TutorialPageData(
            "vent",
            "Vents teleport you",
            "Enter a vent to travel to its paired exit. Check where each vent leads.",
            "VENT  >>  VENT",
            0,
            true,
            RoombaHazard.HazardType.Vent),
        new TutorialPageData(
            "hidden-button",
            "Find the hidden button",
            "Roll over the hidden floor button to press it and open its linked door.",
            "BUTTON  >>  DOOR",
            0,
            true,
            RoombaHazard.HazardType.HiddenButton),
        new TutorialPageData(
            "electric-puddle",
            "Electric puddles reverse controls",
            "Crossing a puddle reverses your controls for 20 seconds. Each re-entry adds 10 seconds.",
            "WET FLOOR  =  REVERSED",
            0,
            true,
            RoombaHazard.HazardType.ElectricPuddle),
        new TutorialPageData(
            "fan",
            "Fans force a direction",
            "Enter a fan tile to be pushed in the direction shown by the designer. This forced turn does not count as a move.",
            "FAN  >>  FORCED TURN",
            0,
            true,
            RoombaHazard.HazardType.Fan),
        new TutorialPageData(
            "bounce-pad",
            "Bounce pads reverse the Roomba",
            "Enter a bounce pad along its configured direction to bounce back one tile. This forced bounce does not count as a move.",
            "PAD  >>  BOUNCE BACK",
            0,
            true,
            RoombaHazard.HazardType.BouncePad)
    };

    private GameObject shopOverlay;
    private GameObject tutorialOverlay;
    private GameObject mainMenu;
    private Image tutorialIllustrationImage;
    private GameObject keyboardControlsIllustration;
    private GameObject trashIllustration;
    private GameObject trashCounterIllustration;
    private Text tutorialIllustrationText;
    private Text tutorialTitle;
    private Text tutorialDescription;
    private Text tutorialProgress;
    private Button tutorialBackButton;
    private Button tutorialNextButton;
    private Text shopBalanceText;
    private List<TutorialPageData> tutorialPages;
    private int tutorialStep;

    public static List<TutorialPageData> GetTutorialPages(int unlockedLevel)
    {
        List<TutorialPageData> pages = new List<TutorialPageData>(CoreTutorialPages);
        for (int i = 0; i < MechanicTutorialPages.Length; i++)
        {
            TutorialPageData page = MechanicTutorialPages[i];
            int firstLevel = page.FirstLevel > 0
                ? page.FirstLevel
                : PlayerPrefs.GetInt(GetMechanicFirstSeenLevelKey(page.MechanicType), 0);
            if (firstLevel > 0 &&
                firstLevel <= unlockedLevel)
            {
                page.FirstLevel = firstLevel;
                pages.Add(page);
            }
        }

        return pages;
    }

    public static bool TryGetMechanicPage(
        RoombaHazard.HazardType mechanicType,
        out TutorialPageData page)
    {
        for (int i = 0; i < MechanicTutorialPages.Length; i++)
        {
            if (MechanicTutorialPages[i].MechanicType == mechanicType)
            {
                page = MechanicTutorialPages[i];
                return true;
            }
        }

        page = default;
        return false;
    }

    public static string GetMechanicIntroSeenKey(RoombaHazard.HazardType mechanicType)
    {
        return "HazardIntroSeen_" + mechanicType;
    }

    public static string GetMechanicFirstSeenLevelKey(RoombaHazard.HazardType mechanicType)
    {
        return "HazardFirstSeenLevel_" + mechanicType;
    }

    public static string GetTutorialIntroSeenKey(TutorialPageData page)
    {
        return page.IsMechanic
            ? GetMechanicIntroSeenKey(page.MechanicType)
            : "TutorialIntroSeen_" + page.Id;
    }

    public static void Attach(Canvas canvas, MenuManager manager, GameObject mainMenuPanel)
    {
        if (canvas == null || manager == null || mainMenuPanel == null)
        {
            Debug.LogWarning("FigmaMenuScreens: Canvas, MenuManager, and main menu panel are required.");
            return;
        }

        FigmaMenuScreens screens = canvas.GetComponent<FigmaMenuScreens>();
        if (screens == null)
            screens = canvas.gameObject.AddComponent<FigmaMenuScreens>();

        screens.mainMenu = mainMenuPanel;
        screens.BuildScreens(canvas);
    }

    private void BuildScreens(Canvas canvas)
    {
        if (shopOverlay != null)
            return;

        shopOverlay = CreateModal(
            canvas.transform,
            "ShopOverlay",
            new Vector2(1120f, 603f),
            "UI/FigmaOverlays/ShopPanel");
        tutorialOverlay = CreateModal(
            canvas.transform,
            "TutorialOverlay",
            new Vector2(840f, 638f),
            "UI/FigmaOverlays/TutorialPanel");
        BuildShopContent(shopOverlay.transform);
        BuildTutorialContent(tutorialOverlay.transform);
        shopOverlay.SetActive(false);
        tutorialOverlay.SetActive(false);
    }

    private GameObject CreateModal(
        Transform parent,
        string objectName,
        Vector2 designSize,
        string panelResource)
    {
        GameObject overlay = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(parent, false);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        StretchToParent(overlayRect);
        Image overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = new Color(FigmaUITheme.Ink.r, FigmaUITheme.Ink.g, FigmaUITheme.Ink.b, 0.66f);
        overlayImage.raycastTarget = true;

        GameObject card = new GameObject(objectName + "Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(overlay.transform, false);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = designSize * CanvasScale;
        if (panelResource == "UI/FigmaOverlays/TutorialPanel" ||
            panelResource == "UI/FigmaOverlays/ShopPanel")
            FigmaUITheme.StyleVisibleModalPanel(card.GetComponent<Image>());
        else
            FigmaUITheme.StyleFigmaPanel(card.GetComponent<Image>(), panelResource);
        return overlay;
    }

    private void BuildShopContent(Transform overlay)
    {
        Transform card = overlay.GetChild(0);
        CreateTextAt(
            card,
            "ShopEyebrow",
            "THE CLEANING CUPBOARD",
            17,
            FigmaUITheme.FigmaMuted,
            new Rect(40f, 40f, 400f, 22f),
            FigmaUITheme.NunitoFont,
            TextAnchor.MiddleLeft);
        Text title = CreateTextAt(
            card,
            "ShopTitle",
            "Shop",
            56,
            new Color(1f, 0.875f, 0.533f, 1f),
            new Rect(40f, 65f, 180f, 63f),
            FigmaUITheme.LilitaOneFont,
            TextAnchor.MiddleLeft);
        AddTextOutline(title);
        AddImageAt(
            card,
            "ShopCartBadge",
            "UI/FigmaOverlays/ShopCart",
            new Rect(187f, 68f, 72f, 56f),
            true);
        GameObject wallet = CreatePanelItem(
            card,
            "ScrapCoinWallet",
            new Rect(760f, 62f, 164f, 56f),
            FigmaUITheme.FigmaGold);
        CreatePanelItem(
            wallet.transform,
            "ScrapCoinIconBackground",
            new Rect(10f, 11f, 34f, 34f),
            FigmaUITheme.FigmaOrange);
        CreateTextAt(
            wallet.transform,
            "ScrapCoinIcon",
            "S",
            20,
            FigmaUITheme.FigmaInk,
            new Rect(10f, 10f, 34f, 34f),
            FigmaUITheme.LilitaOneFont);
        shopBalanceText = CreateTextAt(
            wallet.transform,
            "ScrapCoinBalance",
            ScrapCoinWallet.Balance.ToString(),
            20,
            FigmaUITheme.FigmaInk,
            new Rect(50f, 4f, 106f, 26f),
            FigmaUITheme.RuntimeFont,
            TextAnchor.MiddleLeft);
        CreateTextAt(
            wallet.transform,
            "ScrapCoinLabel",
            "SCRAP COINS",
            10,
            FigmaUITheme.FigmaInk,
            new Rect(50f, 29f, 106f, 18f),
            FigmaUITheme.RuntimeFont,
            TextAnchor.MiddleLeft);

        Button backButton = CreateButtonAt(
            card,
            "ShopBackButton",
            "Back",
            new Rect(940f, 57f, 140f, 54f),
            FigmaUITheme.FigmaCream,
            FigmaUITheme.FigmaInk,
            () => CloseOverlay(overlay.gameObject),
            FigmaUITheme.RuntimeFont,
            "UI/FigmaOverlays/BackIcon",
            -25.5f,
            16.5f,
            40f);
        FigmaUITheme.ApplyFont(backButton.GetComponentInChildren<Text>(true), FigmaUITheme.RuntimeFont);

        CreateTextAt(
            card,
            "ShopTopUpHeading",
            "Top-up packs",
            29,
            FigmaUITheme.FigmaInk,
            new Rect(40f, 149f, 500f, 37f),
            FigmaUITheme.RuntimeFont,
            TextAnchor.MiddleLeft);
        CreatePanelChip(card, "ExamplePrices", "Example prices", new Rect(891f, 149f, 149f, 37f));

        string[] names = { "Starter pack", "Home pack", "Big clean pack" };
        string[] coinAmounts = { "100 Scrap Coins", "300 Scrap Coins", "700 Scrap Coins" };
        string[] prices = { "19.000 ₫", "49.000 ₫", "99.000 ₫" };
        string[] iconResources =
        {
            "UI/Figma_MenuIcon_Shop",
            "UI/FigmaOverlays/ShopBoxIcon",
            "UI/FigmaOverlays/ShopGiftIcon"
        };
        Color[] cardColors =
        {
            FigmaUITheme.FigmaCream,
            FigmaUITheme.FigmaGold,
            FigmaUITheme.Coral
        };
        Color[] iconColors =
        {
            FigmaUITheme.FigmaTurquoise,
            FigmaUITheme.FigmaOrange,
            FigmaUITheme.FigmaCoral
        };

        for (int i = 0; i < names.Length; i++)
        {
            float x = 40f + i * 351.333f;
            GameObject pack = CreatePanelItem(
                card,
                "ShopPack" + (i + 1),
                new Rect(x, 197f, 337.333f, 193f),
                cardColors[i]);
            CreatePanelItem(
                pack.transform,
                "PackIconBackground",
                new Rect(133.5f, 18f, 70f, 58f),
                iconColors[i]);
            if (i != 0)
            {
                AddImageAt(
                    pack.transform,
                    "PackIcon",
                    iconResources[i],
                    new Rect(152.5f, 31f, 32f, 32f),
                    true);
            }
            CreateTextAt(
                pack.transform,
                names[i],
                names[i],
                26,
                FigmaUITheme.FigmaInk,
                new Rect(18f, 87f, 301f, 32f),
                FigmaUITheme.RuntimeFont);
            CreateTextAt(
                pack.transform,
                "PackCoins",
                coinAmounts[i],
                16,
                FigmaUITheme.FigmaInk,
                new Rect(18f, 112f, 301f, 20f),
                FigmaUITheme.RuntimeFont);
            CreatePanelItem(
                pack.transform,
                "PricePill",
                new Rect(18f, 137f, 301f, 38f),
                i == 1 ? FigmaUITheme.FigmaGreen : FigmaUITheme.FigmaGold);
            CreateTextAt(
                pack.transform,
                "PackPrice",
                prices[i],
                21,
                FigmaUITheme.FigmaInk,
                new Rect(18f, 137f, 301f, 38f),
                FigmaUITheme.RuntimeFont);
        }

        AddImageAt(card, "ShopBoltIcon", "UI/FigmaOverlays/ShopBoltIcon",
            new Rect(40f, 415f, 25f, 25f), true);
        CreateTextAt(
            card,
            "BoostersHeading",
            "Boosters",
            29,
            FigmaUITheme.FigmaInk,
            new Rect(75f, 411f, 300f, 34f),
            FigmaUITheme.RuntimeFont,
            TextAnchor.MiddleLeft);

        string[] boosterPrices = { "40", "60", "80", "100" };
        string[] boosterIcons =
        {
            "UI/FigmaOverlays/HudClockIcon",
            "UI/FigmaOverlays/ShopBoltIcon",
            "UI/FigmaOverlays/ShopBoxIcon",
            "UI/FigmaOverlays/ShopGiftIcon"
        };
        for (int i = 0; i < 4; i++)
        {
            float x = 40f + i * 263.5f;
            GameObject boosterSlot = CreatePanelItem(
                card,
                "BoosterSlot" + (i + 1),
                new Rect(x, 455f, 249.5f, 108f),
                new Color(0.82f, 0.92f, 0.87f, 1f));
            AddImageAt(
                boosterSlot.transform,
                "BoosterIcon",
                boosterIcons[i],
                new Rect(14f, 10f, 22f, 22f),
                true);
            CreateTextAt(
                boosterSlot.transform,
                "BoosterLabel" + (i + 1),
                "Booster " + (i + 1).ToString("00"),
                15,
                FigmaUITheme.FigmaInk,
                new Rect(39f, 8f, 196f, 25f),
                FigmaUITheme.RuntimeFont,
                TextAnchor.MiddleLeft);
            CreatePanelItem(
                boosterSlot.transform,
                "BoosterBuyPill",
                new Rect(12f, 48f, 225.5f, 42f),
                i == 0 ? FigmaUITheme.FigmaGold : FigmaUITheme.FigmaTurquoise);
            CreateTextAt(
                boosterSlot.transform,
                "BoosterPrice",
                "Buy · " + boosterPrices[i],
                17,
                FigmaUITheme.FigmaInk,
                new Rect(12f, 48f, 225.5f, 42f),
                FigmaUITheme.RuntimeFont);
        }
    }

    private void BuildTutorialContent(Transform overlay)
    {
        Transform card = overlay.GetChild(0);
        CreateTextAt(
            card,
            "TutorialEyebrow",
            "TUTORIAL",
            17,
            FigmaUITheme.FigmaMuted,
            new Rect(38f, 38f, 764f, 20f),
            FigmaUITheme.RuntimeFont,
            TextAnchor.MiddleCenter);
        Text heading = CreateTextAt(
            card,
            "TutorialHeading",
            "How to play",
            56,
            new Color(1f, 0.875f, 0.533f, 1f),
            new Rect(100f, 65f, 640f, 63f),
            FigmaUITheme.LilitaOneFont);
        AddTextOutline(heading);

        Button closeButton = CreateButtonAt(
            card,
            "CloseTutorialButton",
            string.Empty,
            new Rect(766f, 26f, 48f, 48f),
            FigmaUITheme.FigmaCoral,
            FigmaUITheme.FigmaInk,
            () => CloseOverlay(overlay.gameObject),
            FigmaUITheme.RuntimeFont);
        AddButtonIcon(closeButton, "UI/FigmaOverlays/CloseIcon", 32f);

        GameObject illustration = CreatePanelItem(
            card,
            "TutorialIllustration",
            new Rect(38f, 150f, 764f, 244f),
            FigmaUITheme.FigmaTurquoise);
        Image image = illustration.GetComponent<Image>();
        tutorialIllustrationImage = image;
        keyboardControlsIllustration =
            FigmaUITheme.CreateTutorialControlsIllustration(illustration.transform, CanvasScale);
        trashIllustration = FigmaUITheme.CreateRoundedImageMask(
            illustration.transform,
            "TrashIllustration",
            "UI/TutorialTrash",
            new Vector2(-285f * CanvasScale, 0f),
            new Vector2(154f * CanvasScale, 154f * CanvasScale));
        trashIllustration.SetActive(false);
        trashCounterIllustration = FigmaUITheme.CreateRoundedImageMask(
            illustration.transform,
            "TrashCounterIllustration",
            "UI/TutorialTrashCounter",
            new Vector2(-83f * CanvasScale, 0f),
            new Vector2(174f * CanvasScale, 96f * CanvasScale));
        trashCounterIllustration.SetActive(false);
        tutorialIllustrationText = CreateText(
            illustration.transform,
            "Choose a direction",
            23,
            FigmaUITheme.FigmaMuted,
            new Vector2(0f, -80f * CanvasScale),
            new Vector2(700f * CanvasScale, 30f * CanvasScale));
        FigmaUITheme.ApplyFont(tutorialIllustrationText, FigmaUITheme.RuntimeFont);
        GameObject stepCard = CreatePanelItem(
            card,
            "TutorialStepCard",
            new Rect(38f, 416f, 764f, 105f),
            FigmaUITheme.FigmaCream);
        tutorialTitle = CreateText(stepCard.transform, "Choose a direction", 31, FigmaUITheme.FigmaInk,
            new Vector2(0f, 18f * CanvasScale), new Vector2(724f * CanvasScale, 34f * CanvasScale));
        FigmaUITheme.ApplyFont(tutorialTitle, FigmaUITheme.RuntimeFont);
        tutorialTitle.fontSize = Mathf.RoundToInt(31f * CanvasScale);
        tutorialDescription = CreateText(stepCard.transform, string.Empty,
            20, FigmaUITheme.FigmaMuted,
            new Vector2(0f, -17f * CanvasScale), new Vector2(724f * CanvasScale, 48f * CanvasScale));
        FigmaUITheme.ApplyFont(tutorialDescription, FigmaUITheme.RuntimeFont);
        tutorialDescription.fontSize = Mathf.RoundToInt(20f * CanvasScale);
        tutorialDescription.alignment = TextAnchor.MiddleCenter;
        tutorialProgress = CreateText(card, "STEP 1 / 2", 19, FigmaUITheme.FigmaMuted,
            new Vector2(0f, -252.5f * CanvasScale), new Vector2(200f * CanvasScale, 24f * CanvasScale));
        tutorialProgress.fontSize = Mathf.RoundToInt(19f * CanvasScale);
        FigmaUITheme.ApplyFont(tutorialProgress, FigmaUITheme.RuntimeFont);

        tutorialBackButton = CreateButtonAt(
            card,
            "TutorialBackButton",
            "Back",
            new Rect(38f, 543f, 140f, 57f),
            FigmaUITheme.FigmaCream,
            FigmaUITheme.FigmaInk,
            PreviousTutorialStep,
            FigmaUITheme.RuntimeFont,
            "UI/FigmaOverlays/TutorialBackIcon",
            -25.5f,
            16.5f,
            32f);
        tutorialBackButton.gameObject.name = "TutorialBackButton";
        tutorialNextButton = CreateButtonAt(
            card,
            "TutorialNextButton",
            "Next",
            new Rect(662f, 543f, 140f, 57f),
            FigmaUITheme.FigmaGreen,
            Color.white,
            NextTutorialStep,
            FigmaUITheme.RuntimeFont,
            "UI/FigmaOverlays/TutorialNextIcon",
            -25f,
            16.5f,
            32f);
        AddButtonTrim(tutorialNextButton, "UI/FigmaOverlays/TutorialNextTrim");
    }

    private void PreviousTutorialStep()
    {
        if (tutorialStep == 0)
        {
            CloseOverlay(tutorialOverlay);
            return;
        }

        ShowTutorialStep(tutorialStep - 1);
    }

    private void NextTutorialStep()
    {
        if (tutorialPages == null || tutorialStep >= tutorialPages.Count - 1)
        {
            CloseOverlay(tutorialOverlay);
            return;
        }

        ShowTutorialStep(tutorialStep + 1);
    }

    private void ShowTutorialStep(int step)
    {
        if (tutorialPages == null || tutorialPages.Count == 0)
            return;

        tutorialStep = Mathf.Clamp(step, 0, tutorialPages.Count - 1);
        TutorialPageData page = tutorialPages[tutorialStep];
        tutorialTitle.text = page.Title;
        tutorialDescription.text = page.Description;
        tutorialIllustrationText.text = page.Illustration;
        tutorialIllustrationImage.color = GetIllustrationColor(page);
        bool showControlsIllustration = page.Id == "controls";
        bool showTrashIllustration = page.Id == "goal";
        keyboardControlsIllustration.SetActive(showControlsIllustration);
        trashIllustration.SetActive(showTrashIllustration);
        trashCounterIllustration.SetActive(showTrashIllustration);
        tutorialIllustrationText.color = showTrashIllustration
            ? Color.white
            : FigmaUITheme.FigmaMuted;
        tutorialIllustrationText.fontSize = Mathf.RoundToInt(
            (showTrashIllustration ? 26f : 23f) * CanvasScale);
        RectTransform illustrationTextRect = tutorialIllustrationText.GetComponent<RectTransform>();
        illustrationTextRect.anchoredPosition = showTrashIllustration
            ? new Vector2(205f * CanvasScale, 0f)
            : new Vector2(
                0f,
                (showControlsIllustration ? -80f : -34.2f) * CanvasScale);
        illustrationTextRect.sizeDelta = showTrashIllustration
            ? new Vector2(330f * CanvasScale, 54f * CanvasScale)
            : new Vector2(700f * CanvasScale, 30f * CanvasScale);
        tutorialProgress.text = "STEP " + (tutorialStep + 1) + " / " + tutorialPages.Count;
        tutorialBackButton.GetComponentInChildren<Text>(true).text =
            "Back";
        tutorialNextButton.GetComponentInChildren<Text>(true).text =
            tutorialStep == tutorialPages.Count - 1 ? "Done" : "Next";
        FigmaUITheme.ApplyTextFit(tutorialTitle);
        FigmaUITheme.ApplyTextFit(tutorialDescription);
        FigmaUITheme.ApplyTextFit(tutorialIllustrationText);
        FigmaUITheme.ApplyTextFit(tutorialProgress);
        FigmaUITheme.ApplyTextFit(tutorialBackButton.GetComponentInChildren<Text>(true));
        FigmaUITheme.ApplyTextFit(tutorialNextButton.GetComponentInChildren<Text>(true));
    }

    public static Color GetIllustrationColor(TutorialPageData page)
    {
        if (!page.IsMechanic)
            return FigmaUITheme.FigmaTurquoise;

        switch (page.MechanicType)
        {
            case RoombaHazard.HazardType.FrictionMat:
                return FigmaUITheme.FigmaGold;
            case RoombaHazard.HazardType.BreakableVase:
                return FigmaUITheme.FigmaCoral;
            case RoombaHazard.HazardType.Vent:
                return FigmaUITheme.FigmaGreen;
            case RoombaHazard.HazardType.HiddenButton:
                return FigmaUITheme.FigmaOrange;
            case RoombaHazard.HazardType.ElectricPuddle:
                return FigmaUITheme.FigmaGreen;
            case RoombaHazard.HazardType.Fan:
                return FigmaUITheme.FigmaTurquoise;
            case RoombaHazard.HazardType.BouncePad:
                return FigmaUITheme.FigmaCoral;
            default:
                return FigmaUITheme.FigmaTurquoise;
        }
    }

    public void ShowShop()
    {
        if (shopBalanceText != null)
            shopBalanceText.text = ScrapCoinWallet.Balance.ToString();
        SetMainMenuForegroundVisible(false);
        shopOverlay.transform.SetAsLastSibling();
        shopOverlay.SetActive(true);
    }

    public void ShowTutorial()
    {
        tutorialPages = GetTutorialPages(PlayerPrefs.GetInt("UnlockedLevel", 1));
        ShowTutorialStep(0);
        SetMainMenuForegroundVisible(false);
        tutorialOverlay.transform.SetAsLastSibling();
        tutorialOverlay.SetActive(true);
    }

    private void CloseOverlay(GameObject overlay)
    {
        overlay.SetActive(false);
        SetMainMenuForegroundVisible(true);
    }

    private void SetMainMenuForegroundVisible(bool visible)
    {
        if (mainMenu == null)
            return;

        Transform menuControls = mainMenu.transform.Find("MainMenuControls");
        Transform settingsButton = mainMenu.transform.Find("SettingsButton");
        if (menuControls == null && settingsButton == null)
        {
            mainMenu.SetActive(visible);
            return;
        }

        if (menuControls != null)
            menuControls.gameObject.SetActive(visible);
        if (settingsButton != null)
            settingsButton.gameObject.SetActive(visible);
    }

    private static GameObject CreatePanelItem(
        Transform parent,
        string objectName,
        Rect bounds,
        Color fill)
    {
        GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        item.transform.SetParent(parent, false);
        SetTopLeftRect(item.GetComponent<RectTransform>(), bounds);

        Image image = item.GetComponent<Image>();
        image.sprite = FigmaUITheme.RoundedSprite;
        image.type = Image.Type.Sliced;
        image.color = fill;
        image.raycastTarget = false;
        Outline outline = item.AddComponent<Outline>();
        outline.effectColor = FigmaUITheme.FigmaInk;
        outline.effectDistance = new Vector2(2.5f, -2.5f);
        Shadow shadow = item.AddComponent<Shadow>();
        shadow.effectColor = new Color(FigmaUITheme.FigmaInk.r, FigmaUITheme.FigmaInk.g, FigmaUITheme.FigmaInk.b, 0.9f);
        shadow.effectDistance = new Vector2(0f, -5f);
        return item;
    }

    private static void CreatePanelChip(Transform parent, string objectName, string label, Rect bounds)
    {
        GameObject chip = CreatePanelItem(
            parent,
            objectName,
            bounds,
            new Color(0.82f, 0.67f, 0.53f, 1f));
        CreateTextAt(
            chip.transform,
            objectName + "Label",
            label,
            18,
            FigmaUITheme.FigmaInk,
            new Rect(0f, 0f, bounds.width, bounds.height),
            FigmaUITheme.RuntimeFont);
    }

    private static Text CreateTextAt(
        Transform parent,
        string objectName,
        string content,
        int size,
        Color color,
        Rect bounds,
        Font font,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        SetTopLeftRect(textObject.GetComponent<RectTransform>(), bounds);
        Text text = textObject.GetComponent<Text>();
        text.text = content;
        text.font = font != null ? font : FigmaUITheme.RuntimeFont;
        text.fontSize = Mathf.RoundToInt(size * CanvasScale);
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }

    private static Button CreateButtonAt(
        Transform parent,
        string objectName,
        string label,
        Rect bounds,
        Color fill,
        Color textColor,
        UnityEngine.Events.UnityAction onClick,
        Font font,
        string iconResource = null,
        float iconOffsetX = 0f,
        float labelOffsetX = 0f,
        float iconSize = 23f)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        SetTopLeftRect(buttonObject.GetComponent<RectTransform>(), bounds);
        Button button = buttonObject.GetComponent<Button>();
        FigmaUITheme.StyleButton(button, fill, textColor);
        if (onClick != null)
            button.onClick.AddListener(onClick);

        Text buttonLabel = CreateText(
            buttonObject.transform,
            label,
            23,
            textColor,
            new Vector2(labelOffsetX * CanvasScale, 0f),
            new Vector2(bounds.width * CanvasScale - 28f, bounds.height * CanvasScale));
        buttonLabel.fontSize = Mathf.RoundToInt(23f * CanvasScale);
        buttonLabel.fontStyle = FontStyle.Bold;
        FigmaUITheme.ApplyFont(buttonLabel, font != null ? font : FigmaUITheme.RuntimeFont);

        if (!string.IsNullOrEmpty(iconResource))
        {
            GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconObject.transform.SetParent(buttonObject.transform, false);
            SetCenteredRect(
                iconObject.GetComponent<RectTransform>(),
                new Vector2(iconOffsetX * CanvasScale, 0f),
                new Vector2(iconSize * CanvasScale, iconSize * CanvasScale));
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
                    new Vector2(iconOffsetX * CanvasScale, 0f),
                    new Vector2(iconSize, iconSize) * CanvasScale,
                    Mathf.RoundToInt(iconSize * CanvasScale));
            }
        }

        UiAudioFeedback.Attach(buttonObject);
        return button;
    }

    private static void AddImageAt(
        Transform parent,
        string objectName,
        string resourcePath,
        Rect bounds,
        bool preserveAspect)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        SetTopLeftRect(imageObject.GetComponent<RectTransform>(), bounds);
        Image image = imageObject.GetComponent<Image>();
        FigmaUITheme.SetResourceSprite(image, resourcePath);
        image.preserveAspect = preserveAspect;
        image.raycastTarget = false;
    }

    private static void AddButtonIcon(Button button, string resourcePath, float size)
    {
        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(button.transform, false);
        SetCenteredRect(
            iconObject.GetComponent<RectTransform>(),
            Vector2.zero,
            new Vector2(size * CanvasScale, size * CanvasScale));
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
                Vector2.zero,
                new Vector2(size, size) * CanvasScale,
                Mathf.RoundToInt(size * CanvasScale));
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

    private static void SetTopLeftRect(RectTransform rect, Rect bounds)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(bounds.x * CanvasScale, -bounds.y * CanvasScale);
        rect.sizeDelta = new Vector2(bounds.width * CanvasScale, bounds.height * CanvasScale);
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static Button CreateButton(
        Transform parent,
        string label,
        Vector2 position,
        Vector2 size,
        Color fill,
        Color textColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Button button = buttonObject.GetComponent<Button>();
        FigmaUITheme.StyleButton(button, fill, textColor);
        button.onClick.AddListener(onClick);
        CreateText(buttonObject.transform, label, 17, textColor, Vector2.zero, size);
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
        FigmaUITheme.ApplyFont(text);
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        FigmaUITheme.ApplyTextFit(text);
        return text;
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

}
