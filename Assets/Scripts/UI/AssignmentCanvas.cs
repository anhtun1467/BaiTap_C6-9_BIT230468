using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class LumenGame
{
    GameObject homeButtons, gameplayHud;
    RectTransform canvasSafeArea;
    Button continueButton;
    Text continueLabel, scoreLabel, timeLabel, levelLabel, healthLabel, shieldLabel;
    Image healthFill;
    Font canvasFont;
    int lastHudScore = -1, lastHudSecond = -1, lastHudHealth = -1, lastHudStage = -1;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;

    void CreateAssignmentCanvas()
    {
        canvasFont = Resources.Load<Font>("Lumen/Fonts/NotoSans-Bold");
        var root = new GameObject("DreamJumb Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvasSafeArea = PanelRect("Safe area", root.transform);
        Stretch(canvasSafeArea);

        if (!FindAnyObjectByType<EventSystem>())
        {
            var system = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            system.transform.SetParent(transform, false);
        }

        var homeScreen = PanelRect("Home Screen", canvasSafeArea);
        Stretch(homeScreen);
        Tint(homeScreen, new Color(.012f, .033f, .065f, .82f));
        homeButtons = homeScreen.gameObject;

        var home = PanelRect("Home Buttons", homeScreen);
        var centerPoint = new Vector2(.5f, .5f);
        Layout(home, homeScreen, centerPoint, centerPoint, Vector2.zero, new Vector2(1280, 720));
        var heading = AddText("Title", home, centerPoint, centerPoint, new Vector2(0, 243),
            new Vector2(640, 78), 56, TextAnchor.MiddleCenter);
        heading.text = "DREAMJUMB";
        heading.color = accent;
        AddText("Subtitle", home, centerPoint, centerPoint, new Vector2(0, 180),
            new Vector2(620, 40), 22, TextAnchor.MiddleCenter).text = "HÀNH TRÌNH KHÁM PHÁ HANG ĐỘNG";

        var frame = PanelRect("Menu Frame", home);
        Layout(frame, home, centerPoint, centerPoint, new Vector2(0, -30), new Vector2(512, 344));
        Tint(frame, new Color(.24f, .58f, .55f, .55f));
        var panelRect = PanelRect("Menu Panel", frame);
        Layout(panelRect, frame, centerPoint, centerPoint, Vector2.zero, new Vector2(508, 340));
        Tint(panelRect, new Color(.045f, .105f, .16f, .97f));
        AddHomeButton(home, "New Game", "CHƠI MỚI", 87, OpenNewGame, true);
        continueButton = AddHomeButton(home, "Continue", "TIẾP TỤC", 15, ContinueGame);
        continueLabel = continueButton.GetComponentInChildren<Text>();
        AddHomeButton(home, "Settings", "CÀI ĐẶT", -57, OpenHomeSettings);
        AddHomeButton(home, "Quit", "THOÁT GAME", -129, Application.Quit);

        var hud = PanelRect("Gameplay HUD", canvasSafeArea);
        Stretch(hud);
        gameplayHud = hud.gameObject;
        var topLeft = new Vector2(0, 1);
        var topRight = Vector2.one;
        var left = PanelRect("Player stats", hud);
        Layout(left, hud, topLeft, topLeft, new Vector2(18, -12), new Vector2(286, 72));
        Tint(left, new Color(.045f, .105f, .16f, .95f));
        healthLabel = AddText("Health", left, topLeft, topLeft, new Vector2(14, -6), new Vector2(258, 28), 18);
        var track = PanelRect("Health Track", left);
        Layout(track, left, topLeft, topLeft, new Vector2(14, -43), new Vector2(258, 12));
        Tint(track, new Color(.16f, .25f, .33f));
        var fill = PanelRect("Health Fill", track);
        Stretch(fill);
        healthFill = Tint(fill, new Color(.44f, .96f, .81f));
        healthFill.sprite = MakeWhiteSprite();
        healthFill.type = Image.Type.Filled;
        healthFill.fillMethod = Image.FillMethod.Horizontal;

        var right = PanelRect("Score and Time", hud);
        Layout(right, hud, topRight, topRight, new Vector2(-18, -12), new Vector2(326, 72));
        Tint(right, new Color(.045f, .105f, .16f, .95f));
        scoreLabel = AddText("Score", right, topLeft, topLeft, new Vector2(14, -6), new Vector2(242, 29), 18);
        timeLabel = AddText("Time", right, topLeft, topLeft, new Vector2(14, -37), new Vector2(235, 29), 18);
        AddButton(right, "Pause", "II", topRight, topRight,
            new Vector2(-12, -12), new Vector2(51, 47), PauseFromHud);

        levelLabel = AddText("Stage", hud, new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -15), new Vector2(310, 32), 18, TextAnchor.MiddleCenter);
        shieldLabel = AddText("Shield", hud, topLeft, topLeft,
            new Vector2(19, -90), new Vector2(296, 28), 17);
        shieldLabel.text = "KHIÊN ĐANG HOẠT ĐỘNG";
    }

    void UpdateAssignmentCanvas()
    {
        if (!canvasSafeArea) return;
        Rect safeArea = Screen.safeArea;
        var screenSize = new Vector2Int(Screen.width, Screen.height);
        if (lastSafeArea != safeArea || lastScreenSize != screenSize)
        {
            lastSafeArea = safeArea;
            lastScreenSize = screenSize;
            canvasSafeArea.anchorMin = new Vector2(safeArea.xMin / screenSize.x, safeArea.yMin / screenSize.y);
            canvasSafeArea.anchorMax = new Vector2(safeArea.xMax / screenSize.x, safeArea.yMax / screenSize.y);
        }

        bool active = !IsTransitioning && !loadingPresentation;
        bool playing = active && started && !paused && !lost && !won;
        bool home = active && menuPage == MenuPage.Home && !playing && !started;
        homeButtons.SetActive(home);
        gameplayHud.SetActive(playing);
        if (home)
        {
            bool available = HasSave;
            continueButton.interactable = available;
            continueLabel.text = available ? "TIẾP TỤC" : "TIẾP TỤC (CHƯA CÓ LƯU)";
        }

        if (!playing) return;
        if (lastHudStage != stage || lastHudHealth != hp || healthLabel.text != $"{SelectedHero.Name}  ·  MÁU {hp}/{SelectedHero.Health}")
        {
            lastHudHealth = hp;
            healthLabel.text = $"{SelectedHero.Name}  ·  MÁU {hp}/{SelectedHero.Health}";
            healthFill.fillAmount = (float)hp / SelectedHero.Health;
        }
        if (lastHudStage != stage || lastHudScore != score)
        {
            lastHudScore = score;
            scoreLabel.text = $"Điểm {score}  ·  Tinh thể {CollectedGems()}/{items.Count}";
        }
        int elapsed = Mathf.FloorToInt(clock);
        if (lastHudSecond != elapsed)
        {
            lastHudSecond = elapsed;
            timeLabel.text = $"Thời gian  {elapsed / 60:00}:{elapsed % 60:00}";
        }
        if (lastHudStage != stage)
        {
            lastHudStage = stage;
            levelLabel.text = CurrentMap.Name;
        }
        shieldLabel.enabled = shielded;
    }

    void OpenNewGame()
    {
        selectedRegion = 0;
        selectedMap = 1;
        heroIndex = 0;
        menuPage = MenuPage.Maps;
    }

    void OpenHomeSettings()
    {
        settingsReturn = MenuPage.Home;
        menuPage = MenuPage.Settings;
    }

    void PauseFromHud()
    {
        paused = true;
        ResetTouchControls();
        body.simulated = false;
        heroAnimator.enabled = false;
        menuPage = MenuPage.Pause;
        SaveProgress();
    }

    Button AddHomeButton(Transform parent, string name, string caption, float y, UnityAction action, bool primary = false)
        => AddButton(parent, name, caption, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(0, y), new Vector2(440, 58), action, primary);

    Button AddButton(Transform parent, string name, string caption, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size, UnityAction action, bool primary = false)
    {
        var rect = PanelRect(name, parent);
        Layout(rect, parent, anchor, pivot, position, size);
        var image = Tint(rect, primary ? new Color(.14f, .52f, .48f) : new Color(.12f, .25f, .32f));
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        var captionText = AddText("Caption", rect, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            Vector2.zero, size, 21, TextAnchor.MiddleCenter);
        captionText.text = caption;
        return button;
    }

    Text AddText(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position,
        Vector2 size, int fontSize, TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        RectTransform rect = PanelRect(name, parent);
        Layout(rect, parent, anchor, pivot, position, size);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = canvasFont;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        return text;
    }

    static RectTransform PanelRect(string name, Transform parent)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    static void Layout(RectTransform rect, Transform parent, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    static Image Tint(RectTransform rect, Color color)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static Sprite MakeWhiteSprite()
        => Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
            new Vector2(.5f, .5f));
}
