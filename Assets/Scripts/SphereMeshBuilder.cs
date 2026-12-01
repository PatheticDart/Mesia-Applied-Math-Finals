using UnityEngine;

// Only job: build a UV sphere mesh centered at the origin.
public static class SphereMeshBuilder
{
    public static Mesh Build(float radius = 0.5f, int segments = 20, int rings = 14)
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralSphere";

        int vertexCount = (rings + 1) * (segments + 1);
        Vector3[] vertices = new Vector3[vertexCount];
        Vector3[] normals = new Vector3[vertexCount];
        Vector2[] uvs = new Vector2[vertexCount];

        int index = 0;
        for (int r = 0; r <= rings; r++)
        {
            float v = (float)r / rings;
            float phi = v * Mathf.PI; // 0 (top pole) to PI (bottom pole)

            float y = Mathf.Cos(phi);
            float sinPhi = Mathf.Sin(phi);

            for (int s = 0; s <= segments; s++)
            {
                float u = (float)s / segments;
                float theta = u * Mathf.PI * 2f; // 0 to 2*PI around Y axis

                float x = sinPhi * Mathf.Cos(theta);
                float z = sinPhi * Mathf.Sin(theta);

                Vector3 normal = new Vector3(x, y, z);
                vertices[index] = normal * radius;
                normals[index] = normal;
                uvs[index] = new Vector2(u, 1f - v);
                index++;
            }
        }

        int[] triangles = new int[rings * segments * 6];
        int triIndex = 0;

        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                int current = r * (segments + 1) + s;
                int next = current + segments + 1;

                triangles[triIndex++] = current;
                triangles[triIndex++] = current + 1;
                triangles[triIndex++] = next;

                triangles[triIndex++] = current + 1;
                triangles[triIndex++] = next + 1;
                triangles[triIndex++] = next;
            }
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}