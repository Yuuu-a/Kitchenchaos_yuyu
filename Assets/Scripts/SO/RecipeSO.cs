using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()] //出现在创建列表
public class RecipeSO : ScriptableObject
{
    public List<KitchenObjectSO> kitchenObjectSOList;
    public string recipeName;
}
