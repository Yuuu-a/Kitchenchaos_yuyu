using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class TrashCounter : BaseCounter
{

    public static event EventHandler OnAnyObjectPlacedHere;
    public override void Interact(Player player)
    {
        if (player.IsKitchenObject())
        {
            KitchenObject.DestroyKitchenObject(player.GetKitchenObject());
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
        OnAnyObjectPlacedHere?.Invoke(this, EventArgs.Empty);
    }

    new public static void ResetStaticData()
    {
        OnAnyObjectPlacedHere = null;
    }
}
