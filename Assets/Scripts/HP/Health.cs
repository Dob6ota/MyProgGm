using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float _maxHP = 100f;

    private float _hp;
    private bool _dead;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDamaged;
    public event Action OnDeath;

    public bool IsDead => _dead;

    private void Awake()
    {
        _hp = _maxHP;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(_hp, _maxHP);
    }

    public void TakeDamage(float damage)
    {
        if (_dead) return;

        _hp -= damage;
        _hp = Mathf.Clamp(_hp, 0, _maxHP);

        OnDamaged?.Invoke();
        OnHealthChanged?.Invoke(_hp, _maxHP);

        if (_hp <= 0)
        {
            _dead = true;
            OnDeath?.Invoke();
        }
    }
}