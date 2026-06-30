using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetStaticData : MonoBehaviour //重置静态事件监听的方法 否则可能会多次监听
{
    private void Awake()
    {
        BaseCounter.ResetStaticData();
        CutCounter.ResetStaticData();
        TrashCounter.ResetStaticData();
        Player.ResetStaticData();
    }
}
