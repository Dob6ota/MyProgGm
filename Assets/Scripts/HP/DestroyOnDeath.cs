using UnityEngine;

public class DestroyOnDeath : MonoBehaviour
{
    [SerializeField] private Health _health;

    private void OnEnable()
    {
        _health.OnDeath += DestroySelf;
    }

    private void OnDisable()
    {
        _health.OnDeath -= DestroySelf;
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }
}