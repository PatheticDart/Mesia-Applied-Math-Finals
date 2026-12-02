using UnityEngine;

public static class DiamondMeshBuilder
{
    public static Mesh Build(float width = 1f, float height = 1f, float depth = 1f)
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralDiamond";

        float hw = width * 0.5f;
        float hh = height * 0.5f;
        float hd = depth * 0.5f;

        Vector3 topApex = new Vector3(0f, hh, 0f);
        Vector3 botApex = new Vector3(0f, -hh, 0f);
        Vector3 fl = new Vector3(-hw, 0f, -hd);
        Vector3 fr = new Vector3(hw, 0f, -hd);
        Vector3 br = new Vector3(hw, 0f, hd);
        Vector3 bl = new Vector3(-hw, 0f, hd);

        Vector3[] vertices = new Vector3[24]
        {
            topApex, fr, fl,
            topApex, br, fr,
            topApex, bl, br,
            topApex, fl, bl,

            botApex, fl, fr,
            botApex, fr, br,
            botApex, br, bl,
            botApex, bl, fl
        };

        int[] triangles = new int[24];
        for (int i = 0; i < 24; i++)
        {
            triangles[i] = i;
        }

        Vector2[] uvs = new Vector2[24];
        for (int i = 0; i < 24; i += 3)
        {
            uvs[i] = new Vector2(0.5f, 1f);
            uvs[i + 1] = new Vector2(1f, 0f);
            uvs[i + 2] = new Vector2(0f, 0f);
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}