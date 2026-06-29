using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePasueUI : MonoBehaviour
{
    [SerializeField] private Button ResumeButton;
    [SerializeField] private Button MainMenuButton;
    [SerializeField] private Button OptionsButton;


    private void Awake()
    {
        ResumeButton.onClick.AddListener(() =>
        {
            KitchenGameManager.Instance.TogglePauseGame();
        });
        MainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.MainMenuScene);
        });
        OptionsButton.onClick.AddListener(() =>
        {
            Hide();
            OptionsUI.Instance.Show(Show); //鐢ㄤ簬閫夐」闈㈡澘鍏抽棴鏃? 鏄剧ず鐨剈i
        });
    }
    private void Start()
    {
        KitchenGameManager.Instance.OnPaused += UI_OnPaused;
        KitchenGameManager.Instance.OnUnpaused += UI_OnUnpaused;
        Hide(); //鏀惧湪鏈?鍚? 鍥犱负鏀剧涓?涓氨澶辨椿 浜嬩欢鐩戝惉涓嶄笂
    }
    private void UI_OnUnpaused(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void UI_OnPaused(object sender, System.EventArgs e)
    {
        Show();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true); 

        ResumeButton.Select();
    }
}
