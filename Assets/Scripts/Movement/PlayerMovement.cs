using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;
    [SerializeField] private float _speed = 5f;

    private void Update()
    {
        if (_input == null) return;

        // Берём ввод из PlayerInput
        Vector2 move = _input.Move;

        // Вектор движения: forward * y + right * x
        Vector3 direction = transform.forward * move.y + transform.right * move.x;

        // Чтобы по диагонали не было быстрее в 1.41 раза
        if (direction.magnitude > 1f)
        {
            direction.Normalize();
        }

        // Двигаем игрока
        transform.position += direction * _speed * Time.deltaTime;
    }
}