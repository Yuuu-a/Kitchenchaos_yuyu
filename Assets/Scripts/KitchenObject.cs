using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class KitchenObject : NetworkBehaviour
{

    [SerializeField] private KitchenObjectSO KitchenObjectSO;

    private FollowTransform followTransform;
    private IKitchenObjectParent kitchenObjectParent;
    public KitchenObjectSO GetKitchenObjectSO()
    {
        return KitchenObjectSO;
    }

    protected virtual void Awake()
    {
        followTransform = GetComponent<FollowTransform>();
    }

    public void SetKitchenObjectParent(IKitchenObjectParent kitchenObjectParent)
    {
        NetworkObject parentNetworkObject = kitchenObjectParent.GetNetworkObject();
        Debug.Log($"[KitchenObject] SetKitchenObjectParent request on {(IsServer ? "Server" : "Client")} ObjectNetId={NetworkObjectId} ObjectSpawned={IsSpawned} ParentNetId={parentNetworkObject.NetworkObjectId} ParentSpawned={parentNetworkObject.IsSpawned}");

        SetKitchenObjectParentServerRpc(parentNetworkObject);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SetKitchenObjectParentServerRpc(NetworkObjectReference kitchenObjectParentNetworkObjectReference)
    {
        Debug.Log($"[KitchenObject] SetKitchenObjectParentServerRpc ObjectNetId={NetworkObjectId}");
        SetKitchenObjectParentClientRpc(kitchenObjectParentNetworkObjectReference);
    }

    [ClientRpc]
    private void SetKitchenObjectParentClientRpc(NetworkObjectReference kitchenObjectParentNetworkObjectReference)
    {
        bool parentFound = kitchenObjectParentNetworkObjectReference.TryGet(out NetworkObject kitchenObjectParentNetworkObject);
        Debug.Log($"[KitchenObject] SetKitchenObjectParentClientRpc on {(IsServer ? "Server" : "Client")} ObjectNetId={NetworkObjectId} ParentFound={parentFound}");

        if (!parentFound || kitchenObjectParentNetworkObject == null)
        {
            Debug.LogError("[KitchenObject] Parent NetworkObject was not found on client.");
            return;
        }

        IKitchenObjectParent kitchenObjectParent = kitchenObjectParentNetworkObject.GetComponent<IKitchenObjectParent>();

        if (this.kitchenObjectParent != null)
        {
            this.kitchenObjectParent.ClearKitchenObject();
        }

        this.kitchenObjectParent = kitchenObjectParent;

        if (kitchenObjectParent.IsKitchenObject())
        {
            Debug.LogError("已经有一个kitchenObject了");
        }

        kitchenObjectParent.SetKitchenObject(this);

        followTransform.SetTargetTransform(kitchenObjectParent.GetKitchenObjectFollowTransform());
    }
    public IKitchenObjectParent GetKitchenObjectParent()
    {
        return kitchenObjectParent;
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void ClearKitchenObjectOnParent()
    {
        kitchenObjectParent.ClearKitchenObject();
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenOject)
    {
        if (this is PlateKitchenObject)
        {
            plateKitchenOject = this as PlateKitchenObject;
            return true;
        }
        else
        {
            plateKitchenOject = null;
            return false;
        }
    }

    public static void SpawnKitchenObject(KitchenObjectSO kitchenObjectSO, IKitchenObjectParent kitchenObjectParent)
    {
        KitchenGameMultiplayer.Instance.SpawnKitchenObject(kitchenObjectSO, kitchenObjectParent);
    }

    public static void DestroyKitchenObject(KitchenObject kitchenObject)
    {
        KitchenGameMultiplayer.Instance.DestroyKitchenObject(kitchenObject);
    }
}
