using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public const string PLAYER_PREFS_BINDINGS = "inputBindings";
    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;
    //一个是 object（谁发的），一个是 EventArgs（带了什么数据）。
    public event EventHandler OnInteractAction; //定义一个事件广播给别的脚本 否则每个脚本都要定义PlayerInputActions
    public event EventHandler OnInteractActionAlter;
    public event EventHandler OnPause;
    public event EventHandler OnBindingRebind; //关闭显示的如何更改键位的界面

    public enum Binding
    {
        Move_Up,
        Move_Down,
        Move_Left,
        Move_Right,
        Interact,
        InteractAlter,
        Pause
    }

    private void Awake()
    {
        Instance = this;

        playerInputActions = new PlayerInputActions();

        if (PlayerPrefs.HasKey(PLAYER_PREFS_BINDINGS))
        {
            playerInputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PLAYER_PREFS_BINDINGS));
        }

        playerInputActions.Player.Enable();//实例化并且启用它

        playerInputActions.Player.Interact.performed += Interact_performed; //performed是表示按下的一瞬间 相当于getkeydown
        playerInputActions.Player.InteractAlter.performed += InteractAlter_performed;
        playerInputActions.Player.Pause.performed += Pause_performed;

    }

    private void OnDestroy() //因为PlayerInputActions还在程序中 一个场景跳转到别的场景 定义的事件会出现空引用等原因 最后一个api是释放资源
    {
        playerInputActions.Player.Interact.performed -= Interact_performed; 
        playerInputActions.Player.InteractAlter.performed -= InteractAlter_performed;
        playerInputActions.Player.Pause.performed -= Pause_performed;

        playerInputActions.Dispose(); //释放资源
    }

    private void Pause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPause?.Invoke(this, EventArgs.Empty);
    }

    private void InteractAlter_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractActionAlter?.Invoke(this, EventArgs.Empty); //后面的为空值
    }

    //这是一个回调函数（Callback）。当玩家触发 Interact 动作时，输入系统会自动调用这个方法并传入按键上下文数据 obj
    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj) //callbackcontext是performed那定义的 加这个参数是因为 定义performed传入的
    {
        OnInteractAction?.Invoke(this,EventArgs.Empty); //后面的为空值
        //一个是 object（谁发的），一个是 EventArgs（带了什么数据）。
    }

    public string GetBindingText(Binding binding)
    {
        switch (binding)
        {
            default:
            case Binding.Move_Up:
                return playerInputActions.Player.Move.bindings[1].ToDisplayString(); //不从0开始 是因为move中0是一个Vector2
            case Binding.Move_Down:
                return playerInputActions.Player.Move.bindings[2].ToDisplayString();
            case Binding.Move_Left:
                return playerInputActions.Player.Move.bindings[3].ToDisplayString();
            case Binding.Move_Right:
                return playerInputActions.Player.Move.bindings[4].ToDisplayString();
            case Binding.Interact:
                return playerInputActions.Player.Interact.bindings[0].ToDisplayString();
            case Binding.InteractAlter:
                return playerInputActions.Player.InteractAlter.bindings[0].ToDisplayString();
            case Binding.Pause:
                return playerInputActions.Player.Pause.bindings[0].ToDisplayString();
        }
    }

    public void RebindBinding(Binding binding, Action onActionRebound)
    {
        playerInputActions.Player.Disable();  //防止干扰

        InputAction inputAction;
        int bindingIndex;

        switch (binding)
        {
            default:
            case Binding.Move_Up:
                inputAction = playerInputActions.Player.Move;
                bindingIndex = 1;
                break;
            case Binding.Move_Down:
                inputAction = playerInputActions.Player.Move;
                bindingIndex = 2;
                break;
            case Binding.Move_Left:
                inputAction = playerInputActions.Player.Move;
                bindingIndex = 3;
                break;
            case Binding.Move_Right:
                inputAction = playerInputActions.Player.Move;
                bindingIndex = 4;
                break;
            case Binding.Interact:
                inputAction = playerInputActions.Player.Interact;
                bindingIndex = 0;
                break;
            case Binding.InteractAlter:
                inputAction = playerInputActions.Player.InteractAlter;
                bindingIndex = 0;
                break;
            case Binding.Pause:
                inputAction = playerInputActions.Player.Pause;
                bindingIndex = 0;
                break;
        }

        inputAction.PerformInteractiveRebinding(bindingIndex)  //unity提供的api 监听下一个按键输入
            .OnComplete(callback => {                          //监听完成后执行的逻辑 callback指的是重绑定的对象
                callback.Dispose();                            //需要释放 否则会内存泄漏
                playerInputActions.Player.Enable();
                onActionRebound();

                PlayerPrefs.SetString(PLAYER_PREFS_BINDINGS, playerInputActions.SaveBindingOverridesAsJson()); //记录重载的键位以json形式
                PlayerPrefs.Save();

                OnBindingRebind?.Invoke(this, EventArgs.Empty);//激活输入系统 再执行外部传入的委托 最后执行这个事件关闭提示ui
            })
            .Start(); //启动 前面只是逻辑
    }
    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();  //获取当前的值

        inputVector = inputVector.normalized; //向量归一化 斜向移动总向量依旧为1

        return inputVector;
    }
}
