using UnityEngine;

public class GamePause : MonoBehaviour
{
    public static GamePause Instance;

    [SerializeField] private PlayerInput _input;

    public bool IsPaused = false;
    public static bool EscConsumedThisFrame = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }

    private void LateUpdate()
    {
        EscConsumedThisFrame = false;
    }

    public void Pause()
    {
        if (IsPaused) return;

        IsPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (_input != null)
            _input.Enabled = false;
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (_input != null)
            _input.Enabled = true;
    }
}