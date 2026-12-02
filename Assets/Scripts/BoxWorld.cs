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

public class HazardEntity
{
    public int Id;
    public Vector3 Position;
    public Matrix4x4 Matrix;
}

public class CheckpointEntity
{
    public int Id;
    public Vector3 Position;
    public bool IsActivated;
    public Matrix4x4 Matrix;
}

public class EnemyEntity
{
    public int Id;
    public Vector3 Position;
    public Vector3 Scale;
    public float MinX;
    public float MaxX;
    public float Speed;
    public float Direction;
    public float PauseTimer;
    public bool WasTouchingPlayer;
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

public class BoxWorld
{
    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> PlayerMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> CubeObstacleMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> InstakillMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> EnemyMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> InactiveCheckpointMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> ActiveCheckpointMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> GoalMatrices { get; } = new List<Matrix4x4>();

    public int PlayerId { get; private set; } = -1;

    public List<CheckpointEntity> Checkpoints { get; } = new List<CheckpointEntity>();
    public List<EnemyEntity> Enemies { get; } = new List<EnemyEntity>();
    public List<HazardEntity> InstakillHazards { get; } = new List<HazardEntity>();
    public List<PowerupEntity> Powerups { get; } = new List<PowerupEntity>();
    public List<FireballProjectile> Fireballs { get; } = new List<FireballProjectile>();

    public List<Matrix4x4> FireballPowerupMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> ExtraLifeMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> InvincibilityMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> ActiveFireballMatrices { get; } = new List<Matrix4x4>();

    private readonly float width;
    private readonly float height;
    private readonly float depth;

    public BoxWorld(float width, float height, float depth)
    {
        this.width = width;
        this.height = height;
        this.depth = depth;
    }

    public void CreatePlayer(Vector3 position)
    {
        Vector3 colliderSize = ScaledSize(Vector3.one);
        PlayerId = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: true, tag: ColliderTag.Player);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
        PlayerMatrices.Clear();
        PlayerMatrices.Add(matrix);
        CollisionManager.Instance.UpdateMatrix(PlayerId, matrix);
    }

    public void CreateGround(Vector3 position, float groundWidth, float groundDepth)
    {
        Vector3 scale = new Vector3(groundWidth, 1f, groundDepth);
        AddBox(position, Quaternion.identity, scale, ScaledSize(scale), isPlayer: false, ColliderTag.Solid);
    }

