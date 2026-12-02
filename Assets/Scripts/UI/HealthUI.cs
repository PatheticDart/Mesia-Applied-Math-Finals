using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnhancedMeshGenerator gameGenerator;

    [Header("HP UI Elements (Assign in Inspector)")]
    [SerializeField] private TMP_Text hpText;
    [Tooltip("Optional: assign a UI Slider if you want a visual health bar.")]
    [SerializeField] private Slider hpSlider;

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

        if (hpText != null)
        {
            hpText.text = $"HP: {player.CurrentHP} / {player.MaxHP}";
        }

        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = player.MaxHP;
            hpSlider.value = player.CurrentHP;
        }
    }
}