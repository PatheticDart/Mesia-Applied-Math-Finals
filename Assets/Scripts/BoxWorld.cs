using System.Collections.Generic;
using UnityEngine;

public enum PowerupType
{
    Fireball,
    ExtraLife,
    Invincibility
}

public class PowerupEntity
{
    public int Id;
    public PowerupType Type;
    public Vector3 Position;
    public Matrix4x4 Matrix;
}

public class FireballProjectile
{
    public int Id;
    public Vector3 Position;
    public float Direction;
    public float Speed;
    public float Scale;
    public float Lifetime;
    public Matrix4x4 Matrix;
}

// Holds every entity in the world, keeping render matrices and CollisionManager entries in sync.
public class BoxWorld
{
    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public int PlayerId { get; private set; } = -1;

    public List<PowerupEntity> Powerups { get; } = new List<PowerupEntity>();
    public List<FireballProjectile> Fireballs { get; } = new List<FireballProjectile>();

    public List<Matrix4x4> FireballPowerupMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> ExtraLifeMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> InvincibilityMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> ActiveFireballMatrices { get; } = new List<Matrix4x4>();

    private readonly float width;
    private readonly float height;
    private readonly float depth;
    private int playerMatrixIndex = -1;

    public BoxWorld(float width, float height, float depth)
    {
        this.width = width;
        this.height = height;
        this.depth = depth;
    }

    public void CreatePlayer(Vector3 position)
    {
        PlayerId = AddBox(position, Quaternion.identity, Vector3.one, ScaledSize(Vector3.one), isPlayer: true, ColliderTag.Solid);
        playerMatrixIndex = Matrices.Count - 1;
    }

    public void CreateGround(Vector3 position, float groundWidth, float groundDepth)
    {
        Vector3 scale = new Vector3(groundWidth, 1f, groundDepth);
        AddBox(position, Quaternion.identity, scale, ScaledSize(scale), isPlayer: false, ColliderTag.Solid);
    }

    public void AddObstacle(Vector3 position, Vector3 scale)
    {
        AddBox(position, Quaternion.identity, scale, ScaledSize(scale), isPlayer: false, ColliderTag.Solid);
    }

    public void SpawnRandomBoxes(int count, Vector2 xRange, Vector2 yRange, float z)
    {
        for (int i = 0; i < count; i++)
        {
            AddRandomBox(xRange, yRange, z);
        }
    }

    public void AddRandomBox(Vector2 xRange, Vector2 yRange, float z)
    {
        Vector3 position = new Vector3(Random.Range(xRange.x, xRange.y), Random.Range(yRange.x, yRange.y), z);
        Vector3 scale = new Vector3(Random.Range(0.5f, 3f), Random.Range(0.5f, 3f), Random.Range(0.5f, 3f));
        AddBox(position, Quaternion.identity, scale, ScaledSize(scale), isPlayer: false, ColliderTag.Solid);
    }

    // Called every frame by PlayerController to write the player's new position back.
    public void MovePlayer(Vector3 position)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
        Matrices[playerMatrixIndex] = matrix;
        CollisionManager.Instance.UpdateCollider(PlayerId, position, ScaledSize(Vector3.one));
        CollisionManager.Instance.UpdateMatrix(PlayerId, matrix);
    }

    public void AddPowerup(Vector3 position, PowerupType type, float scale = 1f)
    {
        Vector3 sphereScale = Vector3.one * scale;
        int id = CollisionManager.Instance.RegisterCollider(position, sphereScale, isPlayer: false, tag: ColliderTag.Powerup);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, sphereScale);
        CollisionManager.Instance.UpdateMatrix(id, matrix);

        Powerups.Add(new PowerupEntity
        {
            Id = id,
            Type = type,
            Position = position,
            Matrix = matrix
        });

        RebuildPowerupMatrices();
    }

    public void RemovePowerup(PowerupEntity powerup)
    {
        CollisionManager.Instance.RemoveCollider(powerup.Id);
        Powerups.Remove(powerup);
        RebuildPowerupMatrices();
    }

    public void SpawnFireball(Vector3 position, float direction, float speed = 15f, float scale = 0.6f)
    {
        Vector3 sphereScale = Vector3.one * scale;
        int id = CollisionManager.Instance.RegisterCollider(position, sphereScale, isPlayer: false, tag: ColliderTag.Fireball);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, sphereScale);
        CollisionManager.Instance.UpdateMatrix(id, matrix);

        Fireballs.Add(new FireballProjectile
        {
            Id = id,
            Position = position,
            Direction = direction >= 0f ? 1f : -1f,
            Speed = speed,
            Scale = scale,
            Lifetime = 3f,
            Matrix = matrix
        });
    }

    public void TickFireballs(float deltaTime)
    {
        ActiveFireballMatrices.Clear();

        for (int i = Fireballs.Count - 1; i >= 0; i--)
        {
            FireballProjectile fb = Fireballs[i];
            fb.Lifetime -= deltaTime;
            fb.Position.x += fb.Direction * fb.Speed * deltaTime;

            bool hitSomething = CollisionManager.Instance.CheckCollision(fb.Id, fb.Position, out var hitIds);
            bool shouldDestroy = fb.Lifetime <= 0f;

            if (hitSomething)
            {
                foreach (int hitId in hitIds)
                {
                    ColliderTag tag = CollisionManager.Instance.GetTag(hitId);
                    if (tag == ColliderTag.Solid)
                    {
                        shouldDestroy = true;
                    }
                    else if (tag == ColliderTag.Enemy)
                    {
                        CollisionManager.Instance.RemoveCollider(hitId);
                        shouldDestroy = true;
                    }
                }
            }

            if (shouldDestroy)
            {
                CollisionManager.Instance.RemoveCollider(fb.Id);
                Fireballs.RemoveAt(i);
            }
            else
            {
                Vector3 sphereScale = Vector3.one * fb.Scale;
                fb.Matrix = Matrix4x4.TRS(fb.Position, Quaternion.identity, sphereScale);
                CollisionManager.Instance.UpdateCollider(fb.Id, fb.Position, sphereScale);
                CollisionManager.Instance.UpdateMatrix(fb.Id, fb.Matrix);
                ActiveFireballMatrices.Add(fb.Matrix);
            }
        }
    }

    private void RebuildPowerupMatrices()
    {
        FireballPowerupMatrices.Clear();
        ExtraLifeMatrices.Clear();
        InvincibilityMatrices.Clear();

        foreach (var p in Powerups)
        {
            switch (p.Type)
            {
                case PowerupType.Fireball:
                    FireballPowerupMatrices.Add(p.Matrix);
                    break;
                case PowerupType.ExtraLife:
                    ExtraLifeMatrices.Add(p.Matrix);
                    break;
                case PowerupType.Invincibility:
                    InvincibilityMatrices.Add(p.Matrix);
                    break;
            }
        }
    }

    private Vector3 ScaledSize(Vector3 scale) => new Vector3(width * scale.x, height * scale.y, depth * scale.z);

    private int AddBox(Vector3 position, Quaternion rotation, Vector3 scale, Vector3 colliderSize, bool isPlayer, ColliderTag tag)
    {
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer, tag);
        Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);
        Matrices.Add(matrix);
        CollisionManager.Instance.UpdateMatrix(id, matrix);
        return id;
    }
}