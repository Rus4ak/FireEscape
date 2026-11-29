using System.Threading.Tasks;
using UnityEngine;
using Y8API;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        Y8.Instance.OnAdPauseGame += PauseGame;
        Y8.Instance.OnAdResumeGame += ResumeGame;
    }

    private void OnDisable()
    {
        Y8.Instance.OnAdPauseGame -= PauseGame;
        Y8.Instance.OnAdResumeGame -= ResumeGame;
    }


    private void PauseGame()
    {
        AudioListener.pause = true;
        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
    }

    public async Task ShowNextLevelAd()
    {
        JsResponse<AdBreakInfo> response =
            await Y8.Instance.ShowAdAsync(
                AdType.next,
                "level-complete"
            );

        if (response.IsSuccess)
            Debug.Log($"Ad status: {response.Data.Status}");
        else
            Debug.Log("Ad was not shown.");
    }
}
