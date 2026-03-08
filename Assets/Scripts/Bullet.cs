using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Bullet : MonoBehaviour
{   
    public float speed=30f;
    public float maxRange=50f;

    private Vector3 startPos;
    float damage;
    PhotonView PV;

    void Start()
    {
        startPos=transform.position;
        PV=GetComponent<PhotonView>();
    }

    public void SetDamage(float dmg)
    {
        damage = dmg;
    }

    void Update()
    {
        transform.position+=transform.forward*speed*Time.deltaTime;

        if (Vector3.Distance(startPos, transform.position) > maxRange)
        {
            if (PV.IsMine)
            {
                PhotonNetwork.Destroy(gameObject);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (PV.IsMine)
        {
            collision.gameObject.GetComponentInParent<IDamagable>()?.TakeDamage(damage);
        }

        if (PV.IsMine)
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }
}
