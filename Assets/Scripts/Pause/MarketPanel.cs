using UnityEngine;

public class MarketPanel : MonoBehaviour
{
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _pressFText;
    [SerializeField] private Transform _player;
    [SerializeField] private float _distance = 3f;

    private bool _shopIsOpen;

    private void Start()
    {
        _shopPanel.SetActive(false);
        _pressFText.SetActive(false);
    }

    private void Update()
    {
        // Если игрока нет или он уничтожен — выходим, чтобы не было ошибки
        if (_player == null) return;

        float distance = Vector3.Distance(transform.position, _player.position);
        bool canOpenShop = distance <= _distance;

        _pressFText.SetActive(canOpenShop && !_shopIsOpen);

        if (!canOpenShop && _shopIsOpen)
        {
            CloseShop();
            return;
        }

        if (canOpenShop && Input.GetKeyDown(KeyCode.F))
        {
            if (_shopIsOpen) CloseShop();
            else OpenShop();
        }

        if (_shopIsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            GamePause.EscConsumedThisFrame = true;
            CloseShop();
        }
    }

    private void OpenShop()
    {
        _shopIsOpen = true;
        _shopPanel.SetActive(true);
        _pressFText.SetActive(false);
        GamePause.Instance.Pause();
    }

    private void CloseShop()
    {
        _shopIsOpen = false;
        _shopPanel.SetActive(false);
        GamePause.Instance.Resume();
    }
}