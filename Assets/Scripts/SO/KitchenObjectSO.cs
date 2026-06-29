using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()] //必要的
public class KitchenObjectSO : ScriptableObject
{
    public Transform prefab;
    public Sprite sprite;
    public string objectName;
}
