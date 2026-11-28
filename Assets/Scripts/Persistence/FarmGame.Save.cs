using System;
using UnityEngine;

public partial class FarmGame
{
    [Serializable]
    sealed class ValleySave
    {
        public int version, day, coins, energy, hp, water, shipment, ore, gel, wood, soup, grilledFish, torches;
        public float minute;
        public bool lit, relaxed, useFemaleFarmer;
        public int[] crops, growth, seeds, produce, fish, enemyHp;
        public bool[] tilled, watered;
    }

    void SaveValley(bool announce = false)
    {
        try
        {
            var snapshot = new ValleySave
            {
                version = 1, day = day, coins = coins, energy = energy, hp = hp, water = water,
                shipment = shipment, ore = ore, gel = gel, wood = wood, soup = soup, grilledFish = grilledFish,
                torches = torches, minute = minute, lit = lit, relaxed = relaxed,
                useFemaleFarmer = useFemaleFarmer, crops = crop, growth = growth, tilled = tilled, watered = watered,
                seeds = seeds, produce = produce, fish = fish, enemyHp = Array.ConvertAll(enemies, enemy => enemy.hp)
            };
            string previous = PlayerPrefs.GetString(SaveKey);
            if (ParseValley(previous) != null)
                PlayerPrefs.SetString(SaveKey + ".backup", previous);
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(snapshot));
            PlayerPrefs.Save();
            saved = true;
            if (announce) msg = "Đã lưu tiến độ thung lũng.";
        }
        catch (Exception e)
        {
            saved = false;
            msg = "Không thể lưu tiến độ. Thử lại từ menu.";
            Debug.LogWarning(e.Message);
        }
    }

    bool LoadValley()
    {
        var state = ParseValley(PlayerPrefs.GetString(SaveKey));
        if (state == null)
        {
            state = ParseValley(PlayerPrefs.GetString(SaveKey + ".backup"));
            if (state != null) msg = "Đã khôi phục bản lưu dự phòng.";
        }
        if (state == null)
        {
            if (PlayerPrefs.HasKey(SaveKey)) msg = "Bản lưu không đọc được. Đã mở vườn mới.";
            return false;
        }

        day = state.day;
        coins = state.coins;
        energy = state.energy;
        hp = state.hp;
        water = state.water;
        shipment = state.shipment;
        ore = state.ore;
        gel = state.gel;
        wood = state.wood;
        soup = state.soup;
        grilledFish = state.grilledFish;
        torches = state.torches;
        minute = state.minute;
        lit = state.lit;
        relaxed = state.relaxed;
        SetFarmerAppearance(state.useFemaleFarmer);
        Array.Copy(state.crops, crop, crop.Length);
        Array.Copy(state.growth, growth, growth.Length);
        Array.Copy(state.tilled, tilled, tilled.Length);
        Array.Copy(state.watered, watered, watered.Length);
        Array.Copy(state.seeds, seeds, seeds.Length);
        Array.Copy(state.produce, produce, produce.Length);
        Array.Copy(state.fish, fish, fish.Length);
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].hp = state.enemyHp[i];
            enemies[i].art.enabled = enemies[i].hp > 0;
        }
        saved = true;
        return true;
    }

    static ValleySave ParseValley(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        ValleySave state;
        try { state = JsonUtility.FromJson<ValleySave>(json); }
        catch (ArgumentException) { return null; }

        if (state == null || state.version != 1 || state.day < 1 || state.coins < 0
            || state.energy < 0 || state.energy > DailyEnergy || state.hp < 1 || state.hp > 100
            || state.water < 0 || state.water > 20 || !(state.minute >= 360 && state.minute < 1440)
            || state.shipment < 0 || state.ore < 0 || state.gel < 0 || state.wood < 0
            || state.soup < 0 || state.grilledFish < 0 || state.torches < 0
            || state.crops?.Length != W * H || state.tilled?.Length != W * H || state.watered?.Length != W * H
            || !ValidCounts(state.growth, W * H) || !ValidCounts(state.seeds, Crops.Length)
            || !ValidCounts(state.produce, Crops.Length) || !ValidCounts(state.fish, FishNames.Length)
            || !ValidCounts(state.enemyHp, 2) || state.enemyHp[0] > 30 || state.enemyHp[1] > 50)
            return null;

        for (int i = 0; i < state.crops.Length; i++)
        {
            int id = state.crops[i];
            if (id < -1 || id >= Crops.Length) return null;
            if (id >= 0 && (!state.tilled[i] || state.growth[i] > Crops[id].growDays)) return null;
        }
        return state;
    }

    static bool ValidCounts(int[] counts, int length) =>
        counts?.Length == length && Array.TrueForAll(counts, count => count >= 0);
}
