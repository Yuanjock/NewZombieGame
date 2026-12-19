using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBeginSceneState:BaseSceneState
{
    private bool isOk;
    public override void EnterState()
    {
        Debug.Log("EnterBeginSceneState");
        isOk = false;
        //初始化声音控制器
        AudioCrtl.Instance.init();
        UIMgr.Instance.Init(SceneFSM.Instance.canvas,SceneFSM.Instance.worldcanvas);
        AsyncOperation ao = SceneManager.LoadSceneAsync("BeginScene");
        ao.completed += (a) =>
        {
            LuaMgr.Instance.DoLuaFile("Main");
            isOk = true;
        };
    }

    public override void UpdataState()
    {
        if(isOk)
           SceneFSM.Instance.ChangeState(SceneState.None);
    }

    public override void ExistState()
    {
       Debug.Log("EnterBeginSceneState Exist");
    }
}