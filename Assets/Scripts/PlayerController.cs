using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using Unity.Mathematics;
using UnityEngine.UI;

public class PlayerController : MonoBehaviourPunCallbacks, IDamagable
{
    [SerializeField] float sprintSpeed=5;
    [SerializeField] float walkSpeed=3;
    [SerializeField] Camera viewCamera;
    [SerializeField] GameObject player;
    [SerializeField] Item[] items;
    [SerializeField] Image healthBarImage;
    [SerializeField] GameObject UI;
    Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

    Vector3 velocity;
    Vector3 moveAmount;
    int itemIndex;
    int prevItemIndex=-1;

    Rigidbody rb;
    PhotonView PV;
    Quaternion currentLookRotation;
    Vector3 defCameraRotation=new Vector3(75f, 0, 0);

    const float maxHealth=100f;
    float currentHealth=maxHealth;

    PlayerManager playerManager;

    void Awake()
    {
        rb=GetComponent<Rigidbody>();
        PV=GetComponent<PhotonView>();

        currentLookRotation=transform.rotation;
        playerManager= PhotonView.Find((int)PV.InstantiationData[0]).GetComponent<PlayerManager>();
    }

    void Update()
    {
        if(!PV.IsMine){
            return;
        }
        Look();
        Move();

        for(int i=0;i<items.Length;i++){
            if(Input.GetKeyDown((i+1).ToString())){
                EquipItem(i);
                break;
            }
        }

        if(Input.GetAxisRaw("Mouse ScrollWheel") > 0f){
            EquipItem(Mathf.Abs(itemIndex+1)%items.Length);
        }else if(Input.GetAxisRaw("Mouse ScrollWheel") < 0f){
            EquipItem(Mathf.Abs(itemIndex-1)%items.Length);
        }

        if(Input.GetMouseButtonDown(0)){
            items[itemIndex].Use();
        }

        if (transform.position.y <= -10f)
        {
            Die();
        }
    }

    void Start(){
        if(PV.IsMine){
            viewCamera.transform.parent=null;
            viewCamera.transform.eulerAngles=defCameraRotation;
            EquipItem(0);
        }else{
            Destroy(viewCamera.gameObject);
            Destroy(UI);
            Destroy(rb);
        }
    }

    void FixedUpdate(){
        if(!PV.IsMine){
            return;
        }
        rb.MovePosition(rb.position+velocity*Time.fixedDeltaTime);
    }

    void MoveVelocity(Vector3 _velocity){
        velocity=_velocity;
    }

    void Move(){
        Vector3 moveDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;
        MoveVelocity(moveDir*(Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed));
    }

    void Look(){
        Ray ray=viewCamera.ScreenPointToRay(Input.mousePosition);
        float rayDistance;

        if(groundPlane.Raycast(ray, out rayDistance)){
            Vector3 point=ray.GetPoint(rayDistance);
            Debug.DrawLine(ray.origin, point, Color.red);

            Vector3 lookDir=point-transform.position;
            lookDir.y=0;

            if (lookDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDir);
                rb.MoveRotation(targetRotation);
            }
        }

        viewCamera.transform.position=new Vector3(transform.position.x, 15, transform.position.z-2.5f);
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps){
        if(changedProps.ContainsKey("itemIndex") && !PV.IsMine && targetPlayer==PV.Owner){
            EquipItem((int)changedProps["itemIndex"]);
        }
    }

    void EquipItem(int _index){
        if(_index==prevItemIndex){
            return;
        }

        itemIndex=_index;

        items[itemIndex].itemGameObject.SetActive(true);

        if(prevItemIndex != -1){
            items[prevItemIndex].itemGameObject.SetActive(false);
        }

        prevItemIndex=itemIndex;

        if(PV.IsMine){
            Hashtable hash = new Hashtable();
            hash.Add("itemIndex", itemIndex);
            PhotonNetwork.LocalPlayer.SetCustomProperties(hash);
        }
    }

    public void TakeDamage(float damage){
        PV.RPC("RPC_TakeDamage", PV.Owner, damage);
    }

    [PunRPC]
    void RPC_TakeDamage(float damage, PhotonMessageInfo info){
        currentHealth-=damage;

        healthBarImage.fillAmount=currentHealth/maxHealth;

        if(currentHealth<=0){
            Die();
            PlayerManager.Find(info.Sender).GetKill();
        }
    }

    void Die(){
        playerManager.Die();
    }

    private void OnDestroy()
    {
        // Check if we are the owner and if the camera still exists
        if (PV != null && PV.IsMine && viewCamera != null)
        {
            Destroy(viewCamera.gameObject);
        }
    }
}
