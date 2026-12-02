using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnhancedMeshGenerator gameGenerator;

    [Header("Timer UI Element (Assign in Inspector)")]
    [SerializeField] private TMP_Text timerText;

    private float elapsedTime;

    public float ElapsedTime => elapsedTime;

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

        if (!player.IsGameOver && !player.HasWon)
        {
            elapsedTime += Time.deltaTime;
        }

        if (timerText != null)
        {
            timerText.text = $"Time: {FormatTime(elapsedTime)}";
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        float seconds = timeInSeconds % 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }
}