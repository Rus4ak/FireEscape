using UnityEngine;
using UnityEngine.SceneManagement;
using Y8API;
using System.Threading.Tasks;

public class BootY8 : MonoBehaviour
{
    [SerializeField] private GameObject _startButton;

    public async void StartGame()
    {
        _startButton.SetActive(false);

        await Initialize();
    }

    private async Task Initialize()
    {
        Debug.Log("Waiting for Y8 authorization...");

        JsResponse<Y8User> response =
            await Y8.Instance.LoginAsync();

        if (response.IsSuccess)
        {
            Debug.Log("Y8 authorization successful.");
        }
        else
        {
            Debug.LogWarning("Y8 authorization failed. ");
        }

        LoadMainMenu();
    }

    private void OnEnable()
    {
        Y8.Instance.OnAuthError += HandleAuthError;
    }

    private void OnDisable()
    {
        Y8.Instance.OnAuthError -= HandleAuthError;
    }

    private void HandleAuthError(AuthError error)
    {
        Debug.LogError($"Authentication failed: {error.message}");
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
