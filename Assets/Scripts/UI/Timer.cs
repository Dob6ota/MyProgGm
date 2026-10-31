using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    public TMP_Text timerText;

    public float time;
    private int lastMinute = 0;

    void Update()
    {
        time += Time.deltaTime;

        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);

        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");

        if (minutes > lastMinute)
        {
            lastMinute = minutes;
            Debug.Log("Наступила новая минута!");
        }
    }
}