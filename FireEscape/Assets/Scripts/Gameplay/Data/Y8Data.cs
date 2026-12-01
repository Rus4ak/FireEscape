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

        JsResponse<SaveFileData> rescuedPeopleData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("RescuedPeople");

        if (rescuedPeopleData.IsSuccess && rescuedPeopleData.Data != null)
        {
            GameData.rescuedPeople = rescuedPeopleData.Data.floatValue;
        }

        JsResponse<SaveFileData> lostPeopleData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("LostPeople");

        if (lostPeopleData.IsSuccess && lostPeopleData.Data != null)
        {
            GameData.lostPeople = lostPeopleData.Data.floatValue;
        }

        JsResponse<SaveFileData> selectedLevelData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("SelectedLevel");

        if (selectedLevelData.IsSuccess && selectedLevelData.Data != null)
        {
            GameData.selectedLevel = selectedLevelData.Data.floatValue;
        }

        JsResponse<SaveFileData> successRateHintData =
            await Y8.Instance.LoadDataAsync<SaveFileData>("SuccessRateHint");

        if (successRateHintData.IsSuccess && successRateHintData.Data != null)
        {
            HintData.isShowSuccessRateHint = successRateHintData.Data.boolValue;
        }
    }

    public async void SaveOptions()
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

    public async void SaveProgress()
    {
        JsResponse<SetData> rescuedPeopleData = await Y8.Instance.SaveDataAsync(
        "RescuedPeople",
        new SaveFileData
        {
            floatValue = GameData.rescuedPeople
        });

        if (rescuedPeopleData.IsSuccess)
        {
            Debug.Log("Count of rescued people saved");
        }

        JsResponse<SetData> lostPeopleData = await Y8.Instance.SaveDataAsync(
        "LostPeople",
        new SaveFileData
        {
            floatValue = GameData.lostPeople
        });

        if (lostPeopleData.IsSuccess)
        {
            Debug.Log("Count of lost people saved");
        }
    }

    public async void SaveLevel()
    {
        JsResponse<SetData> selectedLevelData = await Y8.Instance.SaveDataAsync(
        "SelectedLevel",
        new SaveFileData
        {
            floatValue = GameData.selectedLevel
        });

        if (selectedLevelData.IsSuccess)
        {
            Debug.Log("Selected Level saved");
        }
    }

    public async void SaveHint()
    {
        JsResponse<SetData> successRateHintData = await Y8.Instance.SaveDataAsync(
        "SuccessRateHint",
        new SaveFileData
        {
            boolValue = HintData.isShowSuccessRateHint
        });

        if (successRateHintData.IsSuccess)
        {
            Debug.Log("Hint saved");
        }
    }
}
