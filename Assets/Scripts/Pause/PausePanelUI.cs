using UnityEngine;

public class PausePanelUI : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;

    private void Start()
    {
        _pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (GamePause.Instance.IsGameOver)
        {
            if (_pausePanel.activeSelf)
                _pausePanel.SetActive(false);
            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (GamePause.EscConsumedThisFrame) return;

        if (_pausePanel.activeSelf)
        {
            _pausePanel.SetActive(false);
            GamePause.Instance.Resume();
        }
        else if (!GamePause.Instance.IsPaused)
        {
            _pausePanel.SetActive(true);
            GamePause.Instance.Pause();
        }
    }
}