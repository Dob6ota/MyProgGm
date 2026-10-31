
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SwordAttack : MonoBehaviour
{
    [SerializeField] private Transform _sword;
    [SerializeField] private BoxCollider _hitbox;
    [SerializeField] private Damage _damage;
    [SerializeField] private bool _isPlayer;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitSound;

    private Quaternion _startRotation;
    private bool _isAttacking;

    private void Start()
    {
        _startRotation = _sword.localRotation;
    }

    private void Update()
    {
        if (_isPlayer && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
        }
    }

    public void Attack()
    {
        if (!_isAttacking)
            StartCoroutine(AttackAnimation());
    }

    private IEnumerator AttackAnimation()
    {
        _isAttacking = true;
        _sword.localRotation = _startRotation * Quaternion.Euler(0, 90, 0);

        yield return new WaitForSeconds(0.2f);

        if (_audioSource != null && _hitSound != null)
            _audioSource.PlayOneShot(_hitSound);

        Collider[] hits = Physics.OverlapBox(
            _hitbox.bounds.center,
            _hitbox.bounds.extents,
            _hitbox.transform.rotation
        );

        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();

            if (target == null || target.gameObject == gameObject)
                continue;

            if (_isPlayer && !target.CompareTag("Enemy"))
                continue;

            if (!_isPlayer && !target.CompareTag("Player") && !target.CompareTag("Base"))
                continue;

            _damage.DealDamage(target);
        }

        _sword.localRotation = _startRotation;

        yield return new WaitForSeconds(0.5f);
        _isAttacking = false;
    }
}
