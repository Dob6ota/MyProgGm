using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitSound;

    [SerializeField] private AudioSource _defeatAudioSource;
    [SerializeField] private AudioClip _defeatSound;
    [SerializeField] private GameObject _defeatText;

    [SerializeField] private float _hp = 100f;

    public event Action<float, float> OnHealthChanged;

    private float _maxHP;
    private PlayerMoney _playerMoney;
    private bool _defeatTriggered;

    private void Awake()
    {
        _maxHP = _hp;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(_hp, _maxHP);

        if (CompareTag("Enemy"))
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                _playerMoney = player.GetComponent<PlayerMoney>();
        }
    }

    public void TakeDamage(float damage)
    {
        if (_hp <= 0)
            return;

        if (CompareTag("Player") && _audioSource != null && _hitSound != null)
        {
            _audioSource.PlayOneShot(_hitSound);
        }

        _hp -= damage;
        _hp = Mathf.Clamp(_hp, 0, _maxHP);

        OnHealthChanged?.Invoke(_hp, _maxHP);

        if (_hp <= 0 && !_defeatTriggered)
        {
            _defeatTriggered = true;

            if (CompareTag("Enemy"))
            {
                if (_playerMoney != null)
                    _playerMoney.AddCoins(1);

                Destroy(gameObject);
            }
            else if (CompareTag("Player") || CompareTag("Base"))
            {
                if (_defeatText != null)
                    _defeatText.SetActive(true);

                if (_defeatAudioSource != null && _defeatSound != null)
                    _defeatAudioSource.PlayOneShot(_defeatSound);

                if (CompareTag("Player"))
                {
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}