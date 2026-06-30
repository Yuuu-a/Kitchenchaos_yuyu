using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class DeliveryManger : NetworkBehaviour
{
    public event EventHandler DeliverySuccess;
    public event EventHandler DeliveryFailed;
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;

    public static DeliveryManger Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;

    private List<RecipeSO> WaitingRecipeSOList; //存储实时客户订单
    private float spawnRecipeTimer = 4f;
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
        if(!IsServer) return; //只在服务器上生成订单

        spawnRecipeTimer -= Time.deltaTime;
        if(spawnRecipeTimer < 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if(KitchenGameManager.Instance.IsGamePlaying() && WaitingRecipeSOList.Count < spawnRecipeCounterMax)
            {
                int SpawnRecipeIndex = UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count);
                SpawnRecipeClientRpc(SpawnRecipeIndex);
            }
        }
    }

    [ClientRpc]
    private void SpawnRecipeClientRpc(int SpawnRecipeIndex) //给每个客户端发送订单生成的消息
    {
        RecipeSO recipeSO =  recipeListSO.recipeSOList[SpawnRecipeIndex]; //存储随机生成的订单
        WaitingRecipeSOList.Add(recipeSO);
        OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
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
                    DeliverRecipeSuccessServerRpc(i);
                    return;
                }
            }
            //提交失败
            DeliverIncorrectRecipeServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)] //允许客户端调用服务器端的函数
    private void DeliverIncorrectRecipeServerRpc() 
    {
        DeliverIncorrectRecipeClientRpc();
    }

    [ClientRpc]
    private void DeliverIncorrectRecipeClientRpc() 
    {
        DeliveryFailed?.Invoke(this, EventArgs.Empty);
    }

    [ServerRpc(RequireOwnership = false)]
    private void DeliverRecipeSuccessServerRpc(int waitingRecipeSOListIndex)
    {
        DeliverRecipeSuccessClientRpc(waitingRecipeSOListIndex);
    }

    [ClientRpc]
    private void DeliverRecipeSuccessClientRpc(int waitingRecipeSOListIndex)
    {
        successfulRecipeAmount++;
        WaitingRecipeSOList.RemoveAt(waitingRecipeSOListIndex);
        DeliverySuccess?.Invoke(this, EventArgs.Empty);
        OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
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
