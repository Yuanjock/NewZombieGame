using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPos : MonoBehaviour
{
    //一波几个
    public int monsterNum;
    //有几波
    public int Waves;

    public float offectTime;

    public float WavesOffectTime;
    private GameObject monster;

    private int currentWaves = 0;
    private bool isSpawning =false;

    IEnumerator MosterWaves()
    {
      
      
        while(currentWaves < Waves)
        {
           
            //启动刷怪协程
            yield return StartCoroutine(MonsterNum());
            currentWaves++;
            //更新UI上的显示
            EventCenter.Instance.EventTrigger<int>(EventType.UpdateBattleUIWaves,currentWaves);
            print("第"+ currentWaves+"波怪");
            if(currentWaves<Waves)
            {
                yield return new WaitForSeconds(WavesOffectTime);
            }
        }
    }

    IEnumerator MonsterNum()
    {
        isSpawning = true;
        for(int i = 0;i<monsterNum;i++)
        {
            GameObject obj = Instantiate(monster,transform.position,Quaternion.identity);
            yield return new WaitForSeconds(offectTime);
        }
        isSpawning = false;
    }

    public void Init(GameObject obj)
    {
        monster = obj;
    }

    public void StartMonster()
    {
        StartCoroutine(MosterWaves());
    }


    public int GetAllMonsterNum()
    {
        return monsterNum * Waves;
    }
}
