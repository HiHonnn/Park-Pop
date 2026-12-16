using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // Hình tạm trong khung 2:1. Thay component này bằng Image với StartHero ở UPG-V.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StartHeroPreview : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float scale = rectTransform.rect.width / 560f;
            var ink = new Color32(44, 53, 77, 255);
            var cream = new Color32(255, 243, 204, 255);
            var shadow = new Color32(25, 36, 58, 90);

            void Box(float x, float y, float w, float h, float radius, Color32 fill)
            {
                int first = mesh.currentVertCount;
                mesh.AddVert(new Vector3(x, y) * scale, fill, Vector2.zero);
                const int steps = 6;
                for (int i = 0; i < 4; i++)
                {
                    float cx = x + (i == 0 || i == 3 ? 1 : -1) * (w / 2 - radius);
                    float cy = y + (i < 2 ? 1 : -1) * (h / 2 - radius);
                    for (int j = 0; j <= steps; j++)
                    {
                        float a = (i + j / (float)steps) * Mathf.PI / 2;
                        var p = new Vector3(cx + radius * Mathf.Cos(a), cy + radius * Mathf.Sin(a));
                        mesh.AddVert(p * scale, fill, Vector2.zero);
                    }
                }
                int count = mesh.currentVertCount - first - 1;
                for (int i = 0; i < count; i++)
                    mesh.AddTriangle(first, first + 1 + (i + 1) % count, first + 1 + i);
            }

            void Car(float x, float y, Color32 paint, Color32 trim)
            {
                Box(x, y - 7, 164, 89, 26, shadow);
                for (int side = -1; side <= 1; side += 2)
                {
                    Box(x - 47, y + side * 38, 36, 16, 6, ink);
                    Box(x + 47, y + side * 38, 36, 16, 6, ink);
                }
                Box(x, y, 160, 80, 23, trim);
                Box(x, y + 5, 160, 72, 21, paint);
                Box(x - 9, y + 4, 99, 60, 16, ink);
                Box(x - 9, y + 6, 94, 52, 14, new Color32(138, 201, 225, 255));
                Box(x - 14, y + 5, 57, 61, 10, trim);
                Box(x - 14, y + 8, 57, 55, 10, paint);
                Box(x - 14, y + 31, 43, 4, 2, new Color32(255, 255, 255, 125));
                Box(x + 73, y + 23, 10, 16, 5, cream);
                Box(x + 73, y - 15, 10, 16, 5, cream);
            }

            Box(0, -8, 548, 248, 84, shadow);
            Box(0, 0, 548, 248, 84, cream);
            Box(0, 0, 532, 232, 76, new Color32(76, 86, 112, 255));
            for (int i = -4; i <= 4; i++)
                Box(i * 56, 0, 32, 7, 3, cream);
            Car(-77, 58, new Color32(255, 92, 86, 255), new Color32(181, 50, 61, 255));
            Car(77, -58, new Color32(69, 151, 255, 255), new Color32(34, 83, 182, 255));
        }
    }
}
