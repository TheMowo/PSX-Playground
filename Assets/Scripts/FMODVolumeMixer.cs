using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class FMODVolumeMixer : Singleton<FMODVolumeMixer>
{
    [Header("FMOD Bus Paths")]
    [SerializeField] private string masterBusPath = "bus:/";
    [SerializeField] private string sfxBusPath = "bus:/SFX";
    [SerializeField] private string uiBusPath = "bus:/UI";
    [SerializeField] private string musicBusPath = "bus:/Music";

    private Bus masterBus;
    private Bus sfxBus;
    private Bus uiBus;
    private Bus musicBus;

    public float MasterVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float UIVolume { get; private set; }
    public float MusicVolume { get; private set; }

    private const string MASTER_KEY = "Volume_Master";
    private const string SFX_KEY = "Volume_SFX";
    private const string UI_KEY = "Volume_UI";
    private const string MUSIC_KEY = "Volume_Music";

    protected override void Awake()
    {
        base.Awake();

        masterBus = RuntimeManager.GetBus(masterBusPath);
        sfxBus = RuntimeManager.GetBus(sfxBusPath);
        uiBus = RuntimeManager.GetBus(uiBusPath);
        musicBus = RuntimeManager.GetBus(musicBusPath);

        LoadVolumes();
        ApplyVolumes();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        masterBus.setVolume(MasterVolume);
        PlayerPrefs.SetFloat(MASTER_KEY, MasterVolume);
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp01(value);
        sfxBus.setVolume(SFXVolume);
        PlayerPrefs.SetFloat(SFX_KEY, SFXVolume);
    }

    public void SetUIVolume(float value)
    {
        UIVolume = Mathf.Clamp01(value);
        uiBus.setVolume(UIVolume);
        PlayerPrefs.SetFloat(UI_KEY, UIVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        musicBus.setVolume(MusicVolume);
        PlayerPrefs.SetFloat(MUSIC_KEY, MusicVolume);
    }

    public void SaveVolumes()
    {
        PlayerPrefs.Save();
    }

    private void LoadVolumes()
    {
        MasterVolume = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        SFXVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        UIVolume = PlayerPrefs.GetFloat(UI_KEY, 1f);
        MusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
    }

    private void ApplyVolumes()
    {
        masterBus.setVolume(MasterVolume);
        sfxBus.setVolume(SFXVolume);
        uiBus.setVolume(UIVolume);
        musicBus.setVolume(MusicVolume);
    }
}