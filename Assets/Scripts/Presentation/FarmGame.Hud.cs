using UnityEngine;

public partial class FarmGame
{
    float HudScale => Mathf.Min(Screen.height / UiH, Screen.width / 680f);
    float HudHeight => Screen.height / HudScale;

    void OnGUI()
    {
        if (panelStyle == null)
        {
            var hudFont = Resources.Load<Font>("Fonts/NotoSans-Regular");
            var panelTexture = MakePanel(new Color(.95f, .89f, .74f), new Color(.31f, .32f, .23f));
            var hoverTexture = MakePanel(new Color(1f, .96f, .83f), new Color(.52f, .39f, .20f));
            var selectedTexture = MakePanel(new Color(.74f, .87f, .74f), new Color(.16f, .47f, .43f));
            panelStyle = new GUIStyle(GUI.skin.box) { border = new RectOffset(5, 5, 5, 5) };
            panelStyle.normal.background = panelTexture;
            messageStyle = new GUIStyle(GUI.skin.label)
            {
                font = hudFont, fontSize = 18, wordWrap = true, alignment = TextAnchor.MiddleLeft
            };
            messageStyle.normal.textColor = new Color(.20f, .26f, .18f);
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                border = new RectOffset(5, 5, 5, 5),
                padding = new RectOffset(50, 6, 4, 4),
                font = hudFont, fontSize = 15, wordWrap = true, alignment = TextAnchor.MiddleLeft
            };
            foreach (var state in new[] { buttonStyle.normal, buttonStyle.hover, buttonStyle.active, buttonStyle.focused })
            {
                state.background = panelTexture;
                state.textColor = messageStyle.normal.textColor;
            }
            buttonStyle.hover.background = buttonStyle.focused.background = hoverTexture;
            buttonStyle.active.background = selectedTexture;
            selectedButtonStyle = new GUIStyle(buttonStyle);
            foreach (var state in new[] { selectedButtonStyle.normal, selectedButtonStyle.hover, selectedButtonStyle.active, selectedButtonStyle.focused })
                state.background = selectedTexture;
            selectedButtonStyle.fontStyle = FontStyle.Bold;
        }

