using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    // Публичные поля - другие скрипты читают их напрямую.
    public Vector2 Move;
    public Vector2 Look;
    public bool AttackPressed;

    // Флаг "можно ли управлять". Магазин/пауза ставят false.
    public bool Enabled = true;

    private void Update()
    {
        // Если управление выключено - обнуляем всё и выходим.
        if (!Enabled)
        {
            Move = Vector2.zero;
            Look = Vector2.zero;
            AttackPressed = false;
            return;
        }

        // WASD (или стрелки)
        Move = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        // Мышь
        Look = new Vector2(
            Input.GetAxisRaw("Mouse X"),
            Input.GetAxisRaw("Mouse Y")
        );

        // Левая кнопка мыши
        AttackPressed = Input.GetMouseButtonDown(0);
    }
}