using UnityEngine;
using UnityEngine.UI;

public sealed class LastLineMenu : MonoBehaviour
{
    private static readonly Color Ink = new Color32(232, 233, 223, 255);
    private static readonly Color Muted = new Color32(164, 166, 157, 255);
    private static readonly Color Red = new Color32(211, 75, 63, 255);
    private static readonly Color BrightRed = new Color32(240, 99, 81, 255);
    private static readonly Color Panel = new Color32(18, 21, 20, 244);

    [SerializeField] private Button startButton;
    [SerializeField] private Button archiveButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button survivorsButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private GameObject dialogRoot;
    [SerializeField] private Text dialogTitle;
    [SerializeField] private Text dialogBody;
    [SerializeField] private Text dialogConfirmLabel;
    [SerializeField] private Button dialogConfirmButton;
    [SerializeField] private Button dialogCancelButton;
    [SerializeField] private GameObject toastRoot;
    [SerializeField] private Text toastLabel;

    private Font uiFont;
    private bool pendingStart;
    private bool soundEnabled = true;
    private float toastExpiresAt;

    public void Build(Transform canvasRoot)
    {
        uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        CreateBackground(canvasRoot);
        CreateHeader(canvasRoot);
        CreateHero(canvasRoot);
        CreateMissionCard(canvasRoot);
        CreateFooter(canvasRoot);
        CreateDialog(canvasRoot);
    }

    private void Awake()
    {
        if (startButton == null) return;

        Font runtimeFont = CreateFont();
        if (runtimeFont != null)
        {
            foreach (Text text in GetComponentsInChildren<Text>(true))
                text.font = runtimeFont;
        }

        startButton.onClick.AddListener(OpenBriefing);
        archiveButton.onClick.AddListener(OpenArchive);
        soundButton.onClick.AddListener(ToggleSound);
        survivorsButton.onClick.AddListener(OpenSurvivors);
        settingsButton.onClick.AddListener(OpenSettings);
        creditsButton.onClick.AddListener(OpenCredits);
        dialogConfirmButton.onClick.AddListener(ConfirmDialog);
        dialogCancelButton.onClick.AddListener(CloseDialog);
    }

    private void Update()
    {
        if (dialogRoot != null && dialogRoot.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            CloseDialog();

        if (Input.GetKeyDown(KeyCode.Return) && !dialogRoot.activeSelf)
            OpenBriefing();

        if (toastRoot != null && toastRoot.activeSelf && Time.unscaledTime >= toastExpiresAt)
            toastRoot.SetActive(false);
    }

    private void CreateBackground(Transform root)
    {
        MakeImage("Night sky", root, new Vector2(0, 0), new Vector2(1, 1),
            Vector2.zero, Vector2.zero, new Color32(19, 22, 21, 255));

        MakeImage("Distant red haze", root, new Vector2(.48f, .18f), new Vector2(1, .95f),
            Vector2.zero, Vector2.zero, new Color(0.20f, 0.075f, 0.055f, .25f));

        MakeImage("Blood moon", root, new Vector2(.72f, .73f), new Vector2(.72f, .73f),
            new Vector2(0, 0), new Vector2(440, 440), new Color32(137, 59, 49, 255), true);

        var skyline = MakeRect("Hong Kong skyline", root, new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 0), new Vector2(0, 390));
        skyline.pivot = new Vector2(.5f, 0);

        float[] heights = { 135, 205, 164, 255, 190, 310, 226, 345, 205, 285, 370, 238, 318, 202, 350, 266, 185, 302, 220, 360, 248, 180, 292, 218, 340, 255, 190, 310, 230, 355, 210 };
        float totalWidth = 0;
        foreach (float height in heights) totalWidth += height > 300 ? 67 : 53;
        float x = -totalWidth * .5f;
        for (int i = 0; i < heights.Length; i++)
        {
            float width = heights[i] > 300 ? 67 : 53;
            float gap = 5;
            float height = heights[i];
            var building = MakeRect("Building " + i, skyline, new Vector2(.5f, 0), new Vector2(.5f, 0),
                new Vector2(x + width * .5f, height * .5f), new Vector2(width, height),
                i % 3 == 0 ? new Color32(32, 35, 32, 255) : new Color32(25, 28, 26, 255));

            if (i % 5 == 2)
                MakeRect("Rooftop", building, new Vector2(.5f, 1), new Vector2(.5f, 1),
                    new Vector2(0, 7), new Vector2(width * .32f, 14), new Color32(29, 31, 29, 255));

            int rows = Mathf.FloorToInt((height - 24) / 25);
            int columns = Mathf.FloorToInt((width - 14) / 17);
            for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
            {
                if ((i * 13 + row * 7 + column * 11) % 5 != 0) continue;
                MakeRect("Lit window", building, new Vector2(0, 0), new Vector2(0, 0),
                    new Vector2(9 + column * 17, 15 + row * 25), new Vector2(5, 9),
                    new Color32(159, 92, 63, 150));
            }

            x += width + gap;
        }

        MakeImage("Foreground ground", root, new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 0), new Vector2(0, 38), new Color32(15, 18, 17, 255));

