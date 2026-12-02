using System.Collections.Generic;
using UnityEngine;

public class InstancedBoxRenderer
{
    private const int MaxBatchSize = 1023;

    private readonly Mesh mesh;
    private readonly Material material;
    private readonly Matrix4x4[] batch = new Matrix4x4[MaxBatchSize];

    public InstancedBoxRenderer(Mesh mesh, Material material)
    {
        this.mesh = mesh;
        this.material = material;
    }

    public void Render(List<Matrix4x4> matrices)
    {
        for (int i = 0; i < matrices.Count; i += MaxBatchSize)
        {
            int count = Mathf.Min(MaxBatchSize, matrices.Count - i);
            for (int j = 0; j < count; j++)
            {
                batch[j] = matrices[i + j];
            }
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, count);
        }
    }

    public void RenderWithCulling(List<Matrix4x4> matrices, Camera camera, float minDot)
    {
        if (camera == null)
        {
            Render(matrices);
            return;
        }

        Vector3 camPos = camera.transform.position;
        Vector3 camForward = camera.transform.forward;

        for (int i = 0; i < matrices.Count; i += MaxBatchSize)
        {
            int count = Mathf.Min(MaxBatchSize, matrices.Count - i);
            for (int j = 0; j < count; j++)
            {
                Matrix4x4 m = matrices[i + j];
                Vector3 pos = m.GetPosition();
                Vector3 halfExtents = m.lossyScale * 0.5f;

                Vector3 closestPoint = new Vector3(
                    Mathf.Clamp(camPos.x, pos.x - halfExtents.x, pos.x + halfExtents.x),
                    Mathf.Clamp(camPos.y, pos.y - halfExtents.y, pos.y + halfExtents.y),
                    Mathf.Clamp(camPos.z, pos.z - halfExtents.z, pos.z + halfExtents.z)
                );

                Vector3 toTarget = closestPoint - camPos;
                float sqrMag = toTarget.sqrMagnitude;

                bool inRange = true;
                if (sqrMag > 0.0001f)
                {
                    Vector3 dirToTarget = toTarget / Mathf.Sqrt(sqrMag);
                    float dot = Vector3.Dot(dirToTarget, camForward);
                    inRange = dot >= minDot;
                }

                batch[j] = inRange
                    ? m
                    : Matrix4x4.TRS(pos, m.rotation, Vector3.zero);
            }
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, count);
        }
    }
}