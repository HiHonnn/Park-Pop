using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // Các biểu tượng không có trong CarMatchRound. Cùng mask với thẻ khi cuộn.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class HudIcon : MaskableGraphic
    {
        internal enum Shape { Star, Lock, Back, Clock, Speaker, Muted }
        internal Shape Symbol;
        private Color32 starOutline;

        internal void SetRating(bool earned)
        {
            color = earned ? HudElements.Gold : HudElements.Cream;
            starOutline = earned ? new Color32(146, 86, 12, 255) : new Color32(70, 88, 108, 255);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float radius = rectTransform.rect.width / 2;
            void Triangle(Vector2 a, Vector2 b, Vector2 c, Color32? tint = null)
            {
                int offset = mesh.currentVertCount;
                Color32 fill = tint ?? (Color32)color;
                mesh.AddVert(a * radius, fill, Vector2.zero);
                mesh.AddVert(b * radius, fill, Vector2.zero);
                mesh.AddVert(c * radius, fill, Vector2.zero);
                mesh.AddTriangle(offset, offset + 1, offset + 2);
            }
            void Bar(float x, float y, float w, float h)
            {
                var a = new Vector2(x, y);
                var b = new Vector2(x, y + h);
                var c = new Vector2(x + w, y + h);
                var d = new Vector2(x + w, y);
                Triangle(a, b, c);
                Triangle(c, d, a);
            }

            if (Symbol == Shape.Back)
            {
                Triangle(Vector2.left, new Vector2(.04f, .85f), new Vector2(.04f, -.85f));
                Bar(0, -.22f, .95f, .44f);
            }
            else if (Symbol == Shape.Speaker || Symbol == Shape.Muted)
            {
                Bar(-.96f, -.36f, .45f, .72f);
                var top = new Vector2(0, .84f);
                var join = new Vector2(-.51f, .36f);
                var bottomJoin = new Vector2(-.51f, -.36f);
                Triangle(join, top, -top);
                Triangle(join, -top, bottomJoin);
                if (Symbol == Shape.Muted)
                {
                    void Slash(float half, Color32 tint)
                    {
                        var end = new Vector2(.82f, -.82f);
                        var edge = new Vector2(half, half);
                        Triangle(-end - edge, -end + edge, end + edge, tint);
                        Triangle(end + edge, end - edge, -end - edge, tint);
                    }
                    Slash(.17f, HudElements.Cream);
                    Slash(.09f, new Color32(194, 43, 53, 255));
                }
                else
                {
                    void Wave(float outer)
                    {
                        float inner = outer - .19f;
                        Vector2 a = Vector2.zero;
                        for (int i = -4; i <= 4; i++)
                        {
                            float angle = i * Mathf.PI / 14f;
                            var b = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                            if (i > -4)
                            {
                                Triangle(a * inner, b * inner, b * outer);
                                Triangle(b * outer, a * outer, a * inner);
                            }
                            a = b;
                        }
                    }
                    Wave(.55f);
                    Wave(1f);
                }
            }
            else if (Symbol == Shape.Clock)
            {
                Vector2 a = Vector2.up;
                for (int i = 1; i <= 32; i++)
                {
                    float angle = i * Mathf.PI / 16;
                    Vector2 b = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                    Triangle(a, b, b * .8f);
                    Triangle(a, b * .8f, a * .8f);
                    a = b;
                }
                Bar(-.09f, -.09f, .18f, .67f);
                Bar(0, -.09f, .47f, .18f);
            }
            else if (Symbol == Shape.Lock)
            {
                Bar(-.78f, -.85f, 1.56f, 1.08f);
                Bar(-.53f, .23f, .25f, .49f);
                Bar(.28f, .23f, .25f, .49f);
                Bar(-.53f, .72f, 1.06f, .22f);
            }
            else if (starOutline.a != 0)
            {
                // Tách đỉnh của viền và lòng sao để không nội suy lẫn màu.
                // Mỗi tia gồm hai đỉnh trùng nhau ở mép trong và một đỉnh ngoài.
                // Hai đỉnh dưới cách tâm 0,809 bán kính. Căn giữa cả hình theo chiều dọc.
                Vector2 center = Vector2.down * (.0955f * radius);
                mesh.AddVert(center, color, Vector2.zero);
                for (int i = 0; i < 10; i++)
                {
                    float angle = i * Mathf.PI / 5f;
                    Vector2 ray = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle))
                        * (i % 2 == 0 ? radius : .49f * radius);
                    Vector2 inner = center + ray * .76f;
                    mesh.AddVert(inner, color, Vector2.zero);
                    mesh.AddVert(inner, starOutline, Vector2.zero);
                    mesh.AddVert(center + ray, starOutline, Vector2.zero);
                }
                for (int i = 0; i < 10; i++)
                {
                    int a = 1 + 3 * i;
                    int b = 1 + 3 * ((i + 1) % 10);
                    mesh.AddTriangle(0, a, b);
                    mesh.AddTriangle(a + 1, a + 2, b + 2);
                    mesh.AddTriangle(a + 1, b + 2, b + 1);
                }
            }
            else
            {
                Vector2 point = Vector2.up;
                for (int i = 1; i <= 10; i++)
                {
                    float angle = i * Mathf.PI / 5f;
                    Vector2 next = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (i % 2 == 0 ? 1f : .49f);
                    Triangle(Vector2.zero, point, next);
                    point = next;
                }
            }
        }
    }
}
