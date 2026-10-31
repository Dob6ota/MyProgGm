using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private float _damage = 10f;

    public void DealDamage(Health target)
    {
        if (target == null) return;

        target.TakeDamage(_damage);
    }
}