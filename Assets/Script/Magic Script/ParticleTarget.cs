using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParticleTarget : MonoBehaviour
{
    public float speed = 1f;
    public bool rotator;
    public bool particleTarget =true;
    public int damageAmt = 30;
    public GameObject lastObj;
    void Update()
    {
        if (rotator)
        {
            transform.Rotate(0, speed * Time.deltaTime, 0);
        }
        if (particleTarget)
        {
            transform.Translate(Vector3.forward*speed * Time.deltaTime);  
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("spider") && other.transform.gameObject != lastObj)
        {
            other.transform.gameObject.GetComponent<EnemyMove>().enemyHeath -= damageAmt;
            lastObj = other.transform.gameObject;
        }
        if (other.CompareTag("dragon") && other.transform.gameObject != lastObj)
        {
            other.transform.gameObject.GetComponent<DragonScript>().enemyHeath -= damageAmt;
            lastObj = other.transform.gameObject;
        }
    }
}
