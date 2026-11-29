using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private Slider _soundsSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sensitivitySlider;
    [SerializeField] private AudioMixer _audioMixer;

    private void Awake()
    {
        _soundsSlider.value = GameData.soundsVolume;
        _musicSlider.value = GameData.musicVolume;
        _sensitivitySlider.value = GameData.sensitivity;
    }

    public void Save()
    {
        GameData.soundsVolume = _soundsSlider.value;
        GameData.musicVolume = _musicSlider.value;
        GameData.sensitivity = _sensitivitySlider.value;

        _audioMixer.SetFloat("SoundsVolume", Mathf.Log10(Mathf.Max(GameData.soundsVolume, .0001f)) * 20);
        _audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(GameData.musicVolume, .0001f)) * 20);

        Y8Data.Instance.SaveOptions();
    }
}
