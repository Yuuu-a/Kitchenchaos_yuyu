using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryMangerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private Transform IconContainer;
    [SerializeField] private Transform IconTemple;

    private void Awake()
    {
            IconTemple.gameObject.SetActive(false);
    }
    public void SetRecipeSO(RecipeSO recipeSO)
    {
        Text.text = recipeSO.recipeName;


        foreach (Transform child in IconContainer) //判断子对象是不是这个模板
        {
            if (child == IconTemple) continue;
            else
            {
                Destroy(child.gameObject);
            }
        }

        foreach (KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOList)
        {
            Transform IconTransform = Instantiate(IconTemple, IconContainer);
            IconTransform.gameObject.SetActive(true);

            IconTransform.GetComponent<Image>().sprite = kitchenObjectSO.sprite;
        }


    }
}
