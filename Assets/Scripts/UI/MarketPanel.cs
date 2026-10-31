using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
        float distance = Vector3.Distance(transform.position, _player.position);
        bool canOpenShop = distance <= _distance;

        _pressFText.SetActive(canOpenShop && !_shopIsOpen);

        if (!canOpenShop && _shopIsOpen)
        {
            CloseShop();
            return;
        }

        if (Keyboard.current == null)
            return;

        if (canOpenShop && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (_shopIsOpen)
                CloseShop();
            else
                OpenShop();
        }

        if (_shopIsOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseShop();
    }

    private void OpenShop()
    {
        _shopIsOpen = true;
        _shopPanel.SetActive(true);
        _pressFText.SetActive(false);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void CloseShop()
    {
        _shopIsOpen = false;
        _shopPanel.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}