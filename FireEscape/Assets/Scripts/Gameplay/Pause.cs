using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject _pauseMenu;

    private bool _isPaused = false;

    public void OnPause(InputValue value)
    {
        if (value.isPressed)
        {
            SetPause();
        }
    }

    public void SetPause()
    {
        if (Time.timeScale == 0 && !_isPaused)
            return;

        if (_isPaused)
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
        }

        _pauseMenu.SetActive(!_isPaused);
        _isPaused = !_isPaused;
    }
}
