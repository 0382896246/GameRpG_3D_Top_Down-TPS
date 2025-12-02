using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float damageAmt = .006f;
    private WaitForSeconds delayTime = new WaitForSeconds(1);
    private bool canAttack = true;
    private AudioSource audioPlayer;

    private void Start()
    {
        audioPlayer = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("da gay dame");
            if (canAttack && !SaveScript.invulnerable)
            {
                canAttack = false;
                // trừ giáp 
                SaveScript.playerHealth -= damageAmt - SaveScript.armorValue;
                audioPlayer.Play();
                StartCoroutine(ResetDamage());
            }
        }
    }

    IEnumerator ResetDamage()
    {
        yield return delayTime;
        canAttack = true;
    }
}
