using UnityEngine;

// Reads Inspector settings, builds the pieces (meshes, world, player, renderers),
// and drives them from Start()/Update().
public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    public Material material;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Powerups (Spheres)")]
    public float sphereRadius = 0.5f;
    public Material fireballMaterial;
    public Material extraLifeMaterial;
    public Material invincibilityMaterial;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;
    public float jumpForce = 14f;
    public float riseGravityMultiplier = 2.0f;
    public float fallGravityMultiplier = 0.5f;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    [Tooltip("Player, ground, and entities all share this Z so the scene stays on one plane.")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;

    [Header("Ground")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 200f;

    private BoxWorld world;
    private PlayerController player;
    private InstancedBoxRenderer boxRenderer;
    private InstancedBoxRenderer fireballPowerupRenderer;
    private InstancedBoxRenderer extraLifeRenderer;
    private InstancedBoxRenderer invincibilityRenderer;
    private InstancedBoxRenderer activeFireballRenderer;

    void Start()
    {
        CollisionManager.Instance.Clear();
        SetupCamera();

        Mesh cubeMesh = CubeMeshBuilder.Build(width, height, depth);
        boxRenderer = new InstancedBoxRenderer(cubeMesh, material);

        Mesh sphereMesh = SphereMeshBuilder.Build(sphereRadius);
        Material fbMat = fireballMaterial != null ? fireballMaterial : material;
        Material lifeMat = extraLifeMaterial != null ? extraLifeMaterial : material;
        Material invMat = invincibilityMaterial != null ? invincibilityMaterial : material;

        fireballPowerupRenderer = new InstancedBoxRenderer(sphereMesh, fbMat);
        extraLifeRenderer = new InstancedBoxRenderer(sphereMesh, lifeMat);
        invincibilityRenderer = new InstancedBoxRenderer(sphereMesh, invMat);
        activeFireballRenderer = new InstancedBoxRenderer(sphereMesh, fbMat);

        world = new BoxWorld(width, height, depth);

        Vector3 playerStart = new Vector3(0f, groundY + 5f, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0f, groundY, constantZPosition), groundWidth, groundDepth);

        // Spawn one of each sphere powerup on the ground to test pickup + shooting
        world.AddPowerup(new Vector3(-4f, groundY + 1.2f, constantZPosition), PowerupType.Fireball);
        world.AddPowerup(new Vector3(4f, groundY + 1.2f, constantZPosition), PowerupType.ExtraLife);
        world.AddPowerup(new Vector3(8f, groundY + 1.2f, constantZPosition), PowerupType.Invincibility);

        player = new PlayerController(
            world,
            cameraFollow,
            playerStart,
            movementSpeed,
            gravity,
            jumpForce,
            riseGravityMultiplier,
            fallGravityMultiplier);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        player.Tick(dt);
        world.TickFireballs(dt);

        boxRenderer.Render(world.Matrices);
        fireballPowerupRenderer.Render(world.FireballPowerupMatrices);
        extraLifeRenderer.Render(world.ExtraLifeMatrices);
        invincibilityRenderer.Render(world.InvincibilityMatrices);
        activeFireballRenderer.Render(world.ActiveFireballMatrices);
    }

    private void SetupCamera()
    {
        if (cameraFollow != null) return;

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            GameObject cameraObj = new GameObject("PlayerCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            cam.tag = "MainCamera";
        }

        cameraFollow.offset = new Vector3(0f, 2f, -15f);
        cameraFollow.smoothSpeed = 0.1f;
    }

    // Hook this up to a button to test spawning more boxes at runtime.
    public void AddRandomBox()
    {
        world.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);
    }
}