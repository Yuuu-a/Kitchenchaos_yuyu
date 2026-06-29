using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour //锟斤拷戏锟斤拷锟斤拷锟斤拷 锟斤拷锟斤拷锟斤拷锟斤拷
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

    private State state;
    private float CountdowmToStartTimer = 1f;
    private float GamePlayingTimer;
    private float GamePlayingTimerMax = 300f;
    private bool isGamePaused;

    public event EventHandler OnStateChanged;

    private void Awake()
    {
        Instance = this;

        state = State.WaitingToStart;

    }

    private void Start()
    {
        GameInput.Instance.OnPause += GameManager_OnPause; //锟竭硷拷
        GameInput.Instance.OnInteractAction += Instance_OnInteractAction;//锟斤拷锟斤拷锟斤拷亟坛锟?
        
        //娴嬭瘯浣跨敤鍚庨潰鍒犻櫎
        state = State.CountdowmToStart;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Instance_OnInteractAction(object sender, EventArgs e)
    {
        if(state == State.WaitingToStart)
        {
            state = State.CountdowmToStart;
            OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void GameManager_OnPause(object sender, EventArgs e)
    {
        TogglePauseGame();
    }

    private void Update()
    {
        Debug.Log(state);
        switch (state)
        {
            case State.WaitingToStart:
               
                break;
            case State.CountdowmToStart:
                CountdowmToStartTimer -= Time.deltaTime;
                if (CountdowmToStartTimer < 0f)
                {
                    state = State.GamePlaying;
                    GamePlayingTimer = GamePlayingTimerMax;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GamePlaying:
                GamePlayingTimer -= Time.deltaTime;
                if (GamePlayingTimer < 0f)
                {
                    GamePlayingTimer = GamePlayingTimerMax;
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GameOver:
                break;
        }
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }
    public bool IsCountdownToStartActive()
    {
        return state == State.CountdowmToStart;
    }
    public bool IsGameOver()
    {
        return state == State.GameOver;
    }
    public float GetCountdownToStartTimer()
    {
        return CountdowmToStartTimer;
    }
    public float GetGamePlayingNormalize()
    {
        return 1 - (GamePlayingTimer / GamePlayingTimerMax);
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