        if (player == null) return;
        float scale = HudScale;
        float width = Screen.width / scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        DrawValleyHud(width);
    }

    static Texture2D MakePanel(Color fill, Color border)
    {
        const int size = 12;
        var texture = new Texture2D(size, size) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int dx = Mathf.Min(x, size - 1 - x);
            int dy = Mathf.Min(y, size - 1 - y);
            texture.SetPixel(x, y, dx + dy < 2 ? Color.clear : dx < 2 || dy < 2 ? border : fill);
        }
        texture.Apply(false, true);
        return texture;
    }

    void DrawToolButton(Rect rect, GUIContent label, Texture2D icon, bool active, out bool pressed)
    {
        var style = active ? selectedButtonStyle : buttonStyle;
        style.padding.left = icon == null ? 12 : 39;
        pressed = GUI.Button(rect, label, style);
        if (icon != null)
            GUI.DrawTexture(new Rect(rect.x + 3, rect.y + 4, 34, 39), icon, ScaleMode.ScaleToFit);
    }

    void DrawValleyHud(float width)
    {
        float barTop = HudHeight - BottomBar;
        GUI.Box(new Rect(8, 7, 195, 59), GUIContent.none, panelStyle);
        GUI.Label(new Rect(18, 10, 114, 27), $"HP {hp}/100", messageStyle);
        GUI.Label(new Rect(18, 32, 114, 27), $"Lực {energy}/120", messageStyle);
        DrawMeter(new Rect(127, 22, 60, 6), hp / 100f, new Color(.73f, .25f, .22f));
        DrawMeter(new Rect(127, 43, 60, 6), energy / 120f, new Color(.34f, .56f, .30f));
        GUI.Box(new Rect(width - 241, 7, 233, 59), GUIContent.none, panelStyle);
        int clock = Mathf.FloorToInt(minute);
        GUI.Label(new Rect(width - 230, 11, 207, 49),
            $"Xuân · Ngày {((day - 1) % 28) + 1:00} · {clock / 60:00}:{clock % 60:00}\n{coins} G · Chờ bán {shipment} G", messageStyle);
        GUI.Box(new Rect(8, 69, width - 16, 29), GUIContent.none, panelStyle);
        GUI.Label(new Rect(18, 68, width - 36, 31), msg, messageStyle);
        if (!menu && fishing == FishPhase.Idle)
        {
            string prompt = Near(Home, 1.45f) ? "E · Nhà và thùng bán"
                : Near(Well, 1.1f) ? "E · Nạp bình"
                : Near(Workbench, 1.1f) ? "E · Mua và chế tạo"
                : Near(Lantern) ? "E · Đèn cổ"
                : Near(Dock) ? "5 rồi E · Thả câu" : null;
            if (prompt != null && width >= 700)
            {
                GUI.Box(new Rect((width - 198) / 2f, 18, 198, 32), GUIContent.none, panelStyle);
                GUI.Label(new Rect((width - 180) / 2f, 18, 180, 32), prompt, messageStyle);
            }
        }

        float barWidth = Mathf.Min(width - 16, 850);
        float left = (width - barWidth) * .5f;
        GUI.Box(new Rect(left, barTop + 4, barWidth, 89), GUIContent.none, panelStyle);
        string objective = lit ? "Đèn đã sáng" : $"Đèn cổ   Củ cải {produce[0]}/6   Cá {FishCount}/3   Quặng {ore}/10";
        objective += $"   ·   Nước {water}/20   ·   Esc: Túi đồ";
        GUI.Label(new Rect(left + 12, barTop + 5, barWidth - 22, 25), objective, messageStyle);
        float buttonWidth = (barWidth - 22) / 6f;
        bool hotbarEnabled = GUI.enabled;
        GUI.enabled = hotbarEnabled && !menu;
        for (int i = 0; i < 6; i++)
        {
            var rect = new Rect(left + 8 + i * buttonWidth, barTop + 32, buttonWidth - 3, 49);
            GUIContent label = i == 2 || i == 3
                ? new GUIContent($"{i + 1} · {(i == 2 ? "Củ cải" : "Cà rốt")}\nHạt {seeds[i - 2]}")
                : ToolNames[i];
            DrawToolButton(rect, label, toolIcons[i], selected == (Tool)i, out bool pressed);
            if (pressed) selected = (Tool)i;
        }

        GUI.enabled = hotbarEnabled;
        if (fishing == FishPhase.Reel && !menu)
        {
            var reel = new Rect(width / 2 - 148, 108, 296, 73);
            GUI.Box(reel, GUIContent.none, panelStyle);
            GUI.Label(new Rect(reel.x + 12, reel.y + 4, 270, 29), $"Lực kéo {tension:P0} · Kéo cá {reelProgress:P0}", messageStyle);
            var track = new Rect(reel.x + 18, reel.y + 39, 256, 15);
            DrawMeter(track, 1f, new Color(.32f, .27f, .23f));
            DrawMeter(new Rect(track.x + track.width * .27f, track.y, track.width * .46f, track.height),
                1f, new Color(.40f, .68f, .45f));
            DrawMeter(new Rect(track.x + track.width * tension - 2, track.y - 3, 4, 21), 1f, Color.white);
            DrawMeter(new Rect(track.x, track.y + 20, track.width, 5), reelProgress, new Color(.25f, .62f, .71f));
        }
        if (menu)
        {
            DrawMeter(new Rect(0, 0, width, HudHeight), 1, new Color(.04f, .09f, .08f, .65f));
            DrawValleyMenu(width);
        }
    }

    static void DrawMeter(Rect rect, float fraction, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        rect.width *= Mathf.Clamp01(fraction);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    void DrawValleyMenu(float width)
    {
        float panelWidth = Mathf.Min(width - 20, 620);
        bool atHome = Near(Home, 1.45f);
        bool atBench = Near(Workbench, 1.1f);
        string location = atHome ? "Nhà Bến Lau" : atBench ? "Bàn nông trại" : "Tạm dừng";
        float x = (width - panelWidth) * .5f;
        GUI.Box(new Rect(x, 100, panelWidth, 327), GUIContent.none, panelStyle);
        GUI.Label(new Rect(x + 20, 104, panelWidth - 40, 27), location, messageStyle);
        GUI.Label(new Rect(x + 20, 128, panelWidth - 40, 24),
            $"Túi · Củ cải {produce[0]} · Cà rốt {produce[1]} · Cá {FishCount} · Quặng {ore}", messageStyle);
        GUI.Label(new Rect(x + 20, 150, panelWidth - 40, 24),
            $"Gỗ {wood} · Gel {gel} · Canh {soup} · Cá nướng {grilledFish} · Đuốc {torches}", messageStyle);
        float w = (panelWidth - 57) / 2;
        if (MenuButton(x + 18, 177, w, "Tiếp tục")) menu = false;
        if (MenuButton(x + 25 + w, 177, w, "Lưu tiến độ")) SaveValley(true);
        if (MenuButton(x + 18, 216, w, relaxed ? "Câu cá: Thư giãn" : "Câu cá: Thường"))
        {
            relaxed = !relaxed;
            SaveValley();
        }
        if (MenuButton(x + 25 + w, 216, w, "Ăn món đã nấu")) Eat();
        if (atHome)
        {
            if (MenuButton(x + 18, 253, w, "Nghỉ qua đêm")) { menu = false; EndDay(); }
            if (MenuButton(x + 25 + w, 253, w, "Gửi nông sản và cá bán")) QueueSale();
        }
        else if (atBench)
        {
            if (MenuButton(x + 18, 253, w, "Mua hạt củ cải · 20 G")) BuySeed(0);
            if (MenuButton(x + 25 + w, 253, w, "Mua hạt cà rốt · 30 G")) BuySeed(1);
            if (MenuButton(x + 18, 294, w, "Nấu canh củ")) Craft(0);
            if (MenuButton(x + 25 + w, 294, w, "Nướng cá")) Craft(1);
            if (MenuButton(x + 18, 335, w, "Chế đuốc lau")) Craft(2);
        }
        string avatar = useFemaleFarmer ? "Nhân vật: Nữ" : "Nhân vật: Nam";
        if (MenuButton(x + 18, 376, w, avatar))
        {
            SetFarmerAppearance(!useFemaleFarmer);
            SaveValley(true);
        }
        GUI.Label(new Rect(x + 28 + w, 376, w, 37), saved ? "Đã lưu cục bộ." : "Esc trở lại · F5 lưu", messageStyle);
    }

    bool MenuButton(float x, float y, float width, string label)
    {
        DrawToolButton(new Rect(x, y, width, 37), new GUIContent(label), null, false, out bool pressed);
        return pressed;
    }

}
