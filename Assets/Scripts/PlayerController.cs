using UnityEngine;

// Reads input, applies asymmetric jump gravity, halves air speed, and moves against CollisionManager.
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
        HandleJump();
        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);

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

    private void ApplyGravity(float deltaTime)
    {
        if (isGrounded)
        {
            // Small downward probe keeps floor contact true every frame instead of flickering.
            velocity.y = -0.1f;
            return;
        }

        // Fast ascent (higher deceleration) vs. slow descent (lower downward acceleration).
        float multiplier = velocity.y > 0f ? riseGravityMultiplier : fallGravityMultiplier;
        velocity.y -= gravity * multiplier * deltaTime;
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.A)) input -= 1f;
        if (Input.GetKey(KeyCode.D)) input += 1f;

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

    private bool IsBlocked(Vector3 proposedPosition)
    {
        return CollisionManager.Instance.CheckCollision(world.PlayerId, proposedPosition, out _);
    }
}