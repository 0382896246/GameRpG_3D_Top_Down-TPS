using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyMove : MonoBehaviour
{
    //[HideInInspector]
    public GameObject thisEnemy;
    private bool outLineOn;
    private NavMeshAgent nav;
    private Animator anim;
    private AnimatorStateInfo enemyInfo;
    private float x;
    private float z;
    private float velocitySpeed;
    public GameObject player;
    private float distance;
    private bool isAttacking;
    public float attackRange = 2f;
    public float runRange = 30f;

    public int enemyHeath = 100;
    private int currentHealth;
    private bool isAlive = true;

    private AudioSource audioPlayer;

    public Image healthBar;
    private float fillHealth;
    public GameObject mainCam;

    public float rotateSpeed = 50.0f;

    public GameObject coins;
    private WaitForSeconds fadePause = new WaitForSeconds(1);
    void Start()
    {
        thisEnemy = this.gameObject;
        thisEnemy.GetComponent<Outline>().enabled = false;
        nav = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
      
        nav.avoidancePriority = Random.Range(5, 75);// random độ ưu tiên để tránh bị trùng đường di chuyển nav

        currentHealth = enemyHeath;
        audioPlayer = GetComponent<AudioSource>();
        healthBar.CrossFadeAlpha(0, 0, true); // hàm dùng để làm mờ hoặc hiện dần 1 đối tượng UIElement
     
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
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
            //Debug.Log("Is on NavMesh: " + nav.isOnNavMesh);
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

            

            x = nav.velocity.x;
            z = nav.velocity.z;
            velocitySpeed = x+z;
           
         //   Debug.Log("velocity "+velocitySpeed);
            if (velocitySpeed != 0)
            {
                anim.SetBool("running", true);
                isAttacking = false;
            }
            else
            {
                anim.SetBool("running", false);
            }

            enemyInfo = anim.GetCurrentAnimatorStateInfo(0);

            distance = Vector3.Distance(transform.position, player.transform.position);

            if (distance < attackRange || distance > runRange)
            {
                if (distance > runRange)
                {
                    SaveScript.enemiesOnScreen--;
                    Destroy(gameObject);
                }
               // Debug.Log("isstop " + nav.isStopped); 
                nav.isStopped = true;
                if (distance < attackRange && enemyInfo.IsTag("nonAttack") && !anim.IsInTransition(0))
                {
                    if (!isAttacking)
                    {
                        isAttacking = true;
                        anim.SetTrigger("attack");
                        Vector3 pos = (player.transform.position - transform.position).normalized;
                        Quaternion PosRotation = Quaternion.LookRotation(new Vector3(pos.x, 0, pos.z));
                        transform.rotation = Quaternion.Slerp(transform.rotation, PosRotation, Time.deltaTime * rotateSpeed);

                    }
                }

                if (distance < attackRange && enemyInfo.IsTag("attack"))
                {
                    if (isAttacking)
                    {
                        isAttacking = false;
                        Vector3 pos = (player.transform.position - transform.position).normalized;
                        Quaternion PosRotation = Quaternion.LookRotation(new Vector3(pos.x, 0, pos.z));
                        transform.rotation = Quaternion.Slerp(transform.rotation, PosRotation, Time.deltaTime * rotateSpeed);

                    }
                }
            }
  

            else if (distance > attackRange && enemyInfo.IsTag("nonAttack") )
            {
                //Debug.Log("ko tháy" + SaveScript.invisible);
                if (!SaveScript.invisible)
                {
                    nav.isStopped = false;
                    nav.SetDestination(player.transform.position);
                    //nav.destination = player.transform.position;

                    //Debug.Log("Player position: " + player.transform.position);
                    //Debug.Log("destination "+nav.destination);
                    
                }
            }

            // khi bị gây dame
            if (currentHealth > enemyHeath && isAlive)
            {
                healthBar.CrossFadeAlpha(1,.01f,true);
                anim.SetTrigger("hit");
                anim.SetBool("isAlive", isAlive);
                currentHealth = enemyHeath;
                audioPlayer.Play();
                fillHealth = enemyHeath;
                fillHealth /= 100.0f;
                healthBar.fillAmount = fillHealth;
                StartCoroutine(FadeHealthBar());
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
            nav.avoidancePriority = 1;
            StartCoroutine(IsDead());
        }
        Debug.Log("isStopped: " + nav.isStopped);

        if (nav.pathStatus != NavMeshPathStatus.PathComplete)
        {
            Debug.Log("Không tìm được đường đi đến player");
        }

    }
    IEnumerator IsDead()
    {
        yield return new WaitForSeconds(1);
        Instantiate(coins, transform.position, transform.rotation);
        SaveScript.killAmt++;
        Destroy(gameObject, 0.2f);
    }

    IEnumerator FadeHealthBar()
    {
        yield return fadePause;
        healthBar.CrossFadeAlpha(0,.3f,true);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange); 
        
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, runRange);
    }
}
