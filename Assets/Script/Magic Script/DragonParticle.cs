using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;

public class DragonParticle : MonoBehaviour
{
    public float speed = 1.0f;
    public float damageAmt = .1f;
    public GameObject parentObj;
    void Start()
    {
        parentObj = transform.parent.gameObject;
        Invoke("DestroyParticle", 4);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed* Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SaveScript.playerHealth-=damageAmt;
            Destroy(parentObj);
        }
    }

    private void DestroyParticle()
    {
        Destroy(parentObj);
    }
}