        MakeImage("Left vignette", root, new Vector2(0, 0), new Vector2(.45f, 1),
            Vector2.zero, Vector2.zero, new Color(0.035f, 0.045f, 0.04f, .45f));
        MakeImage("Top shade", root, new Vector2(0, .84f), new Vector2(1, 1),
            Vector2.zero, Vector2.zero, new Color(0.02f, 0.025f, 0.02f, .32f));
    }

    private void CreateHeader(Transform root)
    {
        var header = MakeRect("Top bar", root, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -50), new Vector2(0, 70));
        MakeText("LAST", header, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(82, 2), new Vector2(188, 40), 30, Ink, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeText("LINE", header, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(158, 2), new Vector2(276, 40), 30, BrightRed, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeText("◈", header, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(28, -1), new Vector2(72, 43), 34, BrightRed, FontStyle.Normal, TextAnchor.MiddleCenter);
        MakeText("最后防线 · 生存协议", header, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(84, -20), new Vector2(290, 0), 11, new Color32(133, 137, 128, 255),
            FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeImage("Online indicator", header, new Vector2(.56f, .5f), new Vector2(.56f, .5f),
            new Vector2(-105, 0), new Vector2(8, 8), new Color32(143, 162, 118, 255), true);
        MakeText("幸存者频道在线     │     信号  稳定", header,
            new Vector2(.56f, .5f), new Vector2(.56f, .5f),
            new Vector2(-90, -15), new Vector2(230, 15), 12, Muted,
            FontStyle.Normal, TextAnchor.MiddleLeft);

        soundButton = MakeButton("Sound", header, "♫", new Vector2(1, .5f), new Vector2(1, .5f),
            new Vector2(-104, 0), new Vector2(42, 42), new Color32(35, 38, 35, 160), 20);
    }

    private void CreateHero(Transform root)
    {
        MakeText("OUTBREAK · DAY 07", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(105, 191), new Vector2(455, 220), 12, new Color32(190, 184, 169, 255),
            FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeImage("Eyebrow line", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(105, 203), new Vector2(30, 2), BrightRed);

        MakeText("尸潮", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(98, 58), new Vector2(368, 164), 112, Ink, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeText("将至", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(340, 58), new Vector2(600, 164), 112, BrightRed, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeText("黎明之前，活下去。", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(108, -12), new Vector2(510, 34), 25, Ink, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeText("城市已沦陷，救援信号中断。搜集物资、守住阵地，\n在无尽尸潮中找到活下去的理由。",
            root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(108, -118), new Vector2(665, -42), 16, Muted, FontStyle.Normal, TextAnchor.MiddleLeft);

        startButton = MakeButton("Start survival", root, "开始生存     ›",
            new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(112, -228), new Vector2(205, 58), Red, 16);
        archiveButton = MakeButton("Survival archive", root, "＋  生存档案",
            new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(330, -228), new Vector2(174, 58), new Color32(25, 28, 26, 230), 14);
        MakeText("ENTER  进入避难区", root, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(113, -290), new Vector2(360, -260), 11, new Color32(121, 125, 116, 255),
            FontStyle.Normal, TextAnchor.MiddleLeft);

        MakeText("07\n│\nTHE OUTBREAK", root, new Vector2(1, .67f), new Vector2(1, .67f),
            new Vector2(-80, -70), new Vector2(-35, 90), 13, new Color32(168, 160, 143, 180),
            FontStyle.Normal, TextAnchor.MiddleCenter);
    }

    private void CreateMissionCard(Transform root)
    {
        var card = MakeImage("Mission card", root, new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-250, 210), new Vector2(330, 300), Panel);
        MakeImage("Mission accent", card.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(8, -8), new Vector2(16, 2), BrightRed);
        MakeText("当前任务", card.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(20, -35), new Vector2(145, -10), 12, new Color32(192, 192, 180, 255),
            FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeText("任务编号  07-09", card.rectTransform, new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-145, -35), new Vector2(-18, -10), 10, new Color32(145, 147, 137, 255),
            FontStyle.Normal, TextAnchor.MiddleRight);
        MakeImage("Mission pin", card.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(25, -78), new Vector2(9, 9), BrightRed, true);
        MakeText("撤离行动", card.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(43, -92), new Vector2(160, -62), 11, Muted, FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeText("破晓计划", card.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(43, -125), new Vector2(205, -88), 23, Ink, FontStyle.Bold, TextAnchor.MiddleLeft);
        MakeImage("Mission divider", card.rectTransform, new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -145), new Vector2(290, 1), new Color32(76, 78, 71, 255));
        MakeText("穿过旧城区，抵达北侧撤离点。\n不要相信任何求救信号。",
            card.rectTransform, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -202), new Vector2(-18, -153), 12, Muted,
            FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeText("✳  威胁等级  极高       ⌖  距离  2.4 km",
            card.rectTransform, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -241), new Vector2(-14, -210), 10, new Color32(215, 125, 99, 255),
            FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeText("任务成功率", card.rectTransform, new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(20, 12), new Vector2(104, 35), 10, Muted, FontStyle.Normal, TextAnchor.MiddleLeft);
        MakeImage("Success track", card.rectTransform, new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(110, 23), new Vector2(150, 3), new Color32(63, 65, 59, 255));
        MakeImage("Success value", card.rectTransform, new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(110, 23), new Vector2(46, 3), Red);
        MakeText("31%", card.rectTransform, new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-48, 9), new Vector2(-16, 37), 16, BrightRed, FontStyle.Bold, TextAnchor.MiddleRight);

        MakeText("⌖  香港 · 中环\n     22°16'52.0\"N  114°09'31.0\"E",
            root, new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-430, 48), new Vector2(-55, 103), 11, new Color32(190, 188, 174, 255),
            FontStyle.Normal, TextAnchor.MiddleRight);
    }

    private void CreateFooter(Transform root)
    {
        MakeImage("Footer bar", root, new Vector2(0, 0), new Vector2(1, 0),
            Vector2.zero, new Vector2(0, 62), new Color32(13, 16, 15, 230));
        MakeImage("Footer border", root, new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 61), new Vector2(0, 1), new Color32(57, 60, 54, 255));
        MakeText("◷  当地时间  05:42 AM     │     天气  浓雾", root,
            new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(55, 14), new Vector2(480, 48), 11, Muted, FontStyle.Normal, TextAnchor.MiddleLeft);

        survivorsButton = MakeButton("Survivors", root, "幸存者",
            new Vector2(.5f, 0), new Vector2(.5f, 0),
            new Vector2(-120, 14), new Vector2(80, 36), new Color(0, 0, 0, 0), 11);
        settingsButton = MakeButton("Settings", root, "设置",
            new Vector2(.5f, 0), new Vector2(.5f, 0),
            new Vector2(0, 14), new Vector2(70, 36), new Color(0, 0, 0, 0), 11);
        creditsButton = MakeButton("Credits", root, "制作人员",
            new Vector2(.5f, 0), new Vector2(.5f, 0),
            new Vector2(125, 14), new Vector2(90, 36), new Color(0, 0, 0, 0), 11);
        MakeText("BUILD 0.7.09     © 2025 LASTLINE", root,
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-290, 15), new Vector2(-48, 46), 10, new Color32(125, 128, 118, 255),
            FontStyle.Normal, TextAnchor.MiddleRight);
    }

    private void CreateDialog(Transform root)
    {
        var overlay = MakeImage("Dialog overlay", root, Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero, new Color(0, 0, 0, .78f));
        dialogRoot = overlay.gameObject;
        dialogRoot.SetActive(false);

        var panel = MakeImage("Dialog panel", overlay.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            Vector2.zero, new Vector2(520, 360), new Color32(27, 30, 28, 255));
        MakeImage("Dialog accent", panel.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(16, -16), new Vector2(26, 2), BrightRed);
        MakeText("生存简报 / 07-09", panel.rectTransform, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(34, -60), new Vector2(400, -28), 11, BrightRed, FontStyle.Normal, TextAnchor.MiddleLeft);
        dialogTitle = MakeText("破晓计划", panel.rectTransform, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(34, -115), new Vector2(-34, -65), 28, Ink, FontStyle.Bold, TextAnchor.MiddleLeft);
        dialogBody = MakeText("", panel.rectTransform, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(34, -235), new Vector2(-34, -132), 14, Muted, FontStyle.Normal, TextAnchor.UpperLeft);

        dialogCancelButton = MakeButton("Dialog cancel", panel.rectTransform, "暂不出发",
            new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(34, 24), new Vector2(196, 50), new Color32(42, 45, 41, 255), 13);
        dialogConfirmButton = MakeButton("Dialog confirm", panel.rectTransform, "进入避难区",
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-34, 24), new Vector2(220, 50), Red, 13);
        dialogConfirmLabel = dialogConfirmButton.GetComponentInChildren<Text>();

        var close = MakeButton("Dialog close", panel.rectTransform, "×",
            new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-28, -27), new Vector2(34, 34), new Color(0, 0, 0, 0), 24);
        close.onClick.AddListener(CloseDialog);

        var toast = MakeImage("Toast", root, new Vector2(.5f, 0), new Vector2(.5f, 0),
            new Vector2(0, 87), new Vector2(480, 42), new Color32(27, 30, 28, 245));
        toastRoot = toast.gameObject;
        toastLabel = MakeText("避难区已开放 · 游戏序章即将开始", toast.rectTransform,
            Vector2.zero, Vector2.one, new Vector2(12, 4), new Vector2(-12, -4),
            12, Ink, FontStyle.Normal, TextAnchor.MiddleCenter);
        toastRoot.SetActive(false);
    }

    private void OpenBriefing()
    {
        pendingStart = true;
        ShowDialog("破晓计划",
            "撤离点位于旧城区以北 2.4 公里。你只有一把手枪、少量弹药，以及天亮前的最后几个小时。\n\n检查装备，保持安静。尸群会听见一切。",
            true);
    }

    private void OpenArchive()
    {
        pendingStart = false;
        ShowDialog("还有人活着",
            "艾琳·沃克 — 医疗兵，最后一次信号来自市场街。\n\n米格尔·桑托斯 — 无线电员，正在尝试修复撤离频道。\n\n当前避难区确认幸存者：12 人",
            false);
    }

    private void OpenSurvivors() => OpenArchive();

    private void OpenSettings()
    {
        pendingStart = false;
        ShowDialog("生存选项",
            "环境音效      已开启\n\n动态画面      已开启\n\n键盘快捷键：Enter 开始生存，Esc 关闭窗口",
            false);
    }

    private void OpenCredits()
    {
        pendingStart = false;
        ShowDialog("在黑暗中坚守",
            "献给所有仍在寻找黎明的人。\n\n一款关于抉择、勇气与生存的游戏概念作品。",
            false);
    }

    private void ShowDialog(string title, string body, bool showCancel)
    {
        dialogTitle.text = title;
        dialogBody.text = body;
        dialogCancelButton.gameObject.SetActive(showCancel);
        dialogConfirmLabel.text = showCancel ? "进入避难区" : "返回";
        dialogRoot.SetActive(true);
    }

    private void ConfirmDialog()
    {
        bool start = pendingStart;
        CloseDialog();
        if (start) ShowToast("避难区已开放 · 游戏序章即将开始");
    }

    private void CloseDialog()
    {
        dialogRoot.SetActive(false);
        pendingStart = false;
    }

    private void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        ShowToast(soundEnabled ? "音效已开启" : "音效已关闭");
    }

    private void ShowToast(string message)
    {
        toastLabel.text = message;
        toastRoot.SetActive(true);
        toastExpiresAt = Time.unscaledTime + 2.4f;
    }

    private Font CreateFont()
    {
        string[] candidates = { "PingFang SC", "Noto Sans CJK SC", "Microsoft YaHei", "Arial Unicode MS", "Arial" };
        return Font.CreateDynamicFontFromOSFont(candidates, 16);
    }

    private Text MakeText(string value, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax, int size, Color color, FontStyle style, TextAnchor alignment)
    {
        var rect = MakeRect(value, parent, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        var text = rect.gameObject.AddComponent<Text>();
        text.text = value;
        text.font = uiFont;
        text.fontSize = size;
        text.color = color;
        text.fontStyle = style;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private Graphic MakeImage(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPosition, Vector2 size, Color color, bool circle = false)
    {
        var rect = MakeRect(name, parent, anchorMin, anchorMax, anchoredPosition, size);
        if (!circle)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        var graphic = rect.gameObject.AddComponent<CircleGraphic>();
        graphic.color = color;
        graphic.raycastTarget = false;
        return graphic;
    }

    private Button MakeButton(string name, Transform parent, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size,
        Color color, int fontSize)
    {
        var rect = MakeRect(name, parent, anchorMin, anchorMax, anchoredPosition, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, BrightRed, .18f);
        colors.pressedColor = Color.Lerp(color, Color.black, .22f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        var text = MakeText(label, rect, Vector2.zero, Vector2.one,
            new Vector2(8, 4), new Vector2(-8, -4), fontSize, Ink, FontStyle.Bold, TextAnchor.MiddleCenter);
        text.raycastTarget = false;
        return button;
    }

    private static RectTransform MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPosition, Vector2 size, Color? color = null)
    {
        var gameObject = new GameObject(name, typeof(RectTransform));
        var rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        if (color.HasValue)
        {
            var image = gameObject.AddComponent<Image>();
            image.color = color.Value;
            image.raycastTarget = false;
        }
        return rect;
    }

}
