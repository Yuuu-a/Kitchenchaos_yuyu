using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO KitchenObjectSO;

    public override void Interact(Player player)
    {
        Debug.Log($"[ClearCounter] Interact on {(IsServer ? "Server" : "Client")} IsSpawned={IsSpawned} CounterNetId={NetworkObjectId} CounterHasObject={IsKitchenObject()} PlayerNetId={player.NetworkObjectId} PlayerHasObject={player.IsKitchenObject()}");

        if (!IsKitchenObject())
        {
            if (player.IsKitchenObject())
            {
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else
            {
                //玩家和柜台都没有
            }
        }
        else
        {
            if (player.IsKitchenObject()) //玩家有东西
            {
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        KitchenObject.DestroyKitchenObject(GetKitchenObject());
                    }
                }
                else // 玩家有东西但不是盘子 柜台有盘子
                {

                    Debug.Log("柜台有盘子");
                    if (GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            KitchenObject.DestroyKitchenObject(player.GetKitchenObject());
                        }
                    }
                }
            }
            else
            {
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }


}
