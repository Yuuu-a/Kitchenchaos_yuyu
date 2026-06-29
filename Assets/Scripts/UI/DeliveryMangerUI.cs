using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryMangerUI : MonoBehaviour
{
    [SerializeField] private Transform RecipeContainer; //父对象
    [SerializeField] private Transform RecipeTemple;    //模板

    private void Awake()
    {
        RecipeTemple.gameObject.SetActive(false);
    }

    private void Start()
    {
        DeliveryManger.Instance.OnRecipeCompleted += UIManger_OnRecipeCompleted;
        DeliveryManger.Instance.OnRecipeSpawned += UIManger_OnRecipeSpawned;
        UpdateVisual();
    }

    private void UIManger_OnRecipeSpawned(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void UIManger_OnRecipeCompleted(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        foreach (Transform child in RecipeContainer) //判断子对象是不是这个模板
        {
            if (child == RecipeTemple) continue;
            else
            {
                Destroy(child.gameObject);
            }
        }

        foreach (RecipeSO recipeSO in DeliveryManger.Instance.GetRecipeListSO())
        {
            Transform recipeTransform = Instantiate(RecipeTemple, RecipeContainer);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeliveryMangerSingleUI>().SetRecipeSO(recipeSO);
        }

    }

}
