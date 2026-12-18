using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _sensitivity = 2f;

    private float _xRotation = 0f;

    private void Update()
    {
        if (_input == null) return;

        float mouseX = _input.Look.x * _sensitivity;
        float mouseY = _input.Look.y * _sensitivity;

        // Вверх-вниз (pitch) - крутим камеру
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        if (_cameraTransform != null)
        {
            _cameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        }

        // Влево-вправо (yaw) - крутим тело игрока
        transform.Rotate(Vector3.up * mouseX);
    }
}