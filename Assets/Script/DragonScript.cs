using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DragonScript : MonoBehaviour
{
    //[HideInInspector]
    public GameObject thisEnemy;
    private bool outLineOn;
    private NavMeshAgent nav;
    private Animator anim;
    private AnimatorStateInfo enemyInfo;
    public GameObject player;
    private float distance;
    private bool isAttacking;
    public float closeAttackRange = 2f;
    public float farAttackRange = 15f;
    private float runRange = 50f;

    public int enemyHeath = 100;
    private int currentHealth;
    private bool isAlive = true;

    private AudioSource audioPlayer;

    public Image healthBar;
    private float fillHealth;
    public GameObject mainCam;

    public float rotateSpeed = 50.0f;

    public GameObject coins;
    public GameObject fireBall;
    public Transform fireBallSpawn;
    private bool canBreathFire = true;
    private WaitForSeconds firePause = new WaitForSeconds(2);

    void Start()
    {
        thisEnemy = this.gameObject;
        thisEnemy.GetComponent<Outline>().enabled = false;
        nav = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        nav.avoidancePriority = 1;// random độ ưu tiên để tránh bị trùng đường di chuyển nav
        currentHealth = enemyHeath;
        audioPlayer = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mainCam == null)
        {
            mainCam = GameObject.Find("Main Camera");
        }
        healthBar.transform.LookAt(mainCam.transform.position);
        if (isAlive)
        {
            if (!outLineOn)
            {
                outLineOn = true;
                if (SaveScript.theTarget == thisEnemy)
                {
                    thisEnemy.GetComponent<Outline>().enabled = true;
                }
            }
            if (outLineOn)
            {

                if (SaveScript.theTarget != thisEnemy)
                {
                    thisEnemy.GetComponent<Outline>().enabled = false;
                    outLineOn = false;
                }
            }

            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player");
            }

           

            enemyInfo = anim.GetCurrentAnimatorStateInfo(0);

            distance = Vector3.Distance(transform.position, player.transform.position);

            if (distance < farAttackRange || distance > runRange)
            {
                if (distance > runRange)
                {
                    SaveScript.enemiesOnScreen--;
                    Destroy(gameObject);
                }
                nav.isStopped = true;
                if (distance < closeAttackRange && enemyInfo.IsTag("nonAttack") && !anim.IsInTransition(0))
                {
                    if (!isAttacking)
                    {
                        isAttacking = true;
                        anim.SetTrigger("tailAttack");
                        Vector3 pos = (player.transform.position - transform.position).normalized;
                        Quaternion PosRotation = Quaternion.LookRotation(new Vector3(pos.x, 0, pos.z));
                        transform.rotation = Quaternion.Slerp(transform.rotation, PosRotation, Time.deltaTime * rotateSpeed);

                    }
                }

                if (distance < farAttackRange && distance > closeAttackRange && enemyInfo.IsTag("nonAttack") && !anim.IsInTransition(0))
                {
                    if (!isAttacking && canBreathFire)
                    {
                        isAttacking = true;
                        canBreathFire = false;
                        anim.SetTrigger("fireAttack");
                        Vector3 pos = (player.transform.position - transform.position).normalized;
                        Quaternion PosRotation = Quaternion.LookRotation(new Vector3(pos.x, 0, pos.z));
                        transform.rotation = Quaternion.Slerp(transform.rotation, PosRotation, Time.deltaTime * rotateSpeed);
                        StartCoroutine(ResetFire());
                    }
                }

                if (distance < farAttackRange && enemyInfo.IsTag("attack"))
                {
                    if (isAttacking)
                    {
                        isAttacking = false;
                    }
                }
            }
           

            // khi bị gây dame
            if (currentHealth > enemyHeath && isAlive)
            {
                anim.SetTrigger("hit");
                anim.SetBool("isAlive", isAlive);
                currentHealth = enemyHeath;
                audioPlayer.Play();
                fillHealth = enemyHeath;
                fillHealth /= 100.0f;
                healthBar.fillAmount = fillHealth;
            }
        }
        if (enemyHeath <= 1 && isAlive)
        {
            isAlive = false;
            nav.isStopped = true;
            anim.SetTrigger("death");
            anim.SetBool("isAlive", isAlive);
            SaveScript.enemiesOnScreen--;
            thisEnemy.GetComponent<Outline>().enabled = false;
            outLineOn = false;
            nav.avoidancePriority = 1; // độ ưu tiên càng nhỏ thì những nav mesh khác sẽ nhường đường cho nhìu hơn
            StartCoroutine(IsDead());
        }
    }

    public void ShootFireBall()
    {
        fireBallSpawn.transform.LookAt(player.transform.position);
        Instantiate(fireBall, fireBallSpawn.position, fireBallSpawn.rotation);
    }
    IEnumerator IsDead()
    {
        yield return new WaitForSeconds(1);
        Instantiate(coins, transform.position, transform.rotation);
        SaveScript.killAmt++;
        Destroy(gameObject, 0.2f);
    }

    IEnumerator ResetFire()
    {
        yield return firePause;
        canBreathFire = true;
    }
}
