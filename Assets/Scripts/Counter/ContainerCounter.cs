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
        Debug.Log($"[ContainerCounter] Interact on {(IsServer ? "Server" : "Client")} IsSpawned={IsSpawned} CounterNetId={NetworkObjectId} PlayerNetId={player.NetworkObjectId} PlayerHasObject={player.IsKitchenObject()}");

        if (!player.IsKitchenObject())
        {
            KitchenObject.SpawnKitchenObject(KitchenObjectSO, player);
            InteractServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void InteractServerRpc(ServerRpcParams serverRpcParams = default)
    {
        Debug.Log($"[ContainerCounter] InteractServerRpc on server CounterNetId={NetworkObjectId} SenderClientId={serverRpcParams.Receive.SenderClientId}");
        InteractClientRpc();
    }

    [ClientRpc]
    private void InteractClientRpc()
    {
        Debug.Log("rpc执行");
        Debug.Log($"[ContainerCounter] InteractClientRpc on {(IsServer ? "Server" : "Client")} CounterNetId={NetworkObjectId}");
        OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
    }
}
