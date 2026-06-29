using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSO KitchenObjectSO;

    private IKitchenObjectParent kitchenObjectParent;
    public KitchenObjectSO GetKitchenObjectSO()
    {
        return KitchenObjectSO; 
    }
    
    public void SetKitchenObjectParent(IKitchenObjectParent kitchenObjectParent) //实现菜品的移动
    {
        if(this.kitchenObjectParent != null)
        {
            this.kitchenObjectParent.ClearKitchenObject(); //如果已经属于某个类 清楚
        }

        this.kitchenObjectParent = kitchenObjectParent;

        if (this.kitchenObjectParent.IsKitchenObject())
        {
            Debug.LogError("已经存在一个KitchenObjectParent"); //判断是否有菜品 有就不生成
            return;
        }

        kitchenObjectParent.SetKitchenObject(this);

        transform.SetParent(kitchenObjectParent.GetKitchenObjectFollowTransform()); //将父对象设为传入的类
        transform.localPosition = Vector3.zero;
    }
    public IKitchenObjectParent GetKitchenObjectParent()
    {
        return kitchenObjectParent;
    }

    public void DestroySelf()
    {
        kitchenObjectParent.ClearKitchenObject();
        Destroy(gameObject);
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenOject)
    {
        if(this is PlateKitchenObject)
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

    public static KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSO, IKitchenObjectParent IkitchenObjectParent)
    {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab);
        KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();

        kitchenObject.SetKitchenObjectParent(IkitchenObjectParent);

        return kitchenObject;
    }
}
