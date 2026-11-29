using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System.Collections;

public class M_AudioManager : Singleton<M_AudioManager>
{
    #region Player Refs

    [Header("Player")]
    [SerializeField] private EventReference playerFootstepEvent;
    [SerializeField] private EventReference playerJumpEvent;
    [SerializeField] private EventReference playerLandEvent;
    [SerializeField] private EventReference playerDashEvent;
    [SerializeField] private EventReference playerDamageEvent;
    [SerializeField] private EventReference playerDeathEvent;

    [Header("Enemy")]
    [SerializeField] private EventReference enemyDeathEvent;
    [SerializeField] private EventReference enemyAttackEvent;
    [SerializeField] private EventReference enemyAggroEvent;

    [Header("Gameplay")]
    [SerializeField] private EventReference coreInvalidEvent;
    [SerializeField] private EventReference coreUnlockEvent;
    [SerializeField] private EventReference coreCollectedEvent;

    [SerializeField] private EventReference roomClearEvent;

    [SerializeField] private EventReference winEvent;

    [Header("User Interface")]
    [SerializeField] private EventReference uiTypewriterSoundEvent;
    [SerializeField] private EventReference uiButtonEnterEvent;
    [SerializeField] private EventReference uiButtonConfirmEvent;
    [SerializeField] private EventReference uiButtonExitEvent;

    [Header("Music")]
    [SerializeField] private EventReference ostMainMenu;
    [SerializeField] private EventReference ostGameplay;
    [SerializeField] private EventReference ostWinScreen;



    #endregion

    #region Music Others

    [SerializeField] private float musicFadeDuration = 3f;

    private EventInstance currentMusicInstance;
    private EventReference currentMusicEvent;
    private Coroutine musicFadeCoroutine;

    #endregion

    #region Player Play Methods

    public void PlayPlayerFootstep(GameObject player, SurfaceType surface)
    {
        if (playerFootstepEvent.IsNull)
            return;

        EventInstance instance = RuntimeManager.CreateInstance(playerFootstepEvent);

        instance.setParameterByName("Surface", (int)surface);

        RuntimeManager.AttachInstanceToGameObject(instance, player);

        instance.start();
        instance.release();
    }

    public void Play_Player_Jump(GameObject player)
    {
        PlayAttachedOneShot(playerJumpEvent, player);
    }

    public void Play_Player_Land(GameObject player)
    {
        PlayAttachedOneShot(playerLandEvent, player);
    }

    public void Play_Player_Dash(GameObject player)
    {
        PlayAttachedOneShot(playerDashEvent, player);
    }

    public void Play_Player_Damage(GameObject player)
    {
        PlayAttachedOneShot(playerDamageEvent, player);
    }

    public void Play_Player_Death(GameObject player)
    {
        PlayAttachedOneShot(playerDeathEvent, player);
    }

    public void Play_UI_TypewriterClack()
    {
        PlayGenericOneShot(uiTypewriterSoundEvent);
    }

    public void Play_UI_ButtonEnter()
    {
        PlayGenericOneShot(uiButtonEnterEvent);
    }

    public void Play_UI_ButtonConfirm()
    {
        PlayGenericOneShot(uiButtonConfirmEvent);
    }

    public void Play_UI_ButtonExit()
    {
        PlayGenericOneShot(uiButtonExitEvent);
    }

    #endregion

    #region Enemy Play Methods

    public void Play_Enemy_Death(GameObject enemy)
    {
        PlayAttachedOneShot(enemyDeathEvent, enemy);
    }

    public void Play_Enemy_Attack(GameObject enemy)
    {
        PlayAttachedOneShot(enemyAttackEvent, enemy);
    }

    public void Play_Enemy_Aggro(GameObject enemy)
    {
        PlayAttachedOneShot(enemyAggroEvent, enemy);
    }

    #endregion

    #region Gameplay Play Methods

    public void Play_Core_Invalid()
    {
        PlayGenericOneShot(coreInvalidEvent);
    }