    public void AddCubeObstacle(Vector3 position, Vector3 scale)
    {
        Vector3 colliderSize = ScaledSize(scale);
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: false, tag: ColliderTag.Solid);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
        CubeObstacleMatrices.Add(matrix);
        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }

    public void AddCheckpoint(Vector3 position, Vector3 scale)
    {
        Vector3 colliderSize = ScaledSize(scale);
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: false, tag: ColliderTag.Checkpoint);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
        CollisionManager.Instance.UpdateMatrix(id, matrix);

        Checkpoints.Add(new CheckpointEntity
        {
            Id = id,
            Position = position,
            IsActivated = false,
            Matrix = matrix
        });

        RebuildCheckpointMatrices();
    }

    public void ActivateCheckpoint(CheckpointEntity checkpoint)
    {
        if (checkpoint == null || checkpoint.IsActivated) return;

        checkpoint.IsActivated = true;
        RebuildCheckpointMatrices();
    }

    public void AddGoal(Vector3 position, Vector3 scale)
    {
        Vector3 colliderSize = ScaledSize(scale);
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: false, tag: ColliderTag.Goal);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
        GoalMatrices.Add(matrix);
        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }

    public void AddInstakillPyramid(Vector3 position, Vector3 scale)
    {
        Vector3 colliderSize = ScaledSize(scale);
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: false, tag: ColliderTag.Instakill);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
        CollisionManager.Instance.UpdateMatrix(id, matrix);

        InstakillHazards.Add(new HazardEntity
        {
            Id = id,
            Position = position,
            Matrix = matrix
        });

        RebuildInstakillMatrices();
    }

    public void RemoveInstakillHazard(int id)
    {
        HazardEntity hazard = InstakillHazards.Find(h => h.Id == id);
        if (hazard != null)
        {
            CollisionManager.Instance.RemoveCollider(id);
            InstakillHazards.Remove(hazard);
            RebuildInstakillMatrices();
        }
    }

    public void AddEnemy(Vector3 position, float patrolDistance, float speed = 3f, Vector3? scale = null)
    {
        Vector3 enemyScale = scale ?? Vector3.one;
        Vector3 colliderSize = ScaledSize(enemyScale);
        int id = CollisionManager.Instance.RegisterCollider(position, colliderSize, isPlayer: false, tag: ColliderTag.Enemy);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, enemyScale);
        CollisionManager.Instance.UpdateMatrix(id, matrix);

        Enemies.Add(new EnemyEntity
        {
            Id = id,
            Position = position,
            Scale = enemyScale,
            MinX = position.x - Mathf.Abs(patrolDistance),
            MaxX = position.x + Mathf.Abs(patrolDistance),
            Speed = speed,
            Direction = 1f,
            PauseTimer = 0f,
            WasTouchingPlayer = false,
            Matrix = matrix
        });

        RebuildEnemyMatrices();
    }

    public void RemoveEnemy(int id)
    {
        EnemyEntity enemy = Enemies.Find(e => e.Id == id);
        if (enemy != null)
        {
            CollisionManager.Instance.RemoveCollider(id);
            Enemies.Remove(enemy);
            RebuildEnemyMatrices();
        }
    }

    public void TickEnemies(float deltaTime)
    {
        EnemyMatrices.Clear();

        for (int i = 0; i < Enemies.Count; i++)
        {
            EnemyEntity enemy = Enemies[i];

            if (enemy.PauseTimer > 0f)
            {
                enemy.PauseTimer -= deltaTime;
                EnemyMatrices.Add(enemy.Matrix);
                continue;
            }

            float nextX = enemy.Position.x + enemy.Direction * enemy.Speed * deltaTime;

            if (nextX >= enemy.MaxX)
            {
                nextX = enemy.MaxX;
                enemy.Direction = -1f;
            }
            else if (nextX <= enemy.MinX)
            {
                nextX = enemy.MinX;
                enemy.Direction = 1f;
            }

            enemy.Position = new Vector3(nextX, enemy.Position.y, enemy.Position.z);
            enemy.Matrix = Matrix4x4.TRS(enemy.Position, Quaternion.identity, enemy.Scale);

            CollisionManager.Instance.UpdateCollider(enemy.Id, enemy.Position, ScaledSize(enemy.Scale));
            CollisionManager.Instance.UpdateMatrix(enemy.Id, enemy.Matrix);

            bool touchingPlayer = IsEnemyTouchingPlayer(enemy.Id, enemy.Position);
            if (touchingPlayer && !enemy.WasTouchingPlayer)
            {
                enemy.PauseTimer = 1f;
            }
            enemy.WasTouchingPlayer = touchingPlayer;

            EnemyMatrices.Add(enemy.Matrix);
        }
    }

    private bool IsEnemyTouchingPlayer(int enemyId, Vector3 enemyPosition)
    {
        if (!CollisionManager.Instance.CheckCollision(enemyId, enemyPosition, out var hitIds))
            return false;

        foreach (int hitId in hitIds)
        {
            if (hitId == PlayerId || CollisionManager.Instance.GetTag(hitId) == ColliderTag.Player)
                return true;
        }
        return false;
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

    public void MovePlayer(Vector3 position)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
        if (PlayerMatrices.Count > 0)
        {
            PlayerMatrices[0] = matrix;
        }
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
                        RemoveEnemy(hitId);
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

    private void RebuildCheckpointMatrices()
    {
        InactiveCheckpointMatrices.Clear();
        ActiveCheckpointMatrices.Clear();

        foreach (var cp in Checkpoints)
        {
            if (cp.IsActivated)
            {
                ActiveCheckpointMatrices.Add(cp.Matrix);
            }
            else
            {
                InactiveCheckpointMatrices.Add(cp.Matrix);
            }
        }
    }

    private void RebuildEnemyMatrices()
    {
        EnemyMatrices.Clear();
        foreach (var e in Enemies)
        {
            EnemyMatrices.Add(e.Matrix);
        }
    }

    private void RebuildInstakillMatrices()
    {
        InstakillMatrices.Clear();
        foreach (var h in InstakillHazards)
        {
            InstakillMatrices.Add(h.Matrix);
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