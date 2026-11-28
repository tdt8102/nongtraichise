using System;
using UnityEngine;

public sealed class ValleyAmbience : MonoBehaviour
{
    const int StreakCount = 9;
    const int RippleCount = 4;
    readonly SpriteRenderer[] streaks = new SpriteRenderer[StreakCount];
    readonly SpriteRenderer[] ripples = new SpriteRenderer[RippleCount];
    SpriteRenderer pond, lantern, glow;
    Sprite streakSprite, rippleSprite, glowSprite;

    public void Setup(SpriteRenderer pondRenderer, SpriteRenderer lanternRenderer)
    {
        pond = pondRenderer;
        lantern = lanternRenderer;
        streakSprite = MakeMask(16, (x, y) =>
            Mathf.Clamp01((1f - Mathf.Abs(x)) * 2f) * Mathf.Clamp01((1f - Mathf.Abs(y)) * 2f));
        rippleSprite = MakeMask(48, (x, y) =>
            Mathf.Clamp01(1f - Mathf.Abs(Mathf.Sqrt(x * x + y * y) - .82f) * 17f));
        glowSprite = MakeMask(64, (x, y) =>
            Mathf.Pow(Mathf.Max(0f, 1f - x * x - y * y), 2.8f), FilterMode.Bilinear);

        for (int i = 0; i < streaks.Length; i++)
            streaks[i] = AddOverlay(pond, streakSprite, "Dòng thác", 1);
        for (int i = 0; i < ripples.Length; i++)
            ripples[i] = AddOverlay(pond, rippleSprite, "Gợn nước", 1);

        glow = AddOverlay(lantern, glowSprite, "Quầng sáng đèn cổ", 1);
        glow.transform.localPosition = SpritePoint(lantern, .535f, .61f);
        Render(0, false);
    }

    public void Render(float seconds, bool restored)
    {
        for (int i = 0; i < streaks.Length; i++)
        {
            float phase = Mathf.Repeat(seconds * (1.15f + i % 3 * .17f) + i * .137f, 1f);
            float x = .535f + (i % 5) * .012f + phase * .016f;
            var streak = streaks[i];
            streak.transform.localPosition = SpritePoint(pond, x, Mathf.Lerp(.852f, .685f, phase));
            streak.transform.localScale = new Vector3(.023f + (i % 2) * .015f, .16f - phase * .052f, 1);
            streak.color = new Color(.80f, .98f, 1f, Mathf.Sin(phase * Mathf.PI) * .62f);
        }

        for (int i = 0; i < ripples.Length; i++)
        {
            bool nearDock = i < 2;
            float phase = Mathf.Repeat(seconds * (nearDock ? .52f : .76f) + i * .49f, 1f);
            float size = Mathf.Lerp(.16f, nearDock ? .73f : .61f, phase);
            var ripple = ripples[i];
            ripple.transform.localPosition = SpritePoint(pond, nearDock ? .365f : .584f, nearDock ? .365f : .655f);
            ripple.transform.localScale = new Vector3(size, size * .43f, 1);
            ripple.color = new Color(.69f, .97f, .96f, Mathf.Sin(phase * Mathf.PI) * (1f - phase) * .65f);
        }

        glow.enabled = restored;
        if (!restored)
        {
            lantern.color = new Color(.53f, .60f, .60f);
            return;
        }

        float pulse = .5f + .32f * Mathf.Sin(seconds * 3.1f) + .18f * Mathf.Sin(seconds * 6.7f);
        lantern.color = Color.Lerp(new Color(.95f, .92f, .82f), Color.white, pulse);
        float glowSize = Mathf.Lerp(.97f, 1.32f, pulse);
        glow.transform.localScale = new Vector3(glowSize, glowSize, 1);
        glow.color = new Color(1f, .69f, .24f, Mathf.Lerp(.21f, .42f, pulse));
    }

    static Vector3 SpritePoint(SpriteRenderer renderer, float x, float y)
    {
        Bounds bounds = renderer.sprite.bounds;
        return new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, x), Mathf.Lerp(bounds.min.y, bounds.max.y, y));
    }

    static SpriteRenderer AddOverlay(SpriteRenderer parent, Sprite sprite, string label, int layerOffset)
    {
        var overlay = new GameObject(label).AddComponent<SpriteRenderer>();
        overlay.transform.SetParent(parent.transform, false);
        overlay.sprite = sprite;
        overlay.sortingLayerID = parent.sortingLayerID;
        overlay.sortingOrder = parent.sortingOrder + layerOffset;
        return overlay;
    }

    static Sprite MakeMask(int size, Func<float, float, float> alpha, FilterMode filter = FilterMode.Point)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = filter, wrapMode = TextureWrapMode.Clamp
        };
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = (x + .5f) * 2f / size - 1f;
            float v = (y + .5f) * 2f / size - 1f;
            pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha(u, v) * 255f));
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size, 0, SpriteMeshType.FullRect);
    }

    void OnDestroy()
    {
        foreach (var streak in streaks)
            if (streak != null) Destroy(streak.gameObject);
        foreach (var ripple in ripples)
            if (ripple != null) Destroy(ripple.gameObject);
        if (glow != null) Destroy(glow.gameObject);
        ReleaseMask(streakSprite);
        ReleaseMask(rippleSprite);
        ReleaseMask(glowSprite);
    }

    static void ReleaseMask(Sprite sprite)
    {
        if (sprite == null) return;
        Destroy(sprite.texture);
        Destroy(sprite);
    }
}
