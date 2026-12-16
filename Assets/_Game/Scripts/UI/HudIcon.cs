using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // Các biểu tượng không có trong CarMatchRound. Cùng mask với thẻ khi cuộn.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class HudIcon : MaskableGraphic
    {
        internal enum Shape { Star, Lock, Back, Clock }
        internal Shape Symbol;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float radius = rectTransform.rect.width / 2;
            void Triangle(Vector2 a, Vector2 b, Vector2 c)
            {
                int offset = mesh.currentVertCount;
                mesh.AddVert(a * radius, color, Vector2.zero);
                mesh.AddVert(b * radius, color, Vector2.zero);
                mesh.AddVert(c * radius, color, Vector2.zero);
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
