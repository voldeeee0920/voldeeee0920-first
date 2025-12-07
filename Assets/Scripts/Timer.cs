using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timeText; // TextMeshPro ÇÃ UI Çê›íË
    private float elapsed = 0f;
    public bool running = true;

    void Update()
    {
        if (!running) return;

        elapsed += Time.deltaTime;

        int minutes = (int)(elapsed / 60f);
        int seconds = (int)(elapsed % 60f);

        timeText.text = $"{minutes:00}:{seconds:00}";
    }

    public void Pause()
    {
        running = false;
    }

    public void Resume()
    {
        running = true;
    }

    public void ResetTimer()
    {
        elapsed = 0f;
        timeText.text = "00:00";
    }
}
