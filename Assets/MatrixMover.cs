using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class MatrixMover : MonoBehaviour
{
    public Material mat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float yAngle;
    private float xAngle;

    private Mesh cubeMesh;
    public int totalAmount = 100;
    public Vector2 randX;
    public Vector2 randY;

    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    private List<Matrix4x4> allMeshes = new();

    private void Start()
    {
        cubeMesh = CreateCubeMesh();

        CreateRandomBoxes();
    }

    void Update()
    {
        if (cubeMesh == null)
            return;
        var BatchSize = 1023;
        for (int i = 0; i < totalAmount; i += BatchSize)
        {
            int n = Mathf.Min(BatchSize, totalAmount - i);
            var batch = new Matrix4x4[n];
            System.Array.Copy(allMeshes.ToArray(), i, batch, 0, batch.Length);
            for (int j = 0; j < batch.Length; j++)
            {
                var matrix = batch[j];
                var pos = matrix.GetPosition();
                var rot = matrix.rotation;
                pos.y += Mathf.Sin(Time.time * 3);
                var scale = matrix.lossyScale;

                batch[j] = Matrix4x4.TRS(pos, rot, scale);
            }
            Graphics.DrawMeshInstanced(cubeMesh, 0, mat, batch, n);
        }
    }

    private void CreateRandomBoxes()
    {
        for (int i = 0; i < totalAmount; i++)
        {
            var position = new Vector3(RandomValue(randX), RandomValue(randY));
            var rot = Quaternion.Euler(0, 0, RandomValue(new Vector2(-360, 360)));
            var scale = Vector3.one * RandomValue(new Vector2(1, 2));
            var matrix = Matrix4x4.TRS(position, rot, scale);
            allMeshes.Add(matrix);
        }
    }

    Mesh CreateCubeMesh()
    {
        var mesh = new Mesh();

        // Create 8 vertices for the cube (corners)
        Vector3[] vertices = new Vector3[8]
        {
            // Bottom face vertices
            new Vector3(0, 0, 0), // Bottom front left - 0
            new Vector3(width, 0, 0), // Bottom front right - 1
            new Vector3(width, 0, depth), // Bottom back right - 2
            new Vector3(0, 0, depth), // Bottom back left - 3
            // Top face vertices
            new Vector3(0, height, 0), // Top front left - 4
            new Vector3(width, height, 0), // Top front right - 5
            new Vector3(width, height, depth), // Top back right - 6
            new Vector3(0, height, depth), // Top back left - 7
        };

        // Triangles for the 6 faces (2 triangles per face)
        int[] triangles = new int[36]
        {
            // Front face triangles (facing -Z)
            0,
            4,
            1,
            1,
            4,
            5,
            // Back face triangles (facing +Z)
            2,
            6,
            3,
            3,
            6,
            7,
            // Left face triangles (facing -X)
            0,
            3,
            4,
            4,
            3,
            7,
            // Right face triangles (facing +X)
            1,
            5,
            2,
            2,
            5,
            6,
            // Bottom face triangles (facing -Y)
            0,
            1,
            3,
            3,
            1,
            2,
            // Top face triangles (facing +Y)
            4,
            7,
            5,
            5,
            7,
            6,
        };

        Vector2[] uvs = new Vector2[8];
        for (int i = 0; i < 8; i++)
        {
            uvs[i] = new Vector2(vertices[i].x / width, vertices[i].z / depth);
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    private float RandomValue(Vector2 amount)
    {
        return Random.Range(amount.x, amount.y);
    }
}