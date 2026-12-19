using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCrtl : MonoBehaviour
{
    private Animator animator;
    private float Rspeed = 50f;
    private int atk = 10;
    private Transform gunPos;
    private GameObject effect;
    void Start()
    {
        animator = GetComponent<Animator>();
        gunPos = FindDeep(transform,"GunPos");
    }
    void Update()
    {
        animator.SetFloat("Hspeed",Input.GetAxis("Horizontal"));
        animator.SetFloat("Vspeed",Input.GetAxis("Vertical"));
        transform.RotateAround(transform.position,Vector3.up,Input.GetAxis("Mouse X")*Rspeed*Time.deltaTime);
        if(Input.GetMouseButtonDown(0))
            animator.SetTrigger("Fire");
    }
    public void InitEffect(GameObject effect)
    {
        this.effect = effect;
    }
    public void ShootEvent()
    {
        //播放音效
        AudioCrtl.Instance.PlaySound();
        //播放特效
        GameObject eff = Instantiate(effect,gunPos.position,gunPos.rotation);
        RaycastHit[] raycasts = Physics.RaycastAll(gunPos.position- Vector3.up,gunPos.forward,1000,1<<LayerMask.NameToLayer("Monster"));
        if(raycasts.Length>0)
        {
          
            ZombieCrtl zombie = raycasts[0].collider.gameObject.GetComponent<ZombieCrtl>();
            zombie.Wound(atk);
        }
        
    }

    public Transform FindDeep ( Transform root, string name ) 
    { 
        if (root.name == name) return root; 
        for ( int i = 0 ; i < root.childCount; i++)
        {
            Transform found = FindDeep(root.GetChild(i), name);
            if (found != null ) return found;
        } 
        return null ;
    }
}
