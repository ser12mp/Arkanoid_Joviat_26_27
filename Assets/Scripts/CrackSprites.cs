using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Genera per codi els sprites d'esquerdes que es dibuixen sobre els bricks danyats.
/// Cada nivell de dany afegeix més esquerdes a les del nivell anterior.
/// </summary>
public static class CrackSprites
{
    private const int Width = 96;
    private const int Height = 32;
    private static readonly Color32 CrackColor = new Color32(20, 10, 10, 220);

    private static readonly Dictionary<int, Sprite> cache = new Dictionary<int, Sprite>();

    public static Sprite Get(int damageLevel)
    {
        damageLevel = Mathf.Max(1, damageLevel);
        if (cache.TryGetValue(damageLevel, out Sprite sprite) && sprite != null) return sprite;

        Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
        };

        Color32[] pixels = new Color32[Width * Height];
        // Llavor fixa: les esquerdes del nivell N inclouen les del nivell N-1.
        System.Random random = new System.Random(1234);
        int cracks = damageLevel * 4;
        for (int i = 0; i < cracks; i++) DrawCrack(pixels, random);

        texture.SetPixels32(pixels);
        texture.Apply();

        sprite = Sprite.Create(texture, new Rect(0, 0, Width, Height), new Vector2(0.5f, 0.5f), Width);
        cache[damageLevel] = sprite;
        return sprite;
    }

    /// <summary>Línia trencada que surt d'un punt aleatori i avança fent zig-zag.</summary>
    private static void DrawCrack(Color32[] pixels, System.Random random)
    {
        float x = random.Next(8, Width - 8);
        float y = random.Next(4, Height - 4);
        double angle = random.NextDouble() * Mathf.PI * 2;
        int length = random.Next(18, 36);

        for (int step = 0; step < length; step++)
        {
            angle += (random.NextDouble() - 0.5) * 1.2;
            x += Mathf.Cos((float)angle);
            y += Mathf.Sin((float)angle) * 0.6f;
            // Traç de 2x2 píxels perquè es vegi bé un cop escalat.
            SetPixel(pixels, (int)x, (int)y);
            SetPixel(pixels, (int)x + 1, (int)y);
            SetPixel(pixels, (int)x, (int)y + 1);
            SetPixel(pixels, (int)x + 1, (int)y + 1);
        }
    }

    private static void SetPixel(Color32[] pixels, int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        pixels[y * Width + x] = CrackColor;
    }
}
