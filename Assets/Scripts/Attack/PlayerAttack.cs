using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;
    [SerializeField] private SwordAttack _swordAttack;

    private void Update()
    {
        if (_input.AttackPressed)
            _swordAttack.Attack();
    }
}