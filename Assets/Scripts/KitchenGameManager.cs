using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class KitchenGameManager : NetworkBehaviour //绠＄悊娓告垙杩涚▼
{
    public static KitchenGameManager Instance { get; private set; }
    public event EventHandler OnPaused;//ui
    public event EventHandler OnUnpaused;

    public enum State
    {
        WaitingToStart,
        CountdowmToStart,
        GamePlaying,
        GameOver
    }

    private NetworkVariable<State> state = new NetworkVariable<State>(State.WaitingToStart);
    private NetworkVariable<float> countdownToStartTimer = new NetworkVariable<float>(3f);
    private NetworkVariable<float> gamePlayingTimer = new NetworkVariable<float>(0f);
    private float GamePlayingTimerMax = 20f;
    private bool isGamePaused;
    private bool isLocalPlayerReady;

    public event EventHandler OnStateChanged;

    public event EventHandler OnLocalPlayerReadyChanged;

    Dictionary<ulong, bool> playerReadyDictionary;

    private void Awake()
    {
        Instance = this;

        playerReadyDictionary = new Dictionary<ulong, bool>();

    }

    private void Start()
    {
        GameInput.Instance.OnPause += GameManager_OnPause; //暂停
        GameInput.Instance.OnInteractAction += Instance_OnInteractAction;//交互
    }

    public override void OnNetworkSpawn()
    {
        state.OnValueChanged += State_OnValueChanged; //状态改变执行逻辑
    }

    private void State_OnValueChanged(State previousValue, State newValue)
    {
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Instance_OnInteractAction(object sender, EventArgs e)
    {
        if (state.Value == State.WaitingToStart)
        {
            isLocalPlayerReady = true;

            OnLocalPlayerReadyChanged?.Invoke(this, EventArgs.Empty); //注意顺序

            SetPlayerReadyServerRpc(); //通知服务器本机玩家已准备就绪
        }
    }

    [ServerRpc(RequireOwnership = false)] //有问题
    private void SetPlayerReadyServerRpc(ServerRpcParams serverRpcParams = default)
    {
        playerReadyDictionary[serverRpcParams.Receive.SenderClientId] = true;

        //检查所有玩家是否都已准备就绪
        bool allPlayersReady = true;
        foreach (ulong clientid in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (!playerReadyDictionary.ContainsKey(clientid) || !playerReadyDictionary[clientid])
            {
                allPlayersReady = false;
                break;
            }
        }

        if (allPlayersReady)
        {
            Debug.Log("所有玩家已准备就绪，开始游戏倒计时");
            state.Value = State.CountdowmToStart;
        }

    }

    private void GameManager_OnPause(object sender, EventArgs e)
    {
        TogglePauseGame();
    }

    private void Update()
    {
        if (!IsServer) return; //只有服务器可以更新游戏状态

        Debug.Log(state);
        switch (state.Value)
        {
            case State.WaitingToStart:

                break;
            case State.CountdowmToStart:
                countdownToStartTimer.Value -= Time.deltaTime;
                if (countdownToStartTimer.Value < 0f)
                {
                    state.Value = State.GamePlaying;
                    gamePlayingTimer.Value = GamePlayingTimerMax;
                }
                break;
            case State.GamePlaying:
                gamePlayingTimer.Value -= Time.deltaTime;
                if (gamePlayingTimer.Value < 0f)
                {
                    state.Value = State.GameOver;
                }
                break;
            case State.GameOver:
                break;
        }
    }

    public bool IsGamePlaying()
    {
        return state.Value == State.GamePlaying;
    }
    public bool IsCountdownToStartActive()
    {
        return state.Value == State.CountdowmToStart;
    }
    public bool IsGameOver()
    {
        return state.Value == State.GameOver;
    }
    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer.Value;
    }
    public float GetGamePlayingNormalize()
    {
        return 1 - (gamePlayingTimer.Value / GamePlayingTimerMax);
    }

    public bool IsLocalPlayerReady() //判断本地玩家是否已准备就绪
    {
        return isLocalPlayerReady;
    }
    public void TogglePauseGame()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused)
        {
            Time.timeScale = 0f;
            OnPaused?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1f;
            OnUnpaused?.Invoke(this, EventArgs.Empty);

        }
    }

}
