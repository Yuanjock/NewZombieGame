using System.Runtime.Serialization.Formatters;
using UnityEngine;

public class GameStartState:BaseSceneState
{
    private bool isOk;
    public override void EnterState()
    {
        Debug.Log("GameStartStateEnter");
        Debug.Log("加载各个模块");
        NetMgr.Instance.Init();
        NetMsgTool.Instance.init();
        LuaMgr.Instance.Init();
        //初始化数据中心
        DataCenter.Instance.Init();
        SceneFSM.Instance.isLuaMgrInit = true;
        isOk = true;
    }

    public override void UpdataState()
    {
         if(NetMgr.Instance.NotFristConnect)
            SceneFSM.Instance.ChangeState(SceneState.LoadingAssetsState);
    }

    public override void ExistState()
    {
         Debug.Log("GameStartStateEnter");
    }
}