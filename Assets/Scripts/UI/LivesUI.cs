using TMPro;
using UnityEngine;
public class LivesUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnhancedMeshGenerator gameGenerator;

    [Header("Lives UI Element (Assign in Inspector)")]
    [SerializeField] private TMP_Text livesText;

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

        if (livesText != null)
        {
            livesText.text = $"Lives: {player.Lives}";
        }
    }
}