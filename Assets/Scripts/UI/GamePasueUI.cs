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
            OptionsUI.Instance.Show(Show); //用于选项面板关闭时 显示的ui
        });
    }
    private void Start()
    {
        KitchenGameManager.Instance.OnPaused += UI_OnPaused;
        KitchenGameManager.Instance.OnUnpaused += UI_OnUnpaused;
        Hide(); //放在最后 因为放第一个就失活 事件监听不上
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
