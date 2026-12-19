using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// 注意：运行时代码里不能 using UnityEditor / UnityEditor.MPE，
// 打包时不存在 UnityEditor.dll，会直接编译失败

public class LevelCrtl : MonoBehaviour
{
    public static LevelCrtl instance;
    public static LevelCrtl Instance=>instance;
    public Transform selectRolePos;
    public Transform rolePos;

    public List<GameObject>SelectHero;
    public Transform TowerT;
    public Tower TowerObject;
    public int towerHP;
    public int index;
    public Transform cameraT;

    public Transform MonsterPos;
    private GameObject currentHero;
    private GameObject Player;

    private GameObject Monster;

    private int AllMonsterNum = 0;

    public bool isOver = false;

    private GameObject effect;
    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        //加载所有角色数据
        List<string> tag = new List<string>(){"HeroPre"};
        ABLoader.Instance.LoadAssetsAsync<GameObject>(tag,(obj)=>
        {
            if(obj.Count!= 0)
            {
                SelectHero = new List<GameObject>(obj);
                index = 0;
            }
        }
        ,UnityEngine.AddressableAssets.Addressables.MergeMode.Union);
        //加载怪物数据
        ABLoader.Instance.AsyncLoadAssets<GameObject>("Z1", (Handler) =>
        {
            if(Handler.Result != null)
            {
                Monster = Handler.Result;
            }
                
        });

        //加载特效
        ABLoader.Instance.AsyncLoadAssets<GameObject>("FireEffect", (handler) =>
        {
            if(handler.Result != null)
            {
                effect = handler.Result;
            }
        });
        EventCenter.Instance.RegisterEvent(EventType.PlayerRoleInit,PlayerRoleInit);
        EventCenter.Instance.RegisterEvent(EventType.StartCreateMonster,StartMonsterCreat);
        towerHP = TowerT.GetComponent<Tower>().hp;
        TowerObject = TowerT.GetComponent<Tower>();

       
    }


    void OnDestroy()
    {
        // 只有"自己还是当前单例"时才清空静态引用。
        // 场景重载时，新实例的 Awake 与旧实例的 OnDestroy 执行顺序是不确定的，
        // 若无条件 instance = null，可能把刚赋值好的新实例清掉，
        // 导致 Lua 侧 CS.LevelCrtl.Instance 变成 nil。
        if (instance == this)
            instance = null;

        // EventCenter 是 DontDestroyOnLoad 的，字典不会随场景销毁而清空，
        // 所以注册过的每一个事件都必须在这里成对注销。
        // 否则重载场景后旧监听仍指向已销毁的 LevelCrtl，
        // 触发时会抛 MissingReferenceException 并中断整个多播（新监听也执行不到）。
        if (EventCenter.HasInstance)
        {
            EventCenter.Instance.UnRegisterEvent(EventType.PlayerRoleInit, PlayerRoleInit);
            EventCenter.Instance.UnRegisterEvent(EventType.StartCreateMonster, StartMonsterCreat);
        }
    }

    private void StartMonsterCreat()
    {
        // 待机对象与怪物预制体都是异步加载的，任何一环没就绪都不能继续
        if (MonsterPos == null || Monster == null)
        {
            Debug.LogWarning("[LevelCrtl] 怪物资源或刷怪点未就绪，本次刷怪被跳过");
            return;
        }
        MonsterPos pos = MonsterPos.GetComponent<MonsterPos>();
        if (pos == null)
            return;
        AllMonsterNum = pos.GetAllMonsterNum();
        pos.Init(Monster);
        pos.StartMonster();
    }


    public void RemoveMonster()
    {
        if(isOver)
            return;
        AllMonsterNum--;
        if(AllMonsterNum <= 0)
        {
            isOver = true;
            //触发事件结束游戏，结算奖励，返回菜单页面
            //显示结束面板
            EventCenter.Instance.EventTrigger<int>(EventType.GameOver,0);
            // 怪物可能比玩家更早清空（例如玩家还没生成），判空后再取组件
            if (Player != null)
                Player.GetComponent<PlayerCrtl>().enabled = false;
        }
    }


/// <summary>
/// 切换模型
/// </summary>
/// <param name="id"></param>
    public void ChangeHero(int id)
    {
        // SelectHero 是异步加载的英雄预制体列表，heroDataList 依赖服务器下发，
        // 两者任一没就绪都要直接退出，不能带着 null / 越界下标往下走
        if (SelectHero == null || SelectHero.Count == 0)
        {
            Debug.LogWarning("[LevelCrtl] 英雄预制体尚未加载完成");
            return;
        }
        if (DataCenter.Instance.heroDataList == null || DataCenter.Instance.heroDataList.Count <= id)
            return;
        if (id < 0 || id >= SelectHero.Count)
            return;

        index = id;
        DataCenter.Instance.nowSelectId = DataCenter.Instance.heroDataList[id].id;
        if(currentHero == null)
        {
            currentHero = Instantiate(SelectHero[index]);
            currentHero.transform.position = rolePos.position;
            return;
        }
        Destroy(currentHero.gameObject);
        currentHero = Instantiate(SelectHero[index]);
        currentHero.transform.position = rolePos.position;
    }

    public void DeletHero()
    {
        // SelectHeroPanel 隐藏时这里会被调用，
        // 若玩家从未切换过模型（currentHero 还是 null），直接销毁会空引用
        if (currentHero == null)
            return;
        Destroy(currentHero.gameObject);
        currentHero = null;
    }

    private void PlayerRoleInit()
    {
        // 事件触发时机由 Lua 侧决定，此时模型/落点/相机未必都就绪，
        // 加防御让问题以警告暴露，而不是在委托内部抛异常中断整个事件多播
        if (SelectHero == null || index < 0 || index >= SelectHero.Count)
        {
            Debug.LogWarning("[LevelCrtl] 角色未就绪，PlayerRoleInit 被跳过");
            return;
        }
        if (selectRolePos == null || cameraT == null)
        {
            Debug.LogWarning("[LevelCrtl] 出生点或相机引用已失效，PlayerRoleInit 被跳过");
            return;
        }
        //为玩家添加控制脚本
        Player = Instantiate(SelectHero[index],selectRolePos.position,Quaternion.identity);
        var crtl =  Player.AddComponent<PlayerCrtl>();
        crtl.InitEffect(effect);
        CameraMove c = cameraT.GetComponent<CameraMove>();
        if (c != null)
            c.InitTarget(Player.transform);
    }


    public void HurtTower(int damage)
    {
        if(isOver)
            return;
        towerHP-=damage;
        if(towerHP<=0)
        {
            isOver = true;
            towerHP = 0;
            EventCenter.Instance.EventTrigger<int>(EventType.GameOver,1);
            if (Player != null)
                Player.GetComponent<PlayerCrtl>().enabled = false;
        }
         //触发更新UI显示事件
         EventCenter.Instance.EventTrigger<int>(EventType.UpdateBattleUIHP,towerHP);
    }

}
