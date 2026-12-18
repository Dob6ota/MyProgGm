using UnityEngine;

public class DefeatHandler : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private GameObject _defeatText;

    [Tooltip("true - пауза (игрок). false - только текст (база).")]
    [SerializeField] private bool _pauseGame = false;

    private void Awake()
    {
        if (_health == null)
            _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnDeath += ShowDefeat;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDeath -= ShowDefeat;
    }

    private void ShowDefeat()
    {
        if (_defeatText != null)
            _defeatText.SetActive(true);

        if (_pauseGame)
            GamePause.Instance.SetGameOver();
        else
            GamePause.Instance.IsGameOver = true; // база тоже блокирует паузу
    }
}