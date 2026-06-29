using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SoundManager : MonoBehaviour
{
    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";
    public static SoundManager Instance { get; private set; }

    private float volume = .5f; //作为ui的音量

    [SerializeField] private AudioClipsRefsSO audioClipsRefsSO;

    private void Awake()
    {
        Instance = this;

        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME,.5f); //后面的是默认值
    }
    private void Start() //注意静态类属于类 切换场景后会出问题应该重置
    {
        DeliveryManger.Instance.DeliverySuccess += DeliveryManger_DeliverySuccess;
        DeliveryManger.Instance.DeliveryFailed += DeliberyManger_DeliveryFailed;
        CutCounter.OnAnyCut += CutCounter_OnAnyCut;
        //Player.Instance.OnPickSomething += Player_OnPickSomething;
        BaseCounter.OnAnyObjectHere += BaseCounter_OnAnyObjectHere;
        TrashCounter.OnAnyObjectPlacedHere += TrashCounter_OnAnyObjectHere;
    }

    private void TrashCounter_OnAnyObjectHere(object sender, System.EventArgs e)
    {
        TrashCounter trashCounter = (TrashCounter)sender;
        PlaySound(audioClipsRefsSO.objectDrop, trashCounter.transform.position);
    }

    private void BaseCounter_OnAnyObjectHere(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioClipsRefsSO.objectDrop, baseCounter.transform.position);
    }

    private void Player_OnPickSomething(object sender, System.EventArgs e)
    {
        Player player = (Player)sender;
        PlaySound(audioClipsRefsSO.objectPickup, player.transform.position);
    }

    private void CutCounter_OnAnyCut(object sender, System.EventArgs e)
    {
        CutCounter cutCounter = (CutCounter)sender;
        PlaySound(audioClipsRefsSO.chop, cutCounter.transform.position);

    }

    private void DeliberyManger_DeliveryFailed(object sender, System.EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsRefsSO.deliveryFail, deliveryCounter.transform.position);

    }

    private void DeliveryManger_DeliverySuccess(object sender, System.EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsRefsSO.deliverySuccess, deliveryCounter.transform.position);
    }

    public void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        PlaySound(audioClipArray[Random.Range(0, audioClipArray.Length)], position, volume);
    }
    public void PlaySound(AudioClip audioClip, Vector3 position, float volumeMultiplier = 1f)
    {

        AudioSource.PlayClipAtPoint(audioClip, position, volumeMultiplier*volume);
    }

    public void ChangeVolume()
    {
        volume += .1f;
        if (volume > 1f)
        {
            volume = 0f;
        }

        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME,volume);
        PlayerPrefs.Save(); //设置并存档
    }

    public float GetVolume()
    {
        return volume;
    }


    public void PlayeSoundFootStep(Vector3 position, float volume = 1f)
    {
        PlaySound(audioClipsRefsSO.footstep,position,volume);
    }
    public void PlayeCountdown()
    {
        PlaySound(audioClipsRefsSO.warning, Vector3.zero);
    }
}
