using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>Draws rounded panels and circular lights as geometry, without another image texture.</summary>
    public sealed class SolidShape : Image
    {
        public bool circular;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect bounds = GetPixelAdjustedRect();
            Vector2 center = bounds.center;
            mesh.AddVert(center, color, new Vector2(.5f, .5f));
            const int segments = 32;
            float radius = Mathf.Min(14, Mathf.Min(bounds.width, bounds.height) / 2);
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2 / segments;
                Vector2 point;
                if (circular)
                    point = center + new Vector2(Mathf.Cos(angle) * bounds.width / 2, Mathf.Sin(angle) * bounds.height / 2);
                else
                {
                    int corner = Mathf.Min(3, i / 8);
                    Vector2 cornerCenter = new Vector2(corner == 0 || corner == 3 ? bounds.xMax - radius : bounds.xMin + radius,
                        corner < 2 ? bounds.yMax - radius : bounds.yMin + radius);
                    point = cornerCenter + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                }
                mesh.AddVert(point, color, new Vector2(.5f, .5f));
                if (i > 0)
                    mesh.AddTriangle(0, i, i + 1);
            }
            mesh.AddTriangle(0, segments + 1, 1);
        }
    }
}
