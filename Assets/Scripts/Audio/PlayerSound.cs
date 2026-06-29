using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    private Player player;
    private float footStepTimer;
    private float footStepTimerMax = .1f; //间隔0.1秒再播放走路音频

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        footStepTimer -= Time.deltaTime;
        if(footStepTimer < 0f)
        {
            footStepTimer = footStepTimerMax;
            if (player.IsWalking())
            {
                float volume = 1f;
   
                SoundManager.Instance.PlayeSoundFootStep(player.transform.position,volume);
            }
        }
    }
}
