using UnityEngine;

public class GameplayMusicTrigger : MonoBehaviour
{
    private void OnEnable()
    {
        M_AudioManager.Instance.Play_OST_Gameplay();
    }
}
