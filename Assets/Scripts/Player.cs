using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;

public class Player : NetworkBehaviour, IKitchenObjectParent
{
    //public static Player Instance {  get; private set; }
    public static event EventHandler OnAnyPlayerSpawned;
    public static event EventHandler OnAnyPickedSomething;


    public static void ResetStaticData() { //重置静态数据
        OnAnyPlayerSpawned = null;
    }
    public event EventHandler OnPickSomething;
    public event EventHandler<OnSelectedCounterChangeArgs> OnSelectedCounterChange;

    public class OnSelectedCounterChangeArgs: EventArgs
    {
        public BaseCounter selectedCounter;
    }

    private KitchenObject kitchenObject;

    [SerializeField] private Transform KitchenObjectParentTopPoint; //番茄在板上的位置
    [SerializeField] private float MoveSpeed = 7.0f; //设置为私有 减少复杂度 其他类无法访问
    //[SerializeField] private GameInput gameInput; //挂载一个有GameInput脚本的空对象 可以重复使用这个对象 并且直接实例化会消耗内存
    public static Player LocalInstance { get; private set; } 

    private bool isWalking; //判断条件 变量首字母小写 私有更安全 定义一个公共方法来获取
    private Vector3 lastDir;
    private BaseCounter selectdeCounter;


    

    private void Start()
    {
        GameInput.Instance.OnInteractAction += GameInput_OnInteractAction;
        GameInput.Instance.OnInteractActionAlter += GameInput_OnInteractActionAlter;
    }

    public override void OnNetworkSpawn() //重写父类方法 这个方法在网络对象生成时调用
    {
        if (IsOwner)
        {
            LocalInstance = this;
        }

        OnAnyPlayerSpawned?.Invoke(this, EventArgs.Empty);
    }

    private void GameInput_OnInteractActionAlter(object sender, EventArgs e)
    {
        if (!KitchenGameManager.Instance.IsGamePlaying()) return;

        if (selectdeCounter != null)
        {
            selectdeCounter.InteractAlternate(this);
        }
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        if (!KitchenGameManager.Instance.IsGamePlaying()) return;

        if (selectdeCounter != null)
        {
            selectdeCounter.Interact(this);
        }
    }

    private void Update()
    {
        if(!IsOwner) return; //如果不是本地玩家就不执行下面的代码
        HandleMovement();
        HandleInteractions();
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    public void HandleInteractions()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0, inputVector.y);

        if(moveDir != Vector3.zero)
        {
            lastDir = moveDir;
        }

        float moveDistance = 2.0f;

        if (Physics.Raycast(transform.position,lastDir, out RaycastHit raycastHit,moveDistance))
        {
            if(raycastHit.transform.TryGetComponent(out BaseCounter baseCounter))
            {
               if(baseCounter != selectdeCounter)
                {
                   SetSelectedCounter(baseCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }

    }

    public void HandleMovement()
    {

        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0, inputVector.y); //直接转化vector2 是横向和高度移动 需要转为vector3

        float moveDistance = MoveSpeed * Time.deltaTime;
        float playerRadius = .7f;
        float playerHeight = 2f; //定义玩家半径和高度 方便后续使用

        //下面这个方法返回一个bool 如果前面有物体就会返回true 能否移动取反即可 第一第二变量是胶囊底部和高度 第三是半径 第四是方向 第五是距离
        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDir, moveDistance);
        if (!canMove) //先判断这个向量是否有x方向的 如果有检测碰撞 再检测是否有z
        {
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0);
            canMove = (moveDir.x > +0.5f || moveDir.x < -0.5f) && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirX, moveDistance);

            if (canMove)
            {
                moveDir = moveDirX;
            }
            else
            {
                Vector3 moveDirZ = new Vector3(0, 0, moveDir.z);
                canMove = (moveDir.z > +0.5f || moveDir.z < -0.5f) && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirZ, moveDistance);

                if (canMove)
                {
                    moveDir = moveDirZ;
                }
                else
                {
                    //x和z方向上都没有可移动的
                }
            }
        }
        if (canMove) //实现碰撞检测
        {
            transform.position += moveDir * moveDistance; //乘上帧更新时间 这样帧率变化移速不会变
        }

        isWalking = moveDir != Vector3.zero;    //判断输入向量是否为原点 不是则说明移动了

        float rotateSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);
    } //负责输入部分 GameInput返回vector2

    public void SetSelectedCounter(BaseCounter baseCounter)
    {
        this.selectdeCounter = baseCounter;

        OnSelectedCounterChange?.Invoke(this, new OnSelectedCounterChangeArgs
        {
            selectedCounter = selectdeCounter //后面的是射线检测的counter 前面的是这个类定义的
        });
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return KitchenObjectParentTopPoint;
    }

    public void SetKitchenObject(KitchenObject kitchenObject) //获取物体以及音效
    {
        this.kitchenObject = kitchenObject;

        OnPickSomething?.Invoke(this, EventArgs.Empty);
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
