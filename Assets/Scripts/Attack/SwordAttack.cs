using UnityEngine;
using System.Collections;

public class SwordAttack : MonoBehaviour
{
    [SerializeField] private Transform _sword;
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _radius = 0.5f;
    [SerializeField] private float _range = 3f;
    [SerializeField] private float _cooldown = 0.5f;

    [SerializeField] private LayerMask _hitMask;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitSound;

    private Quaternion _startRotation;
    private bool _isAttacking;

    private void Start()
    {
        if (_sword != null)
            _startRotation = _sword.localRotation;
    }

    public void Attack()
    {
        if (_isAttacking) return;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;

        if (_sword != null)
            _sword.localRotation = _startRotation * Quaternion.Euler(0, 90, 0);

        yield return new WaitForSeconds(0.2f);

        if (_audioSource != null && _hitSound != null)
            _audioSource.PlayOneShot(_hitSound);

        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            _radius,
            transform.forward,
            _range,
            _hitMask
        );

        foreach (RaycastHit hit in hits)
        {
            // Проверка: объект мог быть уничтожен на предыдущем шаге цикла
            if (hit.collider == null || hit.transform == null)
                continue;

            if (hit.transform.root == transform.root)
                continue;

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target == null)
                continue;

            target.TakeDamage(_damage);
        }

        if (_sword != null)
            _sword.localRotation = _startRotation;

        yield return new WaitForSeconds(_cooldown);
        _isAttacking = false;
    }
}