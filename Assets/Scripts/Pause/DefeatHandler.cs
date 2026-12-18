using UnityEngine;

public class DefeatHandler : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private GameObject _defeatText;

    [Tooltip("true - пауза (для игрока). false - только текст (для базы).")]
    [SerializeField] private bool _pauseGame = false;

    private void OnEnable()
    {
        _health.OnDeath += ShowDefeat;
    }

    private void OnDisable()
    {
        _health.OnDeath -= ShowDefeat;
    }

    private void ShowDefeat()
    {
        if (_defeatText != null)
            _defeatText.SetActive(true);

        if (_pauseGame)
        {
            GamePause.Instance.IsGameOver = true;
            GamePause.Instance.Pause();
        }
    }
}