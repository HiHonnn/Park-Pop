using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // CarMatchRound có độ rộng chữ số khác nhau. Giữ Text nguyên vẹn cho QA
    // và căn mỗi glyph vào một ô cố định khi UGUI dựng lại mesh.
    internal sealed class ClockDigits : BaseMeshEffect
    {
        public override void ModifyMesh(VertexHelper mesh)
        {
            var label = (Text)graphic;
            int count = label.text.Length;
            if (!IsActive() || count == 0 || mesh.currentVertCount != count * 4)
                return;
            float slot = Mathf.Min(label.fontSize * .59f, label.rectTransform.rect.width / count);
            UIVertex vertex = default;
            for (int i = 0; i < count; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i * 4);
                float left = vertex.position.x;
                mesh.PopulateUIVertex(ref vertex, i * 4 + 2);
                float shift = (i - (count - 1) * .5f) * slot - (left + vertex.position.x) * .5f;
                for (int j = 0; j < 4; j++)
                {
                    int index = i * 4 + j;
                    mesh.PopulateUIVertex(ref vertex, index);
                    vertex.position.x += shift;
                    mesh.SetUIVertex(vertex, index);
                }
            }
        }
    }
}
