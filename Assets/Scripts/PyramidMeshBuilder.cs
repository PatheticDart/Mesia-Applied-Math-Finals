using UnityEngine;

public static class PyramidMeshBuilder
{
    public static Mesh Build(float width = 1f, float height = 1f, float depth = 1f)
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralPyramid";

        float hw = width * 0.5f;
        float hh = height * 0.5f;
        float hd = depth * 0.5f;

        Vector3 apex = new Vector3(0f, hh, 0f);
        Vector3 blFront = new Vector3(-hw, -hh, -hd);
        Vector3 brFront = new Vector3(hw, -hh, -hd);
        Vector3 brBack = new Vector3(hw, -hh, hd);
        Vector3 blBack = new Vector3(-hw, -hh, hd);

        Vector3[] vertices = new Vector3[16]
        {
            // Front face (-Z)
            apex, brFront, blFront,
            // Right face (+X)
            apex, brBack, brFront,
            // Back face (+Z)
            apex, blBack, brBack,
            // Left face (-X)
            apex, blFront, blBack,
            // Bottom face (-Y)
            blFront, brFront, brBack, blBack
        };

        int[] triangles = new int[18]
        {
            0, 1, 2,      
            3, 4, 5,      
            6, 7, 8,      
            9, 10, 11,    
            12, 13, 14,
            12, 14, 15
        };

        Vector2[] uvs = new Vector2[16]
        {
            new Vector2(0.5f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f),
            new Vector2(0.5f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f),
            new Vector2(0.5f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f),
            new Vector2(0.5f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f),
            
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f)
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}