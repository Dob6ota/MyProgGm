using UnityEngine;

public class EnemyReward : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private PlayerMoney _playerMoney;
    [SerializeField] private int _coins = 1;

    private void Awake()
    {
        // Если не назначили в инспекторе - ищем игрока (старая логика)
        if (_playerMoney == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                _playerMoney = player.GetComponent<PlayerMoney>();
        }
    }

    private void OnEnable()
    {
        _health.OnDeath += GiveCoins;
    }

    private void OnDisable()
    {
        _health.OnDeath -= GiveCoins;
    }

    private void GiveCoins()
    {
        if (_playerMoney != null)
            _playerMoney.AddCoins(_coins);
    }
}