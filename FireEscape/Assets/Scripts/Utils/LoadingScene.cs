using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
    [SerializeField] private bool _isShowAd = false;

    public async void Loading(string sceneName)
    {
        if (_isShowAd)
            await AdsManager.Instance.ShowNextLevelAd();

        SceneManager.LoadScene(sceneName);
    }
}
