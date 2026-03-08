using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SingleShotGun : Gun
{
    [SerializeField] GameObject gunBarrel;
    [SerializeField] LineRenderer lineRenderer;
    PhotonView PV;
    void Awake()
    {
        PV=GetComponent<PhotonView>();
    }

    public override void Use(){
        Shoot();
    }

    void Shoot(){
        Ray ray=new Ray(gunBarrel.transform.position, gunBarrel.transform.forward);
        RaycastHit hit;

        Vector3 defaultEnd=ray.origin+(ray.direction*100f);

        if(Physics.Raycast(ray, out hit)){
            defaultEnd=hit.point;
            hit.collider.gameObject.GetComponentInParent<IDamagable>()?.TakeDamage(((GunInfo)itemInfo).damage);
            if(hit.collider.gameObject.layer<10){
                PV.RPC("RPC_Shoot", RpcTarget.All, hit.point, hit.normal);
            }
        }

        PV.RPC("RPC_ShootLine",RpcTarget.All, gunBarrel.transform.position,defaultEnd);
    }

    [PunRPC]
    void RPC_Shoot(Vector3 hitPosition, Vector3 hitNormal)
    {
        GameObject bulletImpactObj=Instantiate(damageImpactPrefab, hitPosition, Quaternion.LookRotation(hitNormal, Vector3.up));
        Destroy(bulletImpactObj, 3f);
    }

    [PunRPC]
    void RPC_ShootLine(Vector3 start, Vector3 end)
    {
        StartCoroutine(DrawTrace(start, end));
    }

    IEnumerator DrawTrace(Vector3 start, Vector3 end)
    {
        lineRenderer.enabled=true;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        
        yield return new WaitForSeconds(0.05f);

        lineRenderer.enabled=false;

    }
}