    public void Play_Core_Unlock()
    {
        PlayGenericOneShot(coreUnlockEvent);
    }

    public void Play_Core_Collected()
    {
        PlayGenericOneShot(coreCollectedEvent);
    }

    public void Play_Room_Clear()
    {
        PlayGenericOneShot(roomClearEvent);
    }

    public void Play_Win()
    {
        PlayGenericOneShot(winEvent);
    }

    #endregion

    #region Music Methods

    public void Play_OST_MainMenu()
    {
        PlayMusic(ostMainMenu);
    }

    public void Play_OST_Gameplay()
    {
        PlayMusic(ostGameplay);
    }

    public void Play_OST_WinScreen()
    {
        PlayMusic(ostWinScreen);
    }

    public void PlayMusic(EventReference musicEvent)
    {
        if (musicEvent.IsNull)
            return;

        if (currentMusicEvent.Guid == musicEvent.Guid)
            return;

        if (musicFadeCoroutine != null)
            StopCoroutine(musicFadeCoroutine);

        musicFadeCoroutine = StartCoroutine(FadeToMusic(musicEvent));
    }

    public void StopMusic(float fadeTime = -1f)
    {
        if (!currentMusicInstance.isValid())
            return;

        if (fadeTime < 0f)
            fadeTime = musicFadeDuration;

        if (musicFadeCoroutine != null)
            StopCoroutine(musicFadeCoroutine);

        musicFadeCoroutine = StartCoroutine(FadeOutAndStop(fadeTime));
    }

    private IEnumerator FadeToMusic(EventReference newMusic)
    {
        float fadeTime = musicFadeDuration;

        if (currentMusicInstance.isValid())
        {
            FMOD.RESULT result;

            currentMusicInstance.getVolume(out float startVolume);

            float time = 0f;

            while (time < fadeTime)
            {
                time += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(time / fadeTime);

                currentMusicInstance.setVolume(
                    Mathf.Lerp(startVolume, 0f, t));

                yield return null;
            }

            currentMusicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            currentMusicInstance.release();
            currentMusicInstance.clearHandle();
        }

        currentMusicInstance = RuntimeManager.CreateInstance(newMusic);
        currentMusicEvent = newMusic;

        currentMusicInstance.setVolume(0f);
        currentMusicInstance.start();

        {
            float time = 0f;

            while (time < fadeTime)
            {
                time += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(time / fadeTime);

                currentMusicInstance.setVolume(t);

                yield return null;
            }

            currentMusicInstance.setVolume(1f);
        }

        musicFadeCoroutine = null;
    }

    private IEnumerator FadeOutAndStop(float fadeTime)
    {
        currentMusicInstance.getVolume(out float startVolume);

        float time = 0f;

        while (time < fadeTime)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / fadeTime);

            currentMusicInstance.setVolume(
                Mathf.Lerp(startVolume, 0f, t));

            yield return null;
        }

        currentMusicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        currentMusicInstance.release();
        currentMusicInstance.clearHandle();

        currentMusicEvent = default;
        musicFadeCoroutine = null;
    }

    #endregion

    #region Generic

    [Tooltip("Equivalent of AudioSource.Play(sound)")]
    public void PlayGenericOneShot(EventReference eventReference)
    {
        if (eventReference.IsNull)
            return;

        EventInstance instance = RuntimeManager.CreateInstance(eventReference);

        instance.start();
        instance.release();
    }

    [Tooltip("Plays a sound attached to an object")]
    public void PlayAttachedOneShot(EventReference eventReference, GameObject attachedObject)
    {
        if (eventReference.IsNull)
            return;

        RuntimeManager.PlayOneShotAttached(eventReference, attachedObject);
    }

    public void StopAllSfx()
    {
        RuntimeManager.GetBus("Bus:/SFX").stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    public void StopAllAudio()
    {
        RuntimeManager.GetBus("Bus:/").stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    private void OnDestroy()
    {
        if (currentMusicInstance.isValid())
        {
            currentMusicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            currentMusicInstance.release();
        }
    }

    #endregion
}