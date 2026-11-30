using UnityEngine;
using UnityEngine.UI;

public sealed class CircleGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vertexHelper)
    {
        vertexHelper.Clear();
        const int segments = 48;
        var rect = rectTransform.rect;
        var center = rect.center;
        float radiusX = rect.width * .5f;
        float radiusY = rect.height * .5f;

        vertexHelper.AddVert(center, color, new Vector2(.5f, .5f));
        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;
            float x = Mathf.Cos(angle);
            float y = Mathf.Sin(angle);
            vertexHelper.AddVert(
                new Vector3(center.x + x * radiusX, center.y + y * radiusY),
                color,
                new Vector2(.5f + x * .5f, .5f + y * .5f));
        }

        for (int i = 0; i < segments; i++)
            vertexHelper.AddTriangle(0, i + 1, (i + 1) % segments + 1);
    }
}
