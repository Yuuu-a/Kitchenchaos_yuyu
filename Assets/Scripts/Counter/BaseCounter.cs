using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

public class BaseCounter : NetworkBehaviour, IKitchenObjectParent
{
    public static event EventHandler OnAnyObjectHere;

    [SerializeField] private Transform counterTopPoint; //番茄在板上的位置
    private KitchenObject kitchenObject;

    public static void ResetStaticData()
    {
        OnAnyObjectHere = null;
    }
    public virtual void Interact(Player player)
    {
        Debug.Log("BaseCounter.Interact");
    }

    public virtual void InteractAlternate(Player player)
    {
        Debug.Log("BaseCounter.InteractAlternate");
    }


    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }

    public void SetKitchenObject(KitchenObject kitchenObject)
    {
        this.kitchenObject = kitchenObject;
        if(kitchenObject != null)
        {
            OnAnyObjectHere?.Invoke(this, EventArgs.Empty);
        }
    }

    public KitchenObject GetKitchenObject() { return kitchenObject; }

    public void ClearKitchenObject()
    {
        this.kitchenObject = null;
    }

    public bool IsKitchenObject()
    {
        return kitchenObject != null;
    }

    public NetworkObject GetNetworkObject()
    {
        return NetworkObject;
    }
}
