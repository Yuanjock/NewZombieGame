using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform target;
    public float Hight = 1;
    public float Dic = 5;
    public float MinDic = 3;
    public float MaxDic = 10;
    public float MoveSpeed = 10;
    public float RotaionSpeed = 10;
    public float Angle = 45;
    private Vector3 NowPos;
    private Vector3 Dir;
    private Vector3 StarPos = Vector3.zero;
    private float time = 0;
    void Update()
    {
        if(target == null)
            return;
        //鼠标控制摄像机与目标的距离
        Dic += Input.GetAxis("Mouse ScrollWheel");
        Dic = Mathf.Clamp(Dic, MinDic, MaxDic);
        //计算摄像机的位置
        NowPos = target.position + target.up * Hight;
        Dir = Quaternion.AngleAxis(Angle, target.right) * -target.forward;
        NowPos += Dir * Dic;
        //设置摄像机的位置且匀速移动
        
        if (StarPos != NowPos)
        {
            StarPos = NowPos;
            time = 0;
        }
        time += Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, StarPos, time * MoveSpeed);
        //摄像机看向目标 先快后慢
        transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(
           target.position + target.up * Hight - transform.position),
           Time.deltaTime * RotaionSpeed);

        Debug.DrawLine(transform.position, target.position + target.up * Hight);
    }

    public void InitTarget(Transform target)
    {
        this.target = target;
    }
}
