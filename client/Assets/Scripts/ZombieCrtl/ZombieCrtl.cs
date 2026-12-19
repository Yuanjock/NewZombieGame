using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieCrtl : MonoBehaviour
{
    private NavMeshAgent angent;
    private Animator animator;

    public bool isDeath = false;

    public int hp = 5;

    public int atk = 5;

    public float Rspeed = 50f;

    public float offect = 3;
    private float frontTime = 0;

    void Awake()
    {
        angent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        angent.acceleration = angent.angularSpeed = Rspeed;
    }

    /// <summary>
    /// 出生动画结束事件
    /// </summary>
    public void BornOver()
    {   
        animator.SetBool("Run",true);
        angent.SetDestination(LevelCrtl.instance.TowerT.position);
    }

    public void Wound(int damage)
    {
        hp -= damage;
        if(hp <= 0)
        {
            animator.SetBool("Death",true);
            //播放死亡音效
            return;
        }
        //播放受伤音效
        animator.SetTrigger("Wound");
    }

    public void AtkEvent()
    {
        //进行攻击判定
        Collider[] colliders = Physics.OverlapSphere(transform.position+transform.forward+transform.up,
        1,1<<LayerMask.NameToLayer("Tower"));
        if(colliders.Length>0)
        {
            //说明已经攻击到塔   对塔造成伤害
            LevelCrtl.instance.HurtTower(atk);
        }
    }

    public void DeathEvent()
    {
        //触发怪物死亡事件
        LevelCrtl.instance.RemoveMonster();
        //删除怪物

        Destroy(this.gameObject,2);
    }

    void Update()
    {
        if(isDeath)
            return;
        animator.SetBool("Run",angent.velocity != Vector3.zero);
        if(Vector3.Distance(transform.position ,LevelCrtl.instance.TowerT.position)<=5&&
        Time.time - frontTime >= offect)
        {
            animator.SetTrigger("Atk");
            frontTime = Time.time;
        }
    }
}
