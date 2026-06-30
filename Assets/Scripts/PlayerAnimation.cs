using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerAnimation : NetworkBehaviour //该脚本应该挂载在动画层 与父对象逻辑层分开
{
    private const string IS_WALKING = "IsWalking"; //animation controller里的判断条件名称

    [SerializeField]private Player player;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();    //获取组件
    }

    private void Update()
    {
        if(!IsOwner) return; //如果不是本地玩家就不执行
        animator.SetBool(IS_WALKING,player.IsWalking()); //设置controller里的变量状态 第一个是名称第二个是状态
    }

}
