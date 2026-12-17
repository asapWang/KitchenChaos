using UnityEngine;
using System;
using System.Collections;
using UnityEngine.InputSystem;

public class InputSystem : MonoBehaviour
{
    public static InputSystem Instance;
    private InputActions inputActions;
    //定义常量，表示按键绑定信息的键名
    private const string Player_Input_Rebinds = "PlayerInputRebinds";
    //与ClearCounter交流事件
    public event EventHandler OnInteractAction;
    public event EventHandler OnInteractAlternativeAction;
    public event EventHandler OnPauseAction;
    //键位名称枚举
    public enum Binding
    {
        Move_Up,
        Move_Down,
        Move_Left,
        Move_Right,
        Interact,
        Interact_Alternate,
        Pause,
        Gamepad_Interact,
        Gamepad_Interact_Alternate,
        Gamepad_Pause,
        Gamepad_Move
    }
    void Awake()
    {
        Instance = this;
        inputActions = new InputActions();
        //加载保存的按键绑定信息，如果有的话
        if (PlayerPrefs.HasKey(Player_Input_Rebinds))
        {
            //为什么可以用PlayerPrefs保存按键绑定信息，因为InputActions有一个特别方便的方法，SaveBindingOverridesAsJson()方法会把当前输入动作的所有绑定覆盖信息保存成一个JSON字符串
            //InputActions有一个特别方便的方法，LoadBindingOverridesFromJson()方法会把保存的JSON字符串加载到输入动作中，恢复之前的绑定设置
            inputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(Player_Input_Rebinds));
        }
        //inputActions.Enable() 才真正启用 .inputactions 资源配置好的按键,如果上面没读到保存的按键绑定信息，就会启用默认的按键绑定
        inputActions.Enable();
        //事件的好处就是解耦合，并且不需要每一帧都检测，但是新输入系统的自带事件，底层其实还是每帧检测，只不过在我们代码层面简化了不需要考虑这些
        inputActions.Player.Interact.performed += AllowInteraction;
        inputActions.Player.InteractAlternative.performed += AllowInteractionAlternative;
        inputActions.Player.Pause.performed += AllowPause;
    }
    //onDestroy是unity自带的回调函数，在对象被销毁时调用
    //取消订阅并销毁输入系统
    private void OnDestroy()
    {
        inputActions.Player.Interact.performed -= AllowInteraction;
        inputActions.Player.InteractAlternative.performed -= AllowInteractionAlternative;
        inputActions.Player.Pause.performed -= AllowPause;   
        inputActions.Dispose();
    }
    public Vector2 GetMovementInput()
    {
        Vector2 movePosition = inputActions.Player.Move.ReadValue<Vector2>();
        movePosition = movePosition.normalized;
        return movePosition;
    }

    private void AllowInteraction(InputAction.CallbackContext context)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }
    private void AllowInteractionAlternative(InputAction.CallbackContext context)
    {
        OnInteractAlternativeAction?.Invoke(this, EventArgs.Empty);
    }
    private void AllowPause(InputAction.CallbackContext context)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }
    //获取按键绑定文本
    public string GetBindingText(Binding binding)
    {
        switch (binding)
        {
            default:
            case Binding.Move_Up:
            //ToDisplayString()方法会根据绑定的输入设备类型，只返回按键的名称，而不是完整的路径，这样UI显示更友好
            //绑定的索引是单列索引，根据InputActions里面的顺序来的，下列四个的父对象WASD的索引是0
                return inputActions.Player.Move.bindings[1].ToDisplayString();
            case Binding.Move_Down:
                return inputActions.Player.Move.bindings[2].ToDisplayString();
            case Binding.Move_Left:
                return inputActions.Player.Move.bindings[3].ToDisplayString();
            case Binding.Move_Right:
                return inputActions.Player.Move.bindings[4].ToDisplayString();
            case Binding.Interact:
                return inputActions.Player.Interact.bindings[0].ToDisplayString();
            case Binding.Interact_Alternate:
                return inputActions.Player.InteractAlternative.bindings[0].ToDisplayString();
            case Binding.Pause:
                return inputActions.Player.Pause.bindings[0].ToDisplayString();
            case Binding.Gamepad_Interact:
                return inputActions.Player.Interact.bindings[1].ToDisplayString();
            case Binding.Gamepad_Interact_Alternate:
                return inputActions.Player.InteractAlternative.bindings[1].ToDisplayString();
            case Binding.Gamepad_Pause:
                return inputActions.Player.Pause.bindings[1].ToDisplayString();
            case Binding.Gamepad_Move:
                return inputActions.Player.Move.bindings[10].ToDisplayString();
        }
    }
    //重新绑定按键
    public void RebindBinding(Binding binding, Action onRebindFinished)
    {
        //先禁用输入系统，防止在重新绑定过程中触发其他输入事件
        inputActions.Player.Disable();
        //根据绑定的枚举类型，找到对应的输入动作和绑定索引
        InputAction inputAction;
        int bindingIndex;
        switch (binding)
        {
            default:
            case Binding.Move_Up:
                inputAction = inputActions.Player.Move;
                bindingIndex = 1;
                break;
            case Binding.Move_Down:
                inputAction = inputActions.Player.Move;
                bindingIndex = 2;
                break;
            case Binding.Move_Left:
                inputAction = inputActions.Player.Move;
                bindingIndex = 3;
                break;
            case Binding.Move_Right:
                inputAction = inputActions.Player.Move;
                bindingIndex = 4;
                break;
            case Binding.Interact:
                inputAction = inputActions.Player.Interact;
                bindingIndex = 0;
                break;
            case Binding.Interact_Alternate:
                inputAction = inputActions.Player.InteractAlternative;
                bindingIndex = 0;
                break;
            case Binding.Pause:
                inputAction = inputActions.Player.Pause;
                bindingIndex = 0;
                break;
            case Binding.Gamepad_Interact:
                inputAction = inputActions.Player.Interact;
                bindingIndex = 1;
                break;
            case Binding.Gamepad_Interact_Alternate:
                inputAction = inputActions.Player.InteractAlternative;
                bindingIndex = 1;
                break;
            case Binding.Gamepad_Pause:
                inputAction = inputActions.Player.Pause;
                bindingIndex = 1;
                break;
    
        }

        // 开始重新绑定
        //performInteractiveRebinding()是改键方法，返回一个改键操作对象，调用start()方法后才会监听
        //OnComplete()方法是返回的改键操作对象里的回调函数，里面要传一个委托让本地委托等于它，当检测到改键完成后，会执行本地委托，也就是执行里面这一大段代码
        //本地委托要传入的参数是改键操作对象，执行本地委托时会传入this，下面的callback会自动推导出等于本地this，callback叫什么名都行，只要能引用到它就行
        //执行里面有一个dispose()方法，调用后会释放掉执行改键用到的一系列资源，防止内存泄漏      
        
        //要加一个WithCancelingThrough()方法，传入一个按键路径，当玩家按下这个按键时，会取消改键操作，释放对应资源
        //为什么要加取消改键操作？因为Input System 会给 Move 这类非 Button 动作默认加上 Esc 取消，如果不处理，玩家按下 Esc 键时，改键操作会被取消，但其余事情都没有处理，所有统一规定按下 Esc 键时，取消改键操作，并且恢复输入系统的启用状态
        //OnCancel()方法是返回的改键操作对象里的回调函数，里面要传一个委托让本地委托等于它，当检测到改键取消后，会执行本地委托，也就是执行里面这一大段代码
        //为什么要用协程？因为如果玩家按下Esc键取消改键操作，OnCancel()方法会立即执行，而此时Esc键的按下事件也会被传递给游戏的暂停动作，导致游戏暂停和改键同时触发，所以要等本次Esc处理结束再恢复输入
        inputAction.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnCancel(operation =>
            {
                operation.Dispose();
                StartCoroutine(RestoreInputAfterRebindCancel(onRebindFinished));
            })
            .OnComplete(callback =>
            {
                callback.Dispose();
                //保存新的绑定信息到PlayerPrefs，方便下次打开游戏时加载
                //InputActions有一个特别方便的方法，SaveBindingOverridesAsJson()方法会把当前输入动作的所有绑定覆盖信息保存成一个JSON字符串
                PlayerPrefs.SetString(Player_Input_Rebinds, inputActions.SaveBindingOverridesAsJson());
                //重新启用输入系统
                inputActions.Player.Enable();
                // 重新绑定完成后，调用回调函数关闭提示UI，并且刷新显示的按键绑定文本
                /*
                你在 OptionsUI.PressRebindButton() 中传入了：
                InputSystem.Instance.RebindBinding(binding, () =>
                {
                    UpdateVisual();
                    pressToRebindKeyTransform.gameObject.SetActive(false);
                });
                */
                onRebindFinished();
            })
            .Start();
        /*
        下面就是返回的改键操作对象的源码，里面有一个OnComplete()方法，传入一个委托，当检测到改键完成后，会执行这个委托
            public sealed class RebindingOperation : IDisposable
        {
            // 1. 内部定义一个私有变量，用来存你通过 OnComplete 交过来的那段 Lambda 代码
            private Action<RebindingOperation> m_OnComplete;

            // 2. 当你的代码调用 .OnComplete(...) 时执行这里
            public RebindingOperation OnComplete(Action<RebindingOperation> action)
            {
                // 只是把你传进来的“函数”存进抽屉里，此时并不执行它！
                m_OnComplete = action; 
                
                // 返回 this（改键对象自己），以便你在后面能继续点出 .Start()
                return this; 
            }

            // 3. 未来玩家真的按下了某个新键，系统内部触发完成逻辑时执行这里
            private void FinishRebinding()
            {
                // ... (完成修改按键绑定的底层操作) ...

                // 【核心时刻】：调用当初存起来的 Lambda 函数，
                // 并将当前正在干活的改键操作对象自己（this）作为【实参】传进去！
                m_OnComplete?.Invoke(this); 
            }
        }
        */
    }

    private IEnumerator RestoreInputAfterRebindCancel(Action onRebindFinished)
    {
        // 等本次 Esc 处理结束再恢复输入，避免它同时触发游戏的暂停动作。
        yield return null;
        inputActions.Player.Enable();
        onRebindFinished();
    }
}
