using TMPro;
using UnityEngine;

public class StatusUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnhancedMeshGenerator gameGenerator;

    [Header("Status UI Elements (Assign in Inspector)")]
    [SerializeField] private TMP_Text powerupStatusText;
    [SerializeField] private TMP_Text gameStateText;

    void Start()
    {
        if (gameGenerator == null)
        {
            gameGenerator = GetComponent<EnhancedMeshGenerator>();
        }

        if (gameGenerator == null)
        {
            gameGenerator = EnhancedMeshGenerator.Instance;
        }

        if (gameStateText != null)
        {
            gameStateText.text = string.Empty;
        }
    }

    void Update()
    {
        if (gameGenerator == null)
        {
            gameGenerator = EnhancedMeshGenerator.Instance;
            if (gameGenerator == null) return;
        }

        PlayerController player = gameGenerator.Player;
        if (player == null) return;

        if (powerupStatusText != null)
        {
            string fireballStatus = player.HasFireball ? "Fireball: ACTIVE" : "Fireball: None";
            string invStatus = player.IsInvincible ? $" | Invincible: {player.InvincibilityTimer:0.0}s" : string.Empty;
            powerupStatusText.text = fireballStatus + invStatus;
        }

        if (gameStateText != null)
        {
            if (player.HasWon)
            {
                gameStateText.text = "GOAL REACHED!\nPress R to Restart";
            }
            else if (player.IsGameOver)
            {
                gameStateText.text = "GAME OVER!\nPress R to Restart";
            }
            else
            {
                gameStateText.text = string.Empty;
            }
        }
    }
}