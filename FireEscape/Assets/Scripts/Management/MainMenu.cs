using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
        Y8Data.Instance.LoadData();
    }

    public void StartGame()
    {
        SceneManager.LoadScene($"Level{GameData.selectedLevel}");
    }
}
