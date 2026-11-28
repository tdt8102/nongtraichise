using UnityEngine;

// Chăm vườn theo ngày: xới đất, gieo, tưới, thu hoạch và gửi bán.
// Tự dựng mọi thứ lúc chạy (không cần prefab / sprite / scene setup).
public partial class FarmGame : MonoBehaviour
{
    class Crop
    {
        public string name;
        public int seedCost, sellPrice;
        public int growDays;
        public string art;
    }

    static readonly Crop[] Crops =
    {
        new Crop { name = "Củ cải sương", seedCost = 20, sellPrice = 40, growDays = 4, art = "turnip" },
        new Crop { name = "Cà rốt mật", seedCost = 30, sellPrice = 58, growDays = 5, art = "carrot" },
    };

    public const int FieldColumns = 6, FieldRows = 4;
    const int W = FieldColumns, H = FieldRows;
    const int DailyEnergy = 120;
    const float UiH = 540f;          // chiều cao UI "ảo", tự scale theo màn hình
    const float BottomBar = 100f;

    readonly int[] crop = new int[W * H];
    readonly int[] growth = new int[W * H];
    readonly bool[] tilled = new bool[W * H];
    readonly bool[] watered = new bool[W * H];
    readonly SpriteRenderer[] soil = new SpriteRenderer[W * H];
    readonly SpriteRenderer[] plant = new SpriteRenderer[W * H];

    readonly SpriteRenderer[] status = new SpriteRenderer[W * H];
    readonly Sprite[][] stages = new Sprite[Crops.Length][];
    Sprite grass, drySoil, wetSoil, dryDrop, wetDrop, sparkles, splash, harvestBurst, swordSwipe;
    SpriteRenderer focus, effect;
    const float EffectDuration = .36f;
    float effectUntil;
    Vector3 effectOrigin;
    GUIStyle panelStyle, buttonStyle, selectedButtonStyle, messageStyle;

    readonly Texture2D[] seedIcons = new Texture2D[Crops.Length];

    enum Tool { Hoe, Water, Turnip, Carrot, Rod, Sword }

