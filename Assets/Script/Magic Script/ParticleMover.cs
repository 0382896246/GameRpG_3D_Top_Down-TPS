using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleMover : MonoBehaviour
{
    public GameObject target;
    public GameObject obj;
    public float speed = 5f;
    public float lifeTime = 1.5f;

    public bool enemySeeker;
    public bool nonMover;
    public bool followPlayer;
    private GameObject targetSave;
    private GameObject playerObject;
    public float manaCost = 0.05f;
    public bool invisibility;
    public bool invulnerability;
    public bool healing;
    public bool strength;
    public int damageAmt = 30;
    public GameObject lastObj;
    private void Start()
    {
          // khai báo ngay khi object được sinh ra để tránh trong quá trình đang có hiệu ứng thì lại update vị trí lại
          // tránh update vị trí 
        targetSave=SaveScript.theTarget;
        playerObject = GameObject.FindGameObjectWithTag("Player");
        if (invisibility)
        {
            SaveScript.invisible= true;
        }
        if (invulnerability)
        {
            SaveScript.invulnerable = true;
        }
        if (healing)
        {
            SaveScript.playerHealth = 1;
        }
        if (strength)
        {
            SaveScript.strengthIncrease = 100;
        }
    }

    void Update()
    {
      if (target != null)
        {
            // hàm này cho phép vượt qua giới hạn 2 đầu vecto A và B
            transform.position = Vector3.LerpUnclamped(transform.position, target.transform.position, speed*Time.deltaTime);
        }

      if (enemySeeker)
        {
            if (targetSave != null)
            {
            transform.position = Vector3.LerpUnclamped(transform.position,targetSave.transform.position, speed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.forward*speed*Time.deltaTime);
            }
        }

      if (nonMover)
        {
            if (targetSave != null)
            {
                transform.position=targetSave.transform.position;
            }
            else
            {
                Destroy(obj);
            }
        }

      if (followPlayer)
        {
            transform.position=playerObject.transform.position;
            lifeTime = 100;
            if (SaveScript.manaAmt <= 0.02f)
            {
                Destroy(obj);
            }
        }

      SaveScript.manaAmt-=manaCost*Time.deltaTime;
      Destroy(obj,lifeTime);
    }


    // kiểm tra xem có phải enemy không và tránh gây dame liên tục trên cùng một đối tượng  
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
