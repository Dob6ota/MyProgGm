using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text _timerText;

    public float TimePassed = 0f;

    private void Update()
    {
        // —тоим, если игра на паузе или врем€ остановлено
        if (Time.timeScale == 0f) return;
        if (GamePause.Instance != null && GamePause.Instance.IsPaused) return;

        TimePassed += Time.deltaTime;

        int minutes = (int)(TimePassed / 60);
        int seconds = (int)(TimePassed % 60);

        _timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}