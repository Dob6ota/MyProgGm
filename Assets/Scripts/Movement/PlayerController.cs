using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Удобный метод: выключить/включить управление из любого места
    public void SetInputEnabled(bool enabled)
    {
        if (_input != null)
        {
            _input.Enabled = enabled;
        }
    }
}