using UnityEngine;

// Reads input, applies asymmetric gravity, moves the player, and handles powerup abilities.
public class PlayerController
{
    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;
    private readonly float speed;
    private readonly float gravity;
    private readonly float jumpForce;
    private readonly float riseGravityMultiplier;
    private readonly float fallGravityMultiplier;

    private Vector3 position;
    private Vector3 velocity;
    private bool isGrounded;

    public int Lives { get; private set; } = 3;
    public bool HasFireball { get; private set; }
    public float InvincibilityTimer { get; private set; }
    public bool IsInvincible => InvincibilityTimer > 0f;
    public float FacingDirection { get; private set; } = 1f;
    public Vector3 Position => position;

    public PlayerController(
        BoxWorld world,
        PlayerCameraFollow cameraFollow,
        Vector3 startPosition,
        float speed,
        float gravity,
        float jumpForce = 14f,
        float riseGravityMultiplier = 2.0f,
        float fallGravityMultiplier = 0.5f)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;
        this.jumpForce = jumpForce;
        this.riseGravityMultiplier = riseGravityMultiplier;
        this.fallGravityMultiplier = fallGravityMultiplier;
        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        if (InvincibilityTimer > 0f)
        {
            InvincibilityTimer -= deltaTime;
        }

        HandleJump();
        HandleFireball();
        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);
        CheckInteractions();

        world.MovePlayer(position);
        cameraFollow?.SetPlayerPosition(position);
    }

    private void HandleJump()
    {
        if (isGrounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)))
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }
    }

    private void HandleFireball()
    {
        if (HasFireball && (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.LeftControl)))
        {
            Vector3 spawnPos = position + new Vector3(FacingDirection * 0.9f, 0f, 0f);
            world.SpawnFireball(spawnPos, FacingDirection);
        }
    }

    private void ApplyGravity(float deltaTime)
    {
        if (isGrounded)
        {
            // Small downward probe keeps floor contact true every frame instead of flickering.
            velocity.y = -0.1f;
            return;
        }

        // Fast going up (higher deceleration), slow going down (lower downward acceleration).
        float multiplier = velocity.y > 0f ? riseGravityMultiplier : fallGravityMultiplier;
        velocity.y -= gravity * multiplier * deltaTime;
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.A)) input -= 1f;
        if (Input.GetKey(KeyCode.D)) input += 1f;

        if (input != 0f)
        {
            FacingDirection = input > 0f ? 1f : -1f;
        }

        // Air speed reduced in half.
        float currentSpeed = isGrounded ? speed : speed * 0.5f;

        Vector3 target = position;
        target.x += input * currentSpeed * deltaTime;

        if (!IsBlocked(target))
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        Vector3 target = position;
        target.y += velocity.y * deltaTime;

        if (IsBlocked(target))
        {
            if (velocity.y < 0f) isGrounded = true;
            velocity.y = 0f;
        }
        else
        {
            position.y = target.y;
            isGrounded = false;
        }
    }

    private void CheckInteractions()
    {
        if (!CollisionManager.Instance.CheckCollision(world.PlayerId, position, out var hitIds))
            return;

        foreach (int hitId in hitIds)
        {
            ColliderTag tag = CollisionManager.Instance.GetTag(hitId);

            if (tag == ColliderTag.Powerup)
            {
                PowerupEntity picked = world.Powerups.Find(p => p.Id == hitId);
                if (picked != null)
                {
                    ApplyPowerup(picked.Type);
                    world.RemovePowerup(picked);
                }
            }
            else if (IsInvincible && (tag == ColliderTag.Enemy || tag == ColliderTag.Instakill))
            {
                CollisionManager.Instance.RemoveCollider(hitId);
            }
        }
    }

    private void ApplyPowerup(PowerupType type)
    {
        switch (type)
        {
            case PowerupType.Fireball:
                HasFireball = true;
                break;
            case PowerupType.ExtraLife:
                Lives++;
                break;
            case PowerupType.Invincibility:
                InvincibilityTimer = 6f;
                break;
        }
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        if (!CollisionManager.Instance.CheckCollision(world.PlayerId, proposedPosition, out var ids))
            return false;

        foreach (int id in ids)
        {
            if (CollisionManager.Instance.GetTag(id) == ColliderTag.Solid)
                return true;
        }
        return false;
    }
}