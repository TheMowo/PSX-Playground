using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public enum VolumeType
    {
        Master,
        SFX,
        UI,
        Music
    }

    [SerializeField] private VolumeType volumeType;
    [SerializeField] private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        switch (volumeType)
        {
            case VolumeType.Master:
                slider.value = FMODVolumeMixer.Instance.MasterVolume;
                break;

            case VolumeType.SFX:
                slider.value = FMODVolumeMixer.Instance.SFXVolume;
                break;

            case VolumeType.UI:
                slider.value = FMODVolumeMixer.Instance.UIVolume;
                break;

            case VolumeType.Music:
                slider.value = FMODVolumeMixer.Instance.MusicVolume;
                break;
        }

        slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(SetVolume);
    }

    private void SetVolume(float value)
    {
        switch (volumeType)
        {
            case VolumeType.Master:
                FMODVolumeMixer.Instance.SetMasterVolume(value);
                break;

            case VolumeType.SFX:
                FMODVolumeMixer.Instance.SetSFXVolume(value);
                break;

            case VolumeType.UI:
                FMODVolumeMixer.Instance.SetUIVolume(value);
                break;

            case VolumeType.Music:
                FMODVolumeMixer.Instance.SetMusicVolume(value);
                break;
        }
    }
}