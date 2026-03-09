using UnityEngine;
using System.IO;

public class TextureGenerator : MonoBehaviour
{
    [ContextMenu("Generate All Textures")]
    public void GenerateAllTextures()
    {
        string path = "Assets/Resources/Sprites";
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        GenerateCellBackground(path);
        GenerateCellRevealed(path);
        GenerateMine(path);
        GenerateFlag(path);
        GenerateQuestion(path);
        GenerateHighlight(path);
        GenerateSmileyNormal(path);
        GenerateSmileyPressed(path);
        GenerateSmileyWin(path);
        GenerateSmileyLose(path);

#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif
        Debug.Log("All textures generated!");
    }

    private void GenerateCellBackground(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.88f, 0.88f, 0.88f);
        }
        tex.SetPixels(pixels);
        tex.Apply();
        SaveTexture(tex, path + "/CellBackground.png");
    }

    private void GenerateCellRevealed(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.75f, 0.75f, 0.75f);
        }
        tex.SetPixels(pixels);
        tex.Apply();
        SaveTexture(tex, path + "/CellRevealed.png");
    }

    private void GenerateMine(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color clear = new Color(0, 0, 0, 0);
        Color black = Color.black;

        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                tex.SetPixel(x, y, clear);
            }
        }

        // Draw circle
        for (int x = 6; x <= 26; x++)
        {
            for (int y = 6; y <= 26; y++)
            {
                float dx = x - 16;
                float dy = y - 16;
                if (dx * dx + dy * dy <= 100)
                {
                    tex.SetPixel(x, y, black);
                }
            }
        }

        // Draw spikes
        DrawLine(tex, 16, 2, 16, 30, black);
        DrawLine(tex, 2, 16, 30, 16, black);
        DrawLine(tex, 5, 5, 27, 27, black);
        DrawLine(tex, 27, 5, 5, 27, black);

        tex.Apply();
        SaveTexture(tex, path + "/Mine.png");
    }

    private void GenerateFlag(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color clear = new Color(0, 0, 0, 0);
        Color red = Color.red;
        Color brown = new Color(0.55f, 0.27f, 0.07f);

        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                tex.SetPixel(x, y, clear);
            }
        }

        // Draw flag pole
        for (int y = 4; y <= 28; y++)
        {
            tex.SetPixel(6, y, brown);
            tex.SetPixel(7, y, brown);
        }

        // Draw flag triangle
        for (int y = 4; y <= 20; y++)
        {
            int width = (20 - y) / 2;
            for (int x = 8; x <= 8 + width; x++)
            {
                tex.SetPixel(x, y, red);
            }
        }

        tex.Apply();
        SaveTexture(tex, path + "/Flag.png");
    }

    private void GenerateQuestion(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color yellow = Color.yellow;

        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                tex.SetPixel(x, y, new Color(0, 0, 0, 0));
            }
        }

        // Simple question mark representation
        for (int x = 10; x <= 22; x++)
        {
            for (int y = 10; y <= 22; y++)
            {
                if ((x == 10 || x == 22) && y > 14 && y < 20)
                    tex.SetPixel(x, y, yellow);
                if (y == 20 && x >= 10 && x <= 22)
                    tex.SetPixel(x, y, yellow);
                if (y == 14 && x >= 14 && x <= 18)
                    tex.SetPixel(x, y, yellow);
                if (x == 16 && y >= 10 && y <= 14)
                    tex.SetPixel(x, y, yellow);
            }
        }
        tex.SetPixel(16, 8, yellow);

        tex.Apply();
        SaveTexture(tex, path + "/Question.png");
    }

    private void GenerateHighlight(string path)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color highlight = new Color(1, 1, 1, 0.4f);

        for (int i = 0; i < 32 * 32; i++)
        {
            tex.SetPixel(i % 32, i / 32, highlight);
        }

        tex.Apply();
        SaveTexture(tex, path + "/Highlight.png");
    }

    private void GenerateSmileyNormal(string path)
    {
        Texture2D tex = GenerateSmileyBase();
        Color black = Color.black;

        // Eyes
        DrawCircle(tex, 10, 22, 2, black);
        DrawCircle(tex, 22, 22, 2, black);

        // Smile
        for (int x = 10; x <= 22; x++)
        {
            int y = 10 - Mathf.RoundToInt(Mathf.Sin((x - 10) * Mathf.PI / 12) * 3);
            tex.SetPixel(x, y, black);
            tex.SetPixel(x, y + 1, black);
        }

        tex.Apply();
        SaveTexture(tex, path + "/SmileyNormal.png");
    }

    private void GenerateSmileyPressed(string path)
    {
        Texture2D tex = GenerateSmileyBase();
        Color black = Color.black;

        // Eyes
        DrawCircle(tex, 10, 22, 2, black);
        DrawCircle(tex, 22, 22, 2, black);

        // O mouth
        for (int x = 14; x <= 18; x++)
        {
            for (int y = 8; y <= 12; y++)
            {
                float dx = x - 16;
                float dy = y - 10;
                if (dx * dx + dy * dy <= 5)
                {
                    tex.SetPixel(x, y, black);
                }
            }
        }

        tex.Apply();
        SaveTexture(tex, path + "/SmileyPressed.png");
    }

    private void GenerateSmileyWin(string path)
    {
        Texture2D tex = GenerateSmileyBase();
        Color black = Color.black;

        // Sunglasses
        for (int x = 6; x <= 14; x++)
        {
            for (int y = 18; y <= 24; y++)
            {
                tex.SetPixel(x, y, black);
            }
        }
        for (int x = 18; x <= 26; x++)
        {
            for (int y = 18; y <= 24; y++)
            {
                tex.SetPixel(x, y, black);
            }
        }
        for (int x = 14; x <= 18; x++)
        {
            tex.SetPixel(x, 21, black);
        }

        // Smile
        for (int x = 10; x <= 22; x++)
        {
            int y = 10 - Mathf.RoundToInt(Mathf.Sin((x - 10) * Mathf.PI / 12) * 3);
            tex.SetPixel(x, y, black);
            tex.SetPixel(x, y + 1, black);
        }

        tex.Apply();
        SaveTexture(tex, path + "/SmileyWin.png");
    }

    private void GenerateSmileyLose(string path)
    {
        Texture2D tex = GenerateSmileyBase();
        Color black = Color.black;

        // X eyes
        DrawLine(tex, 8, 24, 12, 20, black);
        DrawLine(tex, 12, 24, 8, 20, black);
        DrawLine(tex, 20, 24, 24, 20, black);
        DrawLine(tex, 24, 24, 20, 20, black);

        // Frown
        for (int x = 10; x <= 22; x++)
        {
            int y = 6 + Mathf.RoundToInt(Mathf.Sin((x - 10) * Mathf.PI / 12) * 3);
            tex.SetPixel(x, y, black);
            tex.SetPixel(x, y + 1, black);
        }

        tex.Apply();
        SaveTexture(tex, path + "/SmileyLose.png");
    }

    private Texture2D GenerateSmileyBase()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color yellow = new Color(1, 1, 0, 1);
        Color black = Color.black;

        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float dx = x - 16;
                float dy = y - 16;
                if (dx * dx + dy * dy <= 225)
                {
                    tex.SetPixel(x, y, yellow);
                }
                else
                {
                    tex.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
        }

        // Border
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float dx = x - 16;
                float dy = y - 16;
                float dist = dx * dx + dy * dy;
                if (dist <= 256 && dist >= 200)
                {
                    tex.SetPixel(x, y, black);
                }
            }
        }

        return tex;
    }

    private void DrawLine(Texture2D tex, int x1, int y1, int x2, int y2, Color color)
    {
        int dx = Mathf.Abs(x2 - x1);
        int dy = Mathf.Abs(y2 - y1);
        int sx = x1 < x2 ? 1 : -1;
        int sy = y1 < y2 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            tex.SetPixel(x1, y1, color);
            if (x1 == x2 && y1 == y2) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x1 += sx; }
            if (e2 < dx) { err += dx; y1 += sy; }
        }
    }

    private void DrawCircle(Texture2D tex, int cx, int cy, int radius, Color color)
    {
        for (int x = cx - radius; x <= cx + radius; x++)
        {
            for (int y = cy - radius; y <= cy + radius; y++)
            {
                float dx = x - cx;
                float dy = y - cy;
                if (dx * dx + dy * dy <= radius * radius)
                {
                    tex.SetPixel(x, y, color);
                }
            }
        }
    }

    private void SaveTexture(Texture2D tex, string path)
    {
        byte[] bytes = tex.EncodeToPNG();
        File.WriteAllBytes(path, bytes);
        DestroyImmediate(tex);
    }
}
