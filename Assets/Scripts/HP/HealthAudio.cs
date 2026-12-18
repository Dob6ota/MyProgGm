using UnityEngine;

public class HealthAudio : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitSound;
    [SerializeField] private AudioClip _deathSound;

    private void OnEnable()
    {
        _health.OnDamaged += PlayHitSound;
        _health.OnDeath += PlayDeathSound;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= PlayHitSound;
        _health.OnDeath -= PlayDeathSound;
    }

    private void PlayHitSound()
    {
        if (_audioSource != null && _hitSound != null)
            _audioSource.PlayOneShot(_hitSound);
    }

    private void PlayDeathSound()
    {
        if (_audioSource != null && _deathSound != null)
            _audioSource.PlayOneShot(_deathSound);
    }
}