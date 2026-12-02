using UnityEngine;
using UnityEngine.SceneManagement;

public class EnhancedMeshGenerator : MonoBehaviour
{
    public static EnhancedMeshGenerator Instance { get; private set; }

    [Header("Level Layout (Scene Visualizer)")]
    [Tooltip("Parent Transform holding LevelElementMarker children. Leave empty to check children of this object or use the fallback course.")]
    public Transform levelContainer;

    [Header("Rendering")]
    public Material material;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Obstacles, Hazards, Enemies, Checkpoints & Goal")]
    public Material obstacleMaterial;
    public Material instakillMaterial;
    public Material enemyMaterial;
    public Material checkpointInactiveMaterial;
    public Material checkpointActiveMaterial;
    public Material goalMaterial;

    [Header("Powerups (Spheres)")]
    public float sphereRadius = 0.5f;
    public Material fireballMaterial;
    public Material extraLifeMaterial;
    public Material invincibilityMaterial;

    [Header("Player Movement & Stats")]
    public Material playerMaterial;
    public float movementSpeed = 5f;
    public float gravity = 9.8f;
    public float jumpForce = 14f;
    public float riseGravityMultiplier = 2.0f;
    public float fallGravityMultiplier = 0.5f;
    public int maxHP = 100;
    public int enemyDamage = 25;
    public int startingLives = 3;

    [Header("Camera & Dot-Product Culling")]
    public PlayerCameraFollow cameraFollow;
    public bool enableDotProductCulling = true;
    [Range(-1f, 1f)]
    [Tooltip("Cosine of the camera half-cone angle. 0.65 (~49.5 deg) culls meshes just outside a 16:9 view.")]
    public float minVisibilityDot = 0.65f;

