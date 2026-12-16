using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace CarMatch.Editor.Art
{
    internal static class TrafficSprites
    {
        private static readonly Color Ink = new Color32(32, 44, 70, 255);

        public static void Generate(string folder, Action<string> requireFreePath)
        {
            Write("ButtonFrame", 96, Button, new Vector4(34, 36, 34, 32));
            Write("TrafficWarning", 128, Warning);
            Write("TrafficStop", 128, Stop);
            Write("TrafficRing", 128, p => Abs(p.magnitude - 57) <= 5 ? Color.white : Color.clear);

            void Write(string name, int height, Func<Vector2, Color> sample, Vector4 border = default)
            {
                string path = $"{folder}/{name}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(path)) return;
                requireFreePath(path);
                const int width = 128;
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                try
                {
                    // Lấy mẫu 4×4, giữ RGB độc lập với alpha ở mép trong suốt.
                    for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        Color sum = Color.clear;
                        for (int j = 0; j < 4; j++)
                        for (int i = 0; i < 4; i++)
                            sum += sample(new Vector2(x - width / 2 + (i + .5f) / 4,
                                y - height / 2 + (j + .5f) / 4));
                        if (sum.a > 0)
                            sum = new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, sum.a / 16);
                        texture.SetPixel(x, y, sum);
                    }
                    texture.Apply();
                    File.WriteAllBytes(path, texture.EncodeToPNG());
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(texture);
                }

                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.spritePixelsPerUnit = 100;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                settings.spritePivot = new Vector2(.5f, .5f);
                settings.spriteBorder = border;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
                if (!AssetDatabase.LoadAssetAtPath<Sprite>(path))
                    throw new IOException($"Không nhập được sprite {path}.");
            }
        }

        // Khoảng cách có dấu đến hình chữ nhật bo góc.
        private static float Box(Vector2 p, float w, float h, float radius)
        {
            float x = Abs(p.x) - w + radius, y = Abs(p.y) - h + radius;
            return new Vector2(Max(0, x), Max(0, y)).magnitude + Min(0, Max(x, y)) - radius;
        }

        private static Color Button(Vector2 p)
        {
            // Mặt trắng để Image.color quyết định màu. Cùng biên dạng cho bóng thấp 5 px.
            float edge = Box(p - Vector2.up * 2.5f, 63, 44, 28);
            if (edge > 0)
                return Box(p + Vector2.up * 2.5f, 63, 44, 28) <= 0
                    ? new Color(.55f, .52f, .56f) : Color.clear;
            if (edge > -2) return new Color(.78f, .76f, .77f);
            if (edge > -5 && p.y < -12) return new Color(.92f, .91f, .90f);
            return Color.white;
        }

        private static Color Warning(Vector2 p)
        {
            // Đối xứng theo trục Y, bo ba góc bằng khoảng cách đến cạnh gần nhất.
            float dx = Abs(p.x);
            float y = Clamp((51 - p.y + .56f * dx) / (1 + .56f * .56f), 0, 93);
            float distance = new Vector2(dx - .56f * y, p.y - 51 + y).magnitude;
            if (p.y < -42) distance = new Vector2(Max(0, dx - .56f * 93), p.y + 42).magnitude;
            else if (dx < .56f * (51 - p.y)) distance = -Min(distance, p.y + 42);
            if (distance > 9) return Color.clear;
            if (distance > -1) return Ink;
            if (Box(p - Vector2.up * 4, 7, 19, 5) <= 0 || (p + Vector2.up * 28).sqrMagnitude <= 64)
                return Ink;
            return new Color32(255, 210, 54, 255);
        }

        private static Color Stop(Vector2 p)
        {
            float x = Abs(p.x), y = Abs(p.y);
            float edge = Max(Max(x, y), (x + y) * .70710678f);
            if (edge > 58) return Color.clear;
            if (edge > 51) return Ink;
            if (edge > 46 || Box(p, 34, 10, 4) <= 0) return Color.white;
            return new Color32(226, 42, 57, 255);
        }
    }
}