    Tool selected;
    int day = 1, energy = DailyEnergy, coins = 500, shipment;
    string msg = "WASD di chuyển · E tương tác. Hai cây hướng dẫn chờ tưới.";
    Camera cam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var layout = FindObjectOfType<ValleyMap>();
        if (layout == null) return;
        var game = new GameObject("FarmGame").AddComponent<FarmGame>();
        game.map = layout;
    }

    void Start()
    {
        Application.runInBackground = true;

        cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = go.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.22f, .34f, .22f);
        cam.transform.position = map.cameraCenter.position + Vector3.back * 10f;

        drySoil = LoadSprite("soil-dry");
        wetSoil = LoadSprite("soil-wet");
        grass = LoadSprite("grass");
        dryDrop = LoadSprite("water-drop-empty");
        wetDrop = LoadSprite("water-drop");
        sparkles = LoadSprite("ripe-sparkles");
        splash = LoadSprite("fx-watering");
        harvestBurst = LoadSprite("fx-harvest");
        swordSwipe = LoadSprite("fx-sword");
        for (int i = 0; i < Crops.Length; i++)
        {
            var c = Crops[i];
            stages[i] = new[] { LoadSprite(c.art + "-sprout"), LoadSprite(c.art + "-growing"), LoadSprite(c.art + "-ripe") };
            seedIcons[i] = LoadTexture(c.art + "-ripe");
        }
        focus = NewRenderer("Tile focus", Vector3.zero, LoadSprite("tile-focus"), 2);
        effect = NewRenderer("Action feedback", Vector3.zero, splash, 4);
        effect.enabled = false;

        for (int i = 0; i < W * H; i++)
        {
            crop[i] = -1;
            var pos = CellCenter(i % W, i / W);

            soil[i] = NewRenderer("Soil", pos, grass, 0);
            soil[i].transform.localScale = Vector3.one * 1.20f;

            plant[i] = NewRenderer("Plant", pos + Vector3.up * .10f, stages[0][0], 1);
            status[i] = NewRenderer("Crop status", pos + new Vector3(.28f, .29f), dryDrop, 3);
            status[i].transform.localScale = Vector3.one * .29f;
        }
        SetupValley();
        if (!LoadValley())
        {
            for (int i = 0; i < 2; i++)
            {
                tilled[i] = true;
                crop[i] = 0;
                growth[i] = 3;
            }
        }
    }

    void Update()
    {
        // Vừa khít lưới theo cả chiều ngang lẫn dọc
        cam.orthographicSize = Mathf.Max(map.viewHeight * .5f, map.viewWidth * .5f / cam.aspect);

        for (int i = 0; i < W * H; i++)
        {
            bool wet = watered[i];
            soil[i].sprite = wet ? wetSoil : tilled[i] ? drySoil : grass;

            if (crop[i] < 0)
            {
                plant[i].enabled = status[i].enabled = false;
                continue;
            }

            var c = Crops[crop[i]];
            float p = (float)growth[i] / c.growDays;
            bool ripe = p >= 1f;
            plant[i].enabled = true;
            plant[i].sprite = stages[crop[i]][ripe ? 2 : p >= .5f ? 1 : 0];
            status[i].enabled = true;
            status[i].sprite = ripe ? sparkles : wet ? wetDrop : dryDrop;
            float bob = ripe ? 1f + .08f * Mathf.Sin(Time.time * 6f) : 1f;
            plant[i].transform.localScale = Vector3.one * Mathf.Lerp(.72f, 1.02f, p) * bob;
        }

        float remaining = effectUntil - simulationTime;
        effect.enabled = remaining > 0;
        if (effect.enabled)
        {
            float progress = 1f - Mathf.Clamp01(remaining / EffectDuration);
            effect.transform.position = effectOrigin + Vector3.up * (effect.sprite == swordSwipe ? 0f : progress * .26f);
            effect.transform.localScale = Vector3.one * Mathf.Lerp(.44f, .9f, progress);
            effect.color = new Color(1, 1, 1, 1 - progress * progress);
        }

        for (int tool = 0; tool < 6; tool++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + tool))) selected = (Tool)tool;
        UpdateValley();

        int hovered = HoveredCell(Input.mousePosition);
        focus.enabled = hovered >= 0 && fishing == FishPhase.Idle
            && Near(CellCenter(hovered % W, hovered / W), 1.65f);
        if (focus.enabled)
            focus.transform.position = CellCenter(hovered % W, hovered / W);
        if (Input.GetMouseButtonDown(0) && IsWorldPointer(Input.mousePosition))
        {
            if (selected == Tool.Sword) Swing();
            else if (hovered >= 0 && Near(CellCenter(hovered % W, hovered / W), 1.65f) && fishing == FishPhase.Idle)
                Click(hovered);
        }
    }

    int HoveredCell(Vector3 screenPos)
    {
        if (!IsWorldPointer(screenPos)) return -1;
        Vector3 w = cam.ScreenToWorldPoint(screenPos);
        int x = Mathf.FloorToInt(w.x - Field.x + W / 2f), y = Mathf.FloorToInt(w.y - Field.y + H / 2f);
        return x >= 0 && x < W && y >= 0 && y < H ? y * W + x : -1;
    }

    void Click(int i)
    {
        if (crop[i] >= 0 && growth[i] == Crops[crop[i]].growDays)
        {
            var ripe = Crops[crop[i]];
            produce[crop[i]]++;
            crop[i] = -1;
            msg = $"Đã hái {ripe.name}. Có thể đem đến thùng bán.";
            ShowFarmEffect(i, harvestBurst);
            return;
        }

        switch (selected)
        {
            case Tool.Hoe:
                if (tilled[i]) { msg = "Ô này đã được xới."; return; }
                if (!SpendEnergy(2)) return;
                tilled[i] = true;
                BeginFarmerAction(CellCenter(i % W, i / W));
                msg = "Đất đã xới. Chọn hạt để gieo.";
                break;
            case Tool.Water:
                if (crop[i] < 0) { msg = "Hãy gieo hạt trước khi tưới."; return; }
                if (watered[i]) { msg = "Cây này đã được tưới hôm nay."; return; }
                if (water == 0) { msg = "Bình cạn. Đến giếng, bấm E."; return; }
                if (!SpendEnergy(2)) return;
                watered[i] = true;
                water--;
                ShowFarmEffect(i, splash);
                msg = "Đã tưới. Cây sẽ lớn thêm một nấc sau khi nghỉ.";
                break;
            case Tool.Turnip:
            case Tool.Carrot:
                if (!tilled[i]) { msg = "Dùng cuốc để xới ô này trước."; return; }
                if (crop[i] >= 0) { msg = "Ô này đang có cây."; return; }
                int seed = selected == Tool.Turnip ? 0 : 1;
                if (seeds[seed] == 0) { msg = "Hết hạt. Đến bàn nông trại để mua."; return; }
                BeginFarmerAction(CellCenter(i % W, i / W));
                seeds[seed]--;
                crop[i] = seed;
                growth[i] = 0;
                msg = $"Đã gieo {Crops[seed].name}. Chọn Tưới để chăm cây.";
                break;
        }
    }

    bool SpendEnergy(int cost)
    {
        if (energy < cost)
        {
            msg = "Đã hết thể lực. Bấm Nghỉ để bắt đầu ngày mới.";
            return false;
        }
        energy -= cost;
        return true;
    }

    void EndDay(bool forced = false)
    {
        int grown = 0;
        for (int i = 0; i < crop.Length; i++)
        {
            if (watered[i] && crop[i] >= 0 && growth[i] < Crops[crop[i]].growDays)
            {
                growth[i]++;
                grown++;
            }
            watered[i] = false;
        }
        day++;
        minute = 360;
        hp = 100;
        energy = forced ? 90 : DailyEnergy;
        fishing = FishPhase.Idle;
        player.transform.position = HomeEntry;
        ResetEncounter();
        coins += shipment;
        msg = $"Sáng mới · {grown} cây lớn thêm · +{shipment} G.";
        shipment = 0;
        effectUntil = 0;
        SaveValley();
    }

    void ShowFarmEffect(int i, Sprite sprite)
    {
        Vector3 target = CellCenter(i % W, i / W);
        BeginFarmerAction(target);
        ShowEffect(target + Vector3.up * .18f, sprite);
    }

    void ShowEffect(Vector3 origin, Sprite sprite, float angle = 0f)
    {
        effectOrigin = origin;
        effect.sprite = sprite;
        effect.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
        effect.transform.localScale = Vector3.one * .44f;
        effect.color = Color.white;
        effect.enabled = true;
        effectUntil = simulationTime + EffectDuration;
    }

    Vector3 CellCenter(int x, int y) => new Vector3(Field.x + x - W / 2f + .5f, Field.y + y - H / 2f + .5f, 0);

    static SpriteRenderer NewRenderer(string name, Vector3 pos, Sprite sprite, int order)
    {
        var go = new GameObject(name) { transform = { position = pos } };
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    static Texture2D LoadTexture(string name) =>
        Resources.Load<Texture2D>("MistValley/" + name) ?? Resources.Load<Texture2D>("ChisePastel/" + name);

    static Sprite LoadSprite(string name)
    {
        var texture = LoadTexture(name);
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(.5f, .5f), Mathf.Max(texture.width, texture.height), 0, SpriteMeshType.FullRect);
    }
}
