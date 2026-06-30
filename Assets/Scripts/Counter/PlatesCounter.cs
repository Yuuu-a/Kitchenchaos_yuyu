using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnPlateSpawned;
    public event EventHandler OnPlateMoved;

    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    private float spawnPlateTimer; //计时器
    private float spawnPlateTimerMax = 4f;
    private int spawnPlateCount;
    private int spawnPlateCountMax = 4;

    private void Update()
    {
        spawnPlateTimer += Time.deltaTime;
        if(spawnPlateTimer > spawnPlateTimerMax)
        {
            spawnPlateTimer = 0; //归零下面写逻辑

            if(KitchenGameManager.Instance.IsGamePlaying() && spawnPlateCount < spawnPlateCountMax)
            {
                spawnPlateCount++;

                OnPlateSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public override void Interact(Player player)
    {
        if (!player.IsKitchenObject())
        {
            if (spawnPlateCount > 0)
            {
                KitchenObject.SpawnKitchenObject(kitchenObjectSO, player);

                InteractLogicServerRpc();
            }
        }
        
    }

    [ServerRpc(RequireOwnership = false)]
    private void InteractLogicServerRpc() {
        InteractLogicClientRpc();
    }

    [ClientRpc]
    private void InteractLogicClientRpc() {
        spawnPlateCount--;

        OnPlateMoved?.Invoke(this, EventArgs.Empty);
    }
}
