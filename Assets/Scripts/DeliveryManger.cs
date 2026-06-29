using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManger : MonoBehaviour
{
    public event EventHandler DeliverySuccess;
    public event EventHandler DeliveryFailed;
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;

    public static DeliveryManger Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;

    private List<RecipeSO> WaitingRecipeSOList; //存储实时客户订单
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int spawnRecipeCounterMax = 4;
    private int successfulRecipeAmount;

    private void Awake()
    {
        Instance = this;
        WaitingRecipeSOList = new List<RecipeSO>();
    }

    public void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if(spawnRecipeTimer < 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if(KitchenGameManager.Instance.IsGamePlaying() && WaitingRecipeSOList.Count < spawnRecipeCounterMax)
            {
                RecipeSO recipeSO =  recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)]; //存储随机生成的订单
                WaitingRecipeSOList.Add(recipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i = 0; i < WaitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipe = WaitingRecipeSOList[i]; //遍历订单
            if(waitingRecipe.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {
                bool plateMatchRecipe = true; //默认为真 如果有菜品找不到就为假
                foreach(KitchenObjectSO RecipeKitchenObjectSO in waitingRecipe.kitchenObjectSOList) //遍历订单的菜
                {
                    bool found = false;
                    foreach(KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())//遍历盘子的菜
                    {
                        if(plateKitchenObjectSO == RecipeKitchenObjectSO)
                        {
                            found = true; break; 
                        }
                    }

                    if (!found)
                    {
                        plateMatchRecipe = false;//没找到 匹配结果设为false
                    }
                }

                if (plateMatchRecipe)
                {
                    WaitingRecipeSOList.Remove(waitingRecipe);
                    successfulRecipeAmount++;
                    DeliverySuccess?.Invoke(this, EventArgs.Empty);
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
            //提交失败
            DeliveryFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public List<RecipeSO> GetRecipeListSO()
    {
        return WaitingRecipeSOList;
    }

    public int GetRecipeDeliveryAmount()
    {
        return successfulRecipeAmount;
    }
}
