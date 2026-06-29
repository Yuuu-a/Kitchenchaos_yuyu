using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayClockUI : MonoBehaviour
{
    [SerializeField] private Image ClockImage;
   

    private void Update()
    {
        ClockImage.fillAmount = KitchenGameManager.Instance.GetGamePlayingNormalize();
    }

}
