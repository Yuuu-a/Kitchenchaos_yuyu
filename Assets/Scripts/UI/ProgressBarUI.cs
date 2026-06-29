using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] private GameObject hasProgressGameObject; //接口无法实例化 用对象获取

    private IHasProgress hasProgress; //要获取的接口

    private void Start()
    {
        hasProgress = hasProgressGameObject.GetComponent<IHasProgress>();
        if(hasProgress == null)
        {
            //Debug.LogError("出错");
        }
        hasProgress.OnProgressChanged += CuttingCounter_OnProgressChanged;

        barImage.fillAmount = 0;

        Hide();
    }

    private void CuttingCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
       barImage.fillAmount = e.ProgressNormalized;
        if (e.ProgressNormalized == 0 || e.ProgressNormalized == 1)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}
