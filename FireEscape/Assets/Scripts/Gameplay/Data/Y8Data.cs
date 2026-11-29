using UnityEngine;
using Y8API;
using static TestWrapper;

public class Y8Data : MonoBehaviour
{
    public static Y8Data Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async void LoadData()
    {
        JsResponse<SaveFileData> soundsVolumeData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("SoundsVolume");

        if (soundsVolumeData.IsSuccess && soundsVolumeData.Data != null)
        {
            GameData.soundsVolume = soundsVolumeData.Data.floatValue;
        }

        JsResponse<SaveFileData> musicVolumeData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("MusicVolume");

        if (musicVolumeData.IsSuccess && musicVolumeData.Data != null)
        {
            GameData.musicVolume = musicVolumeData.Data.floatValue;
        }

        JsResponse<SaveFileData> sensitivityData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("Sensitivity");

        if (sensitivityData.IsSuccess && sensitivityData.Data != null)
        {
            GameData.sensitivity = sensitivityData.Data.floatValue;
        }
    }

    public async void Save()
    {
        JsResponse<SetData> soundsData = await Y8.Instance.SaveDataAsync(
        "SoundsVolume",
        new SaveFileData
        {
            floatValue = GameData.soundsVolume
        });

        if (soundsData.IsSuccess)
        {
            Debug.Log("Sounds volume saved");
        }

        JsResponse<SetData> musicData = await Y8.Instance.SaveDataAsync(
        "MusicVolume",
        new SaveFileData
        {
            floatValue = GameData.musicVolume
        });

        if (musicData.IsSuccess)
        {
            Debug.Log("Music volume saved");
        }

        JsResponse<SetData> sensitivityData = await Y8.Instance.SaveDataAsync(
        "Sensitivity",
        new SaveFileData
        {
            floatValue = GameData.sensitivity
        });

        if (sensitivityData.IsSuccess)
        {
            Debug.Log("Sensitivity saved");
        }
    }
}
