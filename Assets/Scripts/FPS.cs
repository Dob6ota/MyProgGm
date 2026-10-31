using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        float fps = 1f / Time.unscaledDeltaTime;
        _text.text = "FPS: " + Mathf.RoundToInt(fps);
    }
}