using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{

    private GameObject objToDestroy;
    public int amtDamage;
    private bool canDamage = true;
    private WaitForSeconds damagePause = new WaitForSeconds(.5f);
    // Start is called before the first frame update
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Crate"))
        {
            //Debug.Log("dad");   
            other.transform.gameObject.GetComponentInParent<ChestScript>().Particle();
            objToDestroy = other.transform.parent.gameObject;
            Destroy(other.transform.gameObject);
            StartCoroutine(WaitForDestroy());
        }
        if (other.CompareTag("Enemy") && canDamage)
        {
            canDamage = false;
            other.transform.gameObject.GetComponent<EnemyMove>().enemyHeath -=amtDamage + SaveScript.weaponIncrease + SaveScript.strengthIncrease;
            StartCoroutine(ResetDamage());
        }
        if (other.CompareTag("spider") && canDamage)
        {
            canDamage = false;
            other.transform.gameObject.GetComponent<EnemyMove>().enemyHeath -= (amtDamage/4) + SaveScript.weaponIncrease + SaveScript.strengthIncrease;
            StartCoroutine(ResetDamage());
        }
        if (other.CompareTag("dragon") && canDamage)
        {
            canDamage = false;
            other.transform.gameObject.GetComponent<DragonScript>().enemyHeath -= (amtDamage /8) + SaveScript.weaponIncrease + SaveScript.strengthIncrease;
            StartCoroutine(ResetDamage());
        }
    }

    IEnumerator WaitForDestroy()
    {
        yield return new WaitForSeconds(3);
        Destroy(objToDestroy);
    }

    IEnumerator ResetDamage()
    {
        yield return damagePause;
        canDamage = true;
    }
}
