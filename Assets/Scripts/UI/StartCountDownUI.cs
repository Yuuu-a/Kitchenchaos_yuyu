using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StartCountDownUI : MonoBehaviour
{
    [SerializeField] private  TextMeshProUGUI countdownText;
    private Animator animator;
    private int previousCountdownNumber;

    private const string COUNTDOWN = "Countdown"; 
    private void Start()
    {
        animator = GetComponent<Animator>();

        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;
        Hide();
    }

    private void KitchenGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsCountdownToStartActive())
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Update()
    {
        int countdownNumber = Mathf.CeilToInt(KitchenGameManager.Instance.GetCountdownToStartTimer());
        countdownText.text = countdownNumber.ToString();

        if(previousCountdownNumber != countdownNumber)
        {
            previousCountdownNumber = countdownNumber;
            animator.SetTrigger(COUNTDOWN);
        }

        SoundManager.Instance.PlayeCountdown();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