    [Header("World Layout")]
    [Tooltip("Player, ground, and entities all share this Z so the scene stays on one plane.")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;

    [Header("Fallback Ground (Used if no LevelElementMarkers exist)")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 200f;

    private Camera targetCamera;
    private BoxWorld world;
    private PlayerController player;
    private InstancedBoxRenderer boxRenderer;
    private InstancedBoxRenderer playerRenderer;
    private InstancedBoxRenderer cubeObstacleRenderer;
    private InstancedBoxRenderer instakillRenderer;
    private InstancedBoxRenderer enemyRenderer;
    private InstancedBoxRenderer checkpointInactiveRenderer;
    private InstancedBoxRenderer checkpointActiveRenderer;
    private InstancedBoxRenderer goalRenderer;
    private InstancedBoxRenderer fireballPowerupRenderer;
    private InstancedBoxRenderer extraLifeRenderer;
    private InstancedBoxRenderer invincibilityRenderer;
    private InstancedBoxRenderer activeFireballRenderer;

    public PlayerController Player => player;
    public BoxWorld World => world;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CollisionManager.Instance.Clear();
        SetupCamera();

        Mesh cubeMesh = CubeMeshBuilder.Build(width, height, depth);
        Material pMat = playerMaterial != null ? playerMaterial : material;
        Material obsMat = obstacleMaterial != null ? obstacleMaterial : material;
        Material cpInactiveMat = checkpointInactiveMaterial != null ? checkpointInactiveMaterial : material;
        Material cpActiveMat = checkpointActiveMaterial != null ? checkpointActiveMaterial : (extraLifeMaterial != null ? extraLifeMaterial : material);
        Material gMat = goalMaterial != null ? goalMaterial : material;

        boxRenderer = new InstancedBoxRenderer(cubeMesh, material);
        playerRenderer = new InstancedBoxRenderer(cubeMesh, pMat);
        cubeObstacleRenderer = new InstancedBoxRenderer(cubeMesh, obsMat);
        checkpointInactiveRenderer = new InstancedBoxRenderer(cubeMesh, cpInactiveMat);
        checkpointActiveRenderer = new InstancedBoxRenderer(cubeMesh, cpActiveMat);
        goalRenderer = new InstancedBoxRenderer(cubeMesh, gMat);

        Mesh pyramidMesh = PyramidMeshBuilder.Build(width, height, depth);
        Material killMat = instakillMaterial != null ? instakillMaterial : material;
        instakillRenderer = new InstancedBoxRenderer(pyramidMesh, killMat);

        Mesh diamondMesh = DiamondMeshBuilder.Build(width, height, depth);
        Material enMat = enemyMaterial != null ? enemyMaterial : material;
        enemyRenderer = new InstancedBoxRenderer(diamondMesh, enMat);

        Mesh sphereMesh = SphereMeshBuilder.Build(sphereRadius);
        Material fbMat = fireballMaterial != null ? fireballMaterial : material;
        Material lifeMat = extraLifeMaterial != null ? extraLifeMaterial : material;
        Material invMat = invincibilityMaterial != null ? invincibilityMaterial : material;

        fireballPowerupRenderer = new InstancedBoxRenderer(sphereMesh, fbMat);
        extraLifeRenderer = new InstancedBoxRenderer(sphereMesh, lifeMat);
        invincibilityRenderer = new InstancedBoxRenderer(sphereMesh, invMat);
        activeFireballRenderer = new InstancedBoxRenderer(sphereMesh, fbMat);

        world = new BoxWorld(width, height, depth);

        Transform markerRoot = levelContainer != null ? levelContainer : transform;
        LevelElementMarker[] markers = markerRoot.GetComponentsInChildren<LevelElementMarker>();

        Vector3 playerStart = markers.Length > 0
            ? BuildFromMarkers(markers)
            : BuildFallbackCourse();

        player = new PlayerController(
            world,
            cameraFollow,
            playerStart,
            movementSpeed,
            gravity,
            jumpForce,
            riseGravityMultiplier,
            fallGravityMultiplier,
            maxHP,
            enemyDamage,
            startingLives);
    }

    private Vector3 BuildFromMarkers(LevelElementMarker[] markers)
    {
        Vector3 playerStart = new Vector3(0f, groundY + 3.5f, constantZPosition);
        bool hasPlayerMarker = false;

        foreach (LevelElementMarker marker in markers)
        {
            Vector3 pos = new Vector3(marker.transform.position.x, marker.transform.position.y, constantZPosition);
            Vector3 scale = marker.transform.localScale;

            switch (marker.elementType)
            {
                case LevelElementType.PlayerStart:
                    playerStart = pos;
                    hasPlayerMarker = true;
                    break;

                case LevelElementType.GroundOrPlatform:
                    world.CreateGround(pos, scale.x, scale.z);
                    break;

                case LevelElementType.CubeObstacle:
                    world.AddCubeObstacle(pos, scale);
                    break;

                case LevelElementType.InstakillSpike:
                    world.AddInstakillPyramid(pos, scale);
                    break;

                case LevelElementType.PatrolEnemy:
                    world.AddEnemy(pos, marker.patrolDistance, marker.patrolSpeed, scale);
                    break;

                case LevelElementType.PowerupFireball:
                    world.AddPowerup(pos, PowerupType.Fireball, scale.x);
                    break;

                case LevelElementType.PowerupExtraLife:
                    world.AddPowerup(pos, PowerupType.ExtraLife, scale.x);
                    break;

                case LevelElementType.PowerupInvincibility:
                    world.AddPowerup(pos, PowerupType.Invincibility, scale.x);
                    break;

                case LevelElementType.Checkpoint:
                    world.AddCheckpoint(pos, scale);
                    break;

                case LevelElementType.EndGoal:
                    world.AddGoal(pos, scale);
                    break;
            }

            Destroy(marker.gameObject);
        }

        world.CreatePlayer(playerStart);

        if (!hasPlayerMarker)
        {
            Debug.LogWarning("No PlayerStart marker found in Level Container; spawned player at default position.");
        }

        return playerStart;
    }

    private Vector3 BuildFallbackCourse()
    {
        float groundTopY = groundY + 0.5f;
        Vector3 playerStart = new Vector3(0f, groundTopY + 3f, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0f, groundY, constantZPosition), groundWidth, groundDepth);

        world.AddCubeObstacle(new Vector3(4f, groundTopY + 1f, constantZPosition), new Vector3(2f, 2f, 2f));
        world.AddCubeObstacle(new Vector3(11f, groundTopY + 1.5f, constantZPosition), new Vector3(4f, 1f, 2f));
        world.AddCubeObstacle(new Vector3(17f, groundTopY + 3f, constantZPosition), new Vector3(4f, 1f, 2f));

        world.AddInstakillPyramid(new Vector3(8f, groundTopY + 0.75f, constantZPosition), new Vector3(1.5f, 1.5f, 1.5f));
        world.AddInstakillPyramid(new Vector3(14f, groundTopY + 0.75f, constantZPosition), new Vector3(1.5f, 1.5f, 1.5f));

        world.AddCheckpoint(new Vector3(20f, groundTopY + 1.5f, constantZPosition), new Vector3(1f, 3f, 1f));

        world.AddEnemy(new Vector3(24f, groundTopY + 0.62f, constantZPosition), patrolDistance: 3f, speed: 2.5f, scale: new Vector3(1.2f, 1.2f, 1.2f));
        world.AddEnemy(new Vector3(33f, groundTopY + 0.62f, constantZPosition), patrolDistance: 4f, speed: 3.5f, scale: new Vector3(1.2f, 1.2f, 1.2f));

        world.AddPowerup(new Vector3(-4f, groundTopY + 0.8f, constantZPosition), PowerupType.Fireball);
        world.AddPowerup(new Vector3(11f, groundTopY + 2.8f, constantZPosition), PowerupType.ExtraLife);
        world.AddPowerup(new Vector3(17f, groundTopY + 4.3f, constantZPosition), PowerupType.Invincibility);

        world.AddGoal(new Vector3(40f, groundTopY + 2f, constantZPosition), new Vector3(1.5f, 4f, 1.5f));

        return playerStart;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        float dt = Time.deltaTime;
        player.Tick(dt);
        world.TickEnemies(dt);
        world.TickFireballs(dt);

        RenderBatch(boxRenderer, world.Matrices);
        RenderBatch(playerRenderer, world.PlayerMatrices);
        RenderBatch(cubeObstacleRenderer, world.CubeObstacleMatrices);
        RenderBatch(instakillRenderer, world.InstakillMatrices);
        RenderBatch(enemyRenderer, world.EnemyMatrices);
        RenderBatch(checkpointInactiveRenderer, world.InactiveCheckpointMatrices);
        RenderBatch(checkpointActiveRenderer, world.ActiveCheckpointMatrices);
        RenderBatch(goalRenderer, world.GoalMatrices);
        RenderBatch(fireballPowerupRenderer, world.FireballPowerupMatrices);
        RenderBatch(extraLifeRenderer, world.ExtraLifeMatrices);
        RenderBatch(invincibilityRenderer, world.InvincibilityMatrices);
        activeFireballRenderer.Render(world.ActiveFireballMatrices);
    }

    private void RenderBatch(InstancedBoxRenderer renderer, System.Collections.Generic.List<Matrix4x4> matrices)
    {
        if (enableDotProductCulling)
        {
            renderer.RenderWithCulling(matrices, targetCamera, minVisibilityDot);
        }
        else
        {
            renderer.Render(matrices);
        }
    }

    private void SetupCamera()
    {
        if (cameraFollow != null)
        {
            targetCamera = cameraFollow.GetComponent<Camera>();
            return;
        }

        targetCamera = Camera.main;
        if (targetCamera != null)
        {
            cameraFollow = targetCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = targetCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            GameObject cameraObj = new GameObject("PlayerCamera");
            targetCamera = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            targetCamera.tag = "MainCamera";
        }
    }

    public void AddRandomBox()
    {
        world.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);
    }
}