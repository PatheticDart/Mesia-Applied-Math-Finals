using UnityEngine;

public enum LevelElementType
{
    PlayerStart,
    GroundOrPlatform,
    CubeObstacle,
    InstakillSpike,
    PatrolEnemy,
    PowerupFireball,
    PowerupExtraLife,
    PowerupInvincibility,
    Checkpoint,
    EndGoal
}

public class LevelElementMarker : MonoBehaviour
{
    public LevelElementType elementType = LevelElementType.CubeObstacle;

    [Header("Enemy Settings (PatrolEnemy only)")]
    public float patrolDistance = 3f;
    public float patrolSpeed = 2.5f;

    void OnDrawGizmos()
    {
        Vector3 pos = transform.position;
        Vector3 scale = transform.localScale;
        Color color = GetGizmoColor();

        Color fillColor = color;
        fillColor.a = 0.3f;

        if (IsSphereType())
        {
            float radius = Mathf.Max(scale.x, scale.y, scale.z) * 0.5f;
            Gizmos.color = fillColor;
            Gizmos.DrawSphere(pos, radius);
            Gizmos.color = color;
            Gizmos.DrawWireSphere(pos, radius);
            return;
        }

        Gizmos.color = fillColor;
        Gizmos.DrawCube(pos, scale);
        Gizmos.color = color;
        Gizmos.DrawWireCube(pos, scale);

        if (elementType == LevelElementType.PatrolEnemy)
        {
            float dist = Mathf.Abs(patrolDistance);
            Vector3 leftEnd = new Vector3(pos.x - dist, pos.y, pos.z);
            Vector3 rightEnd = new Vector3(pos.x + dist, pos.y, pos.z);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(leftEnd, rightEnd);
            Gizmos.DrawLine(leftEnd + Vector3.up * 0.3f, leftEnd + Vector3.down * 0.3f);
            Gizmos.DrawLine(rightEnd + Vector3.up * 0.3f, rightEnd + Vector3.down * 0.3f);
        }
    }

    private bool IsSphereType()
    {
        return elementType == LevelElementType.PowerupFireball ||
               elementType == LevelElementType.PowerupExtraLife ||
               elementType == LevelElementType.PowerupInvincibility;
    }

    private Color GetGizmoColor()
    {
        switch (elementType)
        {
            case LevelElementType.PlayerStart: return Color.blue;
            case LevelElementType.GroundOrPlatform: return Color.green;
            case LevelElementType.CubeObstacle: return Color.gray;
            case LevelElementType.InstakillSpike: return Color.red;
            case LevelElementType.PatrolEnemy: return Color.magenta;
            case LevelElementType.PowerupFireball: return new Color(1f, 0.45f, 0f);
            case LevelElementType.PowerupExtraLife: return new Color(0.2f, 1f, 0.2f);
            case LevelElementType.PowerupInvincibility: return Color.cyan;
            case LevelElementType.Checkpoint: return Color.white;
            case LevelElementType.EndGoal: return Color.yellow;
            default: return Color.white;
        }
    }
}