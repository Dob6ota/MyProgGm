using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private PlayerMoney _playerMoney;
    [SerializeField] private TMP_Text _moneyText;

    private void Update()
    {
        _moneyText.text = "Монеты: " + _playerMoney.Coins;
    }
}