using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public sealed class FigmaVerticalGradient : BaseMeshEffect
{
    public Color topColor = Color.white;
    public Color bottomColor = Color.white;

    public override void ModifyMesh(VertexHelper vertexHelper)
    {
        if (!IsActive())
            return;

        Rect bounds = graphic.rectTransform.rect;
        UIVertex vertex = default(UIVertex);
        for (int i = 0; i < vertexHelper.currentVertCount; i++)
        {
            vertexHelper.PopulateUIVertex(ref vertex, i);
            float gradientPosition = Mathf.InverseLerp(bounds.yMin, bounds.yMax, vertex.position.y);
            Color tint = Color.Lerp(bottomColor, topColor, gradientPosition);
            vertex.color = new Color(
                vertex.color.r * tint.r,
                vertex.color.g * tint.g,
                vertex.color.b * tint.b,
                vertex.color.a * tint.a);
            vertexHelper.SetUIVertex(vertex, i);
        }
    }
}
