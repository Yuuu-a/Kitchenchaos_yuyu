using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    public event EventHandler OnPlayerGrabbedObject;

    [SerializeField] private KitchenObjectSO KitchenObjectSO;
    public override void Interact(Player player)
    {
        if (!player.IsKitchenObject())
        {
            KitchenObject.SpawnKitchenObject(KitchenObjectSO, player);
            InteractServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void InteractServerRpc() 
    {
        InteractClientRpc();
    }

    [ClientRpc]
    private void InteractClientRpc() 
    {
        OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
    }
}
