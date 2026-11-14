using UnityEngine;

// Prototype nông trại: bấm ô đất -> trồng -> tưới -> thu hoạch -> bán lấy xu.
// Tự dựng mọi thứ lúc chạy (không cần prefab / sprite / scene setup).
public class FarmGame : MonoBehaviour
{
    class Crop
    {
        public string name;
        public int seedCost, sellPrice;
        public float growTime;
        public Color color;
    }

    static readonly Crop[] Crops =
    {
        new Crop { name = "Cà rốt", seedCost = 3,  sellPrice = 8,  growTime = 8,  color = new Color(1f, .55f, .1f) },
        new Crop { name = "Bắp",    seedCost = 10, sellPrice = 35, growTime = 20, color = new Color(1f, .9f, .2f) },
    };

    const int W = 6, H = 4;
    const float WaterTime = 6f;      // giây đất còn ẩm sau mỗi lần tưới (chỉ lớn khi đất ẩm)
    const float UiH = 540f;          // chiều cao UI "ảo", tự scale theo màn hình
    const float BottomBar = 70f;

    readonly int[] crop = new int[W * H];
    readonly float[] growth = new float[W * H];
    readonly float[] wetUntil = new float[W * H];
    readonly SpriteRenderer[] soil = new SpriteRenderer[W * H];
    readonly SpriteRenderer[] plant = new SpriteRenderer[W * H];

    int coins = 10, selected;
    string msg = "Bấm ô đất trống để gieo hạt.";
    Camera cam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("FarmGame").AddComponent<FarmGame>();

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
        cam.backgroundColor = new Color(.45f, .75f, .35f);
        cam.transform.position = new Vector3(0, 0, -10);

        Sprite square = MakeSprite(false), circle = MakeSprite(true);
        for (int i = 0; i < W * H; i++)
        {
            crop[i] = -1;
            var pos = CellCenter(i % W, i / W);

            soil[i] = NewRenderer("Soil", pos, square, 0);
            soil[i].transform.localScale = Vector3.one * .94f;

            plant[i] = NewRenderer("Plant", pos, circle, 1);
        }
    }

    void Update()
    {
        // Vừa khít lưới theo cả chiều ngang lẫn dọc
        cam.orthographicSize = Mathf.Max(3.2f, (W / 2f + .8f) / cam.aspect);

        for (int i = 0; i < W * H; i++)
        {
            bool wet = Time.time < wetUntil[i];
            soil[i].color = wet ? new Color(.35f, .2f, .1f) : new Color(.6f, .4f, .2f);

            if (crop[i] < 0) { plant[i].enabled = false; continue; }

            var c = Crops[crop[i]];
            if (growth[i] < c.growTime && wet) growth[i] += Time.deltaTime;

            float p = Mathf.Clamp01(growth[i] / c.growTime);
            bool ripe = p >= 1f;
            plant[i].enabled = true;
            plant[i].color = Color.Lerp(new Color(.3f, .8f, .2f), c.color, ripe ? 1f : p * .5f);
            float bob = ripe ? 1f + .08f * Mathf.Sin(Time.time * 6f) : 1f;
            plant[i].transform.localScale = Vector3.one * Mathf.Lerp(.2f, .65f, p) * bob;
        }

        if (Input.GetMouseButtonDown(0) && !OverBottomBar()) Click(Input.mousePosition);
    }

    void Click(Vector3 screenPos)
    {
        Vector3 w = cam.ScreenToWorldPoint(screenPos);
        int x = Mathf.FloorToInt(w.x + W / 2f), y = Mathf.FloorToInt(w.y + H / 2f);
        if (x < 0 || x >= W || y < 0 || y >= H) return;
        int i = y * W + x;

        if (crop[i] < 0)
        {
            var c = Crops[selected];
            if (coins < c.seedCost) { msg = $"Không đủ xu ({c.seedCost} xu/hạt {c.name})."; return; }
            coins -= c.seedCost;
            crop[i] = selected;
            growth[i] = 0;
            wetUntil[i] = 0;
            msg = $"Đã gieo {c.name}. Bấm lại để tưới nước!";
        }
        else if (growth[i] >= Crops[crop[i]].growTime)
        {
            var c = Crops[crop[i]];
            coins += c.sellPrice;
            crop[i] = -1;
            msg = $"Thu hoạch {c.name}: +{c.sellPrice} xu.";
        }
        else
        {
            wetUntil[i] = Time.time + WaterTime;
            msg = "Đã tưới. Cây chỉ lớn khi đất còn ẩm.";
        }
    }

    void OnGUI()
    {
        float s = Screen.height / UiH, sw = Screen.width / s;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 20;
        GUI.skin.box.fontSize = 20;

        GUI.Box(new Rect(10, 10, 150, 36), "Xu: " + coins);
        GUI.Label(new Rect(10, 50, sw - 20, 34), msg);

        GUI.Box(new Rect(0, UiH - BottomBar, sw, BottomBar), "");
        var labels = new string[Crops.Length];
        for (int i = 0; i < labels.Length; i++)
            labels[i] = $"Hạt {Crops[i].name} ({Crops[i].seedCost} xu → {Crops[i].sellPrice} xu, {Crops[i].growTime:0}s)";
        selected = GUI.Toolbar(new Rect(10, UiH - BottomBar + 10, Mathf.Min(sw - 20, 640), 50), selected, labels);
    }

    bool OverBottomBar() => (Screen.height - Input.mousePosition.y) / (Screen.height / UiH) > UiH - BottomBar;

    static Vector3 CellCenter(int x, int y) => new Vector3(x - W / 2f + .5f, y - H / 2f + .5f, 0);

    static SpriteRenderer NewRenderer(string name, Vector3 pos, Sprite sprite, int order)
    {
        var go = new GameObject(name) { transform = { position = pos } };
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    // Sprite trắng 32x32 (vuông hoặc tròn), tô màu bằng SpriteRenderer.color. 32px = 1 unit.
    static Sprite MakeSprite(bool round)
    {
        const int n = 32;
        var tex = new Texture2D(n, n) { filterMode = FilterMode.Bilinear };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x - n / 2f + .5f, dy = y - n / 2f + .5f;
                bool on = !round || dx * dx + dy * dy <= (n / 2f) * (n / 2f);
                tex.SetPixel(x, y, on ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
    }
}
