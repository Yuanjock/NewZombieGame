using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SceneState
{
    None,
    GameStartState,
    LoadingAssetsState,
    EnterBeginSceneState
}



public class SceneFSM : SingletonMono<SceneFSM>
{
    private BaseSceneState currentState;
    private Dictionary<SceneState,BaseSceneState> states;

    public Transform canvas;
    public Transform worldcanvas;

    public bool isLuaMgrInit;
    public SceneState CurrentState;
    public void Init()
    {
        states = new Dictionary<SceneState, BaseSceneState>
        {
            {SceneState.GameStartState, new GameStartState() },
            {SceneState.LoadingAssetsState,new LoadingAssetsState()},
            {SceneState.EnterBeginSceneState,new EnterBeginSceneState()},
            {SceneState.None,new NoneState()}
        };
        ChangeState(SceneState.GameStartState);
        CurrentState = SceneState.GameStartState;
    }

    public void ChangeState(SceneState state)
    {
        if(!states.ContainsKey(state))
            return;
        if(currentState == states[state])
            return;
        currentState?.ExistState();
        currentState = states[state];
        CurrentState = state;
        currentState.EnterState();
    }

    void Update()
    {
        if(isLuaMgrInit)
            LuaMgr.Instance.Tick();
        currentState?.UpdataState();
    }
}
