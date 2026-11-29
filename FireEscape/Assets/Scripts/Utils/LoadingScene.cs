using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
    [SerializeField] private bool _isShowAd = false;

    public async void Loading(string sceneName)
    {
        Time.timeScale = 1;

        if (_isShowAd)
            await AdsManager.Instance.ShowNextLevelAd();

        SceneManager.LoadScene(sceneName);
    }
}
