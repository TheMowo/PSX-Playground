using TMPro;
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
    [SerializeField] private TMP_InputField inputField;

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    private void Start()
    {
        float volume = GetCurrentVolume(); // 0-1

        float displayValue = volume * 100f; // 0-100

        slider.SetValueWithoutNotify(displayValue);

        if (inputField != null)
            inputField.SetTextWithoutNotify(displayValue.ToString("0"));

        slider.onValueChanged.AddListener(OnSliderChanged);

        if (inputField != null)
            inputField.onEndEdit.AddListener(OnInputFieldChanged);
    }

    private void OnSliderChanged(float displayValue)
    {
        float volume = displayValue / 100f; // 0-100 -> 0-1

        SetVolume(volume);

        if (inputField != null)
            inputField.SetTextWithoutNotify(displayValue.ToString("0"));
    }

    private void OnInputFieldChanged(string text)
    {
        if (!float.TryParse(text, out float displayValue))
        {
            inputField.SetTextWithoutNotify(slider.value.ToString("0"));
            return;
        }

        displayValue = Mathf.Clamp(displayValue, 0f, 100f);

        slider.SetValueWithoutNotify(displayValue);
        inputField.SetTextWithoutNotify(displayValue.ToString("0"));

        float volume = displayValue / 100f; // 0-100 -> 0-1

        SetVolume(volume);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);

        if (inputField != null)
            inputField.onEndEdit.RemoveListener(OnInputFieldChanged);
    }

    private float GetCurrentVolume()
    {
        switch (volumeType)
        {
            case VolumeType.Master:
                return FMODVolumeMixer.Instance.MasterVolume;

            case VolumeType.SFX:
                return FMODVolumeMixer.Instance.SFXVolume;

            case VolumeType.UI:
                return FMODVolumeMixer.Instance.UIVolume;

            case VolumeType.Music:
                return FMODVolumeMixer.Instance.MusicVolume;

            default:
                return 0f;
        }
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