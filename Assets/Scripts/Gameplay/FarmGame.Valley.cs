using System;
using UnityEngine;

public partial class FarmGame
{
    const string SaveKey = "MistLanternValley.Offline.v1";
    ValleyMap map;
    Vector2 Field => map.field.position;
    Vector2 Home => map.home.position;
    Vector3 HomeEntry => map.spawn.position;
    Vector2 Well => map.well.position;
    Vector2 Workbench => map.workbench.position;
    Vector2 Lantern => map.lantern.position;
    Vector2 Dock => map.dock.position;
    Vector2 Ruins => map.ruins.position;
    static readonly string[] FishNames = { "Cá rô lá", "Cá diếc bạc", "Cá lóc lau" };
    static readonly int[] FishPrices = { 30, 40, 60 };
    static readonly GUIContent[] ToolNames =
    {
        new GUIContent("1 · Cuốc"), new GUIContent("2 · Tưới"),
        GUIContent.none, GUIContent.none, new GUIContent("5 · Câu"), new GUIContent("6 · Kiếm")
    };

    readonly int[] seeds = { 4, 0 };
    readonly int[] produce = new int[2];
    readonly int[] fish = new int[3];
    readonly Texture2D[] toolIcons = new Texture2D[6];
    readonly Enemy[] enemies = new Enemy[2];
    SpriteRenderer player;
    ValleyAmbience ambience;
    Sprite maleFarmer, femaleFarmer;
    bool useFemaleFarmer;
    const float FarmerScale = 1.17f;
    const float FarmerActionDuration = .26f;
    float stepPhase, farmerActionUntil;
    float minute = 360, simulationTime;
    int hp = 100, water = 20, ore, gel, wood = 3, soup, grilledFish, torches;
    bool lit, relaxed = true, menu, saved;
    float nextAttack, dodgeUntil, nextDodge, nextMeal, nextAutosave = 300;
    Vector2 facing = Vector2.down;

    enum FishPhase { Idle, Waiting, Bite, Reel }
    FishPhase fishing;
    int hookedFish;
    float fishDeadline, reelStarted, reelProgress, tension = .5f;

    sealed class Enemy
    {
        public SpriteRenderer art, warning;
        public Vector2 home, target;
        public int maxHp, hp;
        public float strikeAt, readyAt;
    }

    void SetupValley()
    {
        var lanternArt = map.lantern.GetComponent<SpriteRenderer>();
        ambience = gameObject.AddComponent<ValleyAmbience>();
        ambience.Setup(map.pond.GetComponent<SpriteRenderer>(), lanternArt);
        player = Prop("farmer", HomeEntry, FarmerScale, 6);
        maleFarmer = player.sprite;
        femaleFarmer = LoadSprite("farmer-female");
        enemies[0] = MakeEnemy("mist-slime", map.slimeSpawn.position, 30);
        enemies[1] = MakeEnemy("rock-beetle", map.beetleSpawn.position, 50);
        toolIcons[0] = LoadTexture("hoe");
        toolIcons[1] = LoadTexture("watering-can");
        toolIcons[2] = seedIcons[0];
        toolIcons[3] = seedIcons[1];
        toolIcons[4] = LoadTexture("fishing-rod");
        toolIcons[5] = LoadTexture("sword");
        ResetEncounter();
    }

    SpriteRenderer Prop(string name, Vector2 pos, float size, int order = 1)
    {
        var prop = NewRenderer(name, pos, LoadSprite(name), order);
        prop.transform.localScale = Vector3.one * size;
        return prop;
    }

    Enemy MakeEnemy(string art, Vector2 pos, int health) => new Enemy
    {
        art = Prop(art, pos, 1.02f, 5),
        warning = Prop("tile-focus", pos, 1.55f, 4),
        home = pos,
        maxHp = health
    };

    bool Near(Vector2 point, float range = 1.3f) =>
        Vector2.Distance(player.transform.position, point) <= range;

    bool IsWorldPointer(Vector3 point)
    {
        float y = (Screen.height - point.y) / HudScale;
        return y >= 100 && y < HudHeight - BottomBar && !menu;
    }

    void UpdateValley()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) menu = !menu;
        ambience.Render(simulationTime, lit);
        if (menu) return;

        simulationTime += Time.deltaTime;
        minute += Time.deltaTime;
        if (simulationTime >= nextAutosave)
        {
            nextAutosave = simulationTime + 300;
            SaveValley();
        }
        if (minute >= 1440)
        {
            EndDay(true);
            return;
        }
        if (fishing != FishPhase.Idle)
        {
            UpdateFishing();
            AnimateFarmer(false);
            return;
        }

        var movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (movement != Vector2.zero) facing = movement;
        if (Input.GetKeyDown(KeyCode.Space) && simulationTime >= nextDodge && SpendEnergy(6))
        {
            dodgeUntil = simulationTime + .2f;
            nextDodge = simulationTime + 1.2f;
        }
        if (simulationTime < dodgeUntil) movement = facing;
        Move(movement * (simulationTime < dodgeUntil ? 10f : 4.2f) * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.E)) Interact();
        if (Input.GetKeyDown(KeyCode.F) && selected == Tool.Sword) Swing();
        if (Input.GetKeyDown(KeyCode.F5)) SaveValley(true);
        UpdateEnemies();
    }

    void Move(Vector2 delta)
    {
        Vector2 start = player.transform.position;
        Vector2 pos = start;
        var horizontal = pos + new Vector2(delta.x, 0);
        if (Walkable(horizontal)) pos = horizontal;
        var vertical = pos + new Vector2(0, delta.y);
        if (Walkable(vertical)) pos = vertical;
        player.transform.position = pos;
        FaceFarmer();
        AnimateFarmer((pos - start).sqrMagnitude > .000001f);
    }

    void FaceFarmer()
    {
        if (Mathf.Abs(facing.x) > .05f) player.flipX = facing.x < 0;
    }

    void BeginFarmerAction(Vector2 target)
    {
        Vector2 direction = target - (Vector2)player.transform.position;
        if (direction.sqrMagnitude > .001f) facing = direction.normalized;
        FaceFarmer();
        farmerActionUntil = simulationTime + FarmerActionDuration;
    }

    void AnimateFarmer(bool walking)
    {
        stepPhase = walking ? stepPhase + Time.deltaTime * 19f : 0f;
        float action = Mathf.Sin(Mathf.PI * Mathf.Clamp01((farmerActionUntil - simulationTime) / FarmerActionDuration));
        float step = Mathf.Sin(stepPhase);
        bool dodging = simulationTime < dodgeUntil;
        float tilt = dodging ? 13f : 3.7f * step + 11f * action;
        float stride = dodging ? .10f : .035f * Mathf.Abs(step) + .06f * action;
        float direction = player.flipX ? 1f : -1f;
        player.transform.localRotation = Quaternion.Euler(0f, 0f, tilt * direction);
        player.transform.localScale = new Vector3(1f + stride, 1f - stride, 1f) * FarmerScale;
    }

    bool Walkable(Vector2 point) => map.CanWalk(point);

    void Interact()
    {
        if (Near(Dock) && selected == Tool.Rod) CastLine();
        else if (Near(Well, 1.1f)) { water = 20; msg = "Đã nạp đầy bình · 20 lượt tưới."; }
        else if (Near(Workbench, 1.1f)) menu = true;
        else if (Near(Lantern)) RestoreLantern();
        else if (Near(Home, 1.45f)) menu = true;
        else if (Near(Dock)) msg = "Chọn cần câu bằng phím 5 rồi bấm E.";
        else if (Near(Ruins, 2.5f)) msg = "Phế tích · Kiếm 6, đánh F hoặc click, né Space.";
        else
        {
            int x = Mathf.FloorToInt(player.transform.position.x - Field.x + W / 2f);
            int y = Mathf.FloorToInt(player.transform.position.y - Field.y + H / 2f);
            if (x >= 0 && x < W && y >= 0 && y < H) Click(y * W + x);
        }
    }

    void CastLine()
    {
        if (!SpendEnergy(4)) return;
        hookedFish = minute < 1080 ? UnityEngine.Random.Range(0, 3) : UnityEngine.Random.Range(0, 2) * 2;
        fishDeadline = simulationTime + UnityEngine.Random.Range(3f, 8f);
        fishing = FishPhase.Waiting;
        msg = "Đã thả câu. Chờ tín hiệu cá cắn.";
    }

    void UpdateFishing()
    {
        bool press = Input.GetKeyDown(KeyCode.E);
        bool hold = Input.GetKey(KeyCode.E);
        if (fishing == FishPhase.Waiting && simulationTime >= fishDeadline)
        {
            fishing = FishPhase.Bite;
            fishDeadline = simulationTime + (relaxed ? 3f : 1.5f);
            msg = "Cá cắn! " + (relaxed ? "Giữ E để kéo." : "Bấm E để đóng lưỡi.");
        }
        else if (fishing == FishPhase.Bite)
        {
            if (press || (relaxed && hold))
            {
                fishing = FishPhase.Reel;
                reelStarted = simulationTime;
                reelProgress = 0;
                tension = .5f;
                msg = relaxed ? "Giữ E để kéo cá." : "Giữ/thả E để giữ lực kéo trong vạch.";
            }
            else if (simulationTime >= fishDeadline) FinishFishing(false);
        }
        else if (fishing == FishPhase.Reel)
        {
            float elapsed = simulationTime - reelStarted;
            tension = relaxed ? .5f : Mathf.Clamp01(tension + Time.deltaTime *
                ((hold ? .48f : -.36f) + Mathf.Sin(elapsed * (2f + hookedFish)) * .19f));
            bool safe = relaxed ? hold : tension >= .27f && tension <= .73f;
            reelProgress = Mathf.Max(0, reelProgress + Time.deltaTime * (safe ? .125f : -.08f));
            if (reelProgress >= 1f) FinishFishing(true);
            else if (elapsed >= 18f) FinishFishing(false);
        }
    }

    void FinishFishing(bool caught)
    {
        fishing = FishPhase.Idle;
        if (caught) fish[hookedFish]++;
        msg = caught ? $"Đã bắt {FishNames[hookedFish]}." : "Cá thoát. Bạn có thể thả lại.";
    }

    void ResetEncounter()
    {
        foreach (var enemy in enemies)
        {
            enemy.hp = enemy.maxHp;
            enemy.art.transform.position = enemy.home;
            enemy.art.enabled = true;
            enemy.warning.enabled = false;
            enemy.strikeAt = 0;
            enemy.readyAt = simulationTime + 1;
        }
    }

    void UpdateEnemies()
    {
        foreach (var enemy in enemies)
        {
            if (enemy.hp == 0) continue;
            Vector2 pos = enemy.art.transform.position;
            if (enemy.strikeAt > 0)
            {
                if (simulationTime < enemy.strikeAt) continue;
                enemy.art.transform.position = enemy.target;
                enemy.warning.enabled = false;
                enemy.strikeAt = 0;
                enemy.readyAt = simulationTime + 1.4f;
                if (Near(enemy.target, .68f) && simulationTime >= dodgeUntil)
                {
                    hp = Mathf.Max(0, hp - (enemy.maxHp == 30 ? 8 : 14));
                    if (hp == 0)
                    {
                        coins -= Mathf.Min(200, coins / 20);
                        hp = 50;
                        player.transform.position = HomeEntry;
                        msg = "Bạn tỉnh lại ngoài nhà với 50 HP.";
                        return;
                    }
                }
                continue;
            }
            if (!Near(enemy.home, 3f)) continue;
            Vector2 target = player.transform.position;
            enemy.art.transform.position = Vector2.MoveTowards(pos, target, Time.deltaTime);
            if (Near(pos, 1.25f) && simulationTime >= enemy.readyAt)
            {
                enemy.target = target;
                enemy.strikeAt = simulationTime + .75f;
                enemy.warning.transform.position = target;
                enemy.warning.color = new Color(1, .5f, .4f);
                enemy.warning.enabled = true;
            }
        }
    }

    void Swing()
    {
        if (menu || fishing != FishPhase.Idle || simulationTime < nextAttack || !SpendEnergy(3)) return;
        nextAttack = simulationTime + .45f;
        Vector2 swipeCenter = (Vector2)player.transform.position + facing * .67f;
        BeginFarmerAction(swipeCenter);
        float angle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
        ShowEffect(swipeCenter, swordSwipe, angle - 35f);
        foreach (var enemy in enemies)
        {
            if (enemy.hp == 0 || !Near(enemy.art.transform.position, 1.48f)) continue;
            enemy.hp = Mathf.Max(0, enemy.hp - 12);
            if (enemy.hp > 0) { msg = $"Trúng đòn · quái còn {enemy.hp} HP."; return; }
            enemy.art.enabled = enemy.warning.enabled = false;
            enemy.strikeAt = 0;
            if (enemy.maxHp == 30) gel++;
            else ore += 5;
            msg = enemy.maxHp == 30 ? "Đã nhặt gel sương." : "Đã nhặt 5 quặng đồng.";
            return;
        }
        msg = "Kiếm vung hụt.";
    }

    int FishCount => fish[0] + fish[1] + fish[2];

    void RestoreLantern()
    {
        if (lit) { msg = "Đèn sương đang sáng. Bạn có thể tiếp tục chăm thung lũng."; return; }
        if (produce[0] < 6 || FishCount < 3 || ore < 10)
        {
            msg = "Đèn thử nghiệm cần 6 củ cải, 3 cá và 10 quặng.";
            return;
        }
        produce[0] -= 6;
        for (int i = 0, needed = 3; i < fish.Length && needed > 0; i++)
        {
            int take = Mathf.Min(fish[i], needed);
            fish[i] -= take;
            needed -= take;
        }
        ore -= 10;
        lit = true;
        msg = "Đèn cổ đã sáng. Hoàn thành lát cắt Thung Lũng Đèn Sương!";
        SaveValley();
    }

    void SetFarmerAppearance(bool female)
    {
        useFemaleFarmer = female;
        player.sprite = female ? femaleFarmer : maleFarmer;
    }

    void BuySeed(int type)
    {
        int cost = Crops[type].seedCost;
        if (coins < cost) { msg = "Bạn chưa đủ G để mua hạt."; return; }
        coins -= cost;
        seeds[type]++;
        msg = $"Đã mua một hạt {Crops[type].name}.";
    }

    void QueueSale()
    {
        for (int i = 0; i < produce.Length; i++)
        {
            shipment += produce[i] * Crops[i].sellPrice;
            produce[i] = 0;
        }
        for (int i = 0; i < fish.Length; i++)
        {
            shipment += fish[i] * FishPrices[i];
            fish[i] = 0;
        }
        msg = "Đã chuyển nông sản và cá vào thùng bán.";
    }

    void Craft(int recipe)
    {
        if (recipe == 0 && produce[0] > 0 && produce[1] > 0) { produce[0]--; produce[1]--; soup++; }
        else if (recipe == 1 && FishCount > 0 && wood > 0)
        {
            fish[Array.FindIndex(fish, count => count > 0)]--;
            wood--;
            grilledFish++;
        }
        else if (recipe == 2 && wood >= 2 && gel > 0) { wood -= 2; gel--; torches++; }
        else { msg = "Thiếu nguyên liệu."; return; }
        msg = "Đã chế tạo.";
    }

    void Eat()
    {
        if (simulationTime < nextMeal) { msg = "Chờ trước khi dùng món tiếp theo."; return; }
        if (grilledFish > 0 && hp < 100) { grilledFish--; hp = Mathf.Min(100, hp + 30); }
        else if (soup > 0 && energy < 120) { soup--; energy = Mathf.Min(120, energy + 25); }
        else { msg = "Chưa có món hồi phục phù hợp."; return; }
        nextMeal = simulationTime + 8;
        msg = "Đã dùng món ăn.";
    }
}
