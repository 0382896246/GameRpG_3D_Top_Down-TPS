using Cinemachine;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    public static NavMeshAgent nav;
    private Animator anim;
    private Ray ray;
    private RaycastHit hit;

    private float x;
    private float z;
    private float velocitySpeed;

    CinemachineTransposer ct;
    CinemachineOrbitalTransposer cot;
   // private Vector3 pos;
   // private Vector3 currPos;
    private string axisNamed = "Mouse X";

    public static bool canMove = true;
    public static bool moving = false;
    public LayerMask moveLayer;

    public GameObject freeCam;
    public GameObject staticCam;
    private bool freeCamActive = true;

    public GameObject spawnPoint;

    private WaitForSeconds approachEnemy = new WaitForSeconds(1.2f);

    public GameObject[] playerObjs;
    public GameObject[] weapons;
    public GameObject[] armorTorso;
    public GameObject[] armorLeg;
    private AnimatorStateInfo playerInfo;

    public string[] attacks;

    public AudioSource audioPlayer;
    public AudioClip[] weaponSounds;

    private GameObject trailObj;
    private WaitForSeconds trailOffTime = new WaitForSeconds(.1f);
    public float[] staminaCost;
    private float currentHeath = 1;
    public GameObject hitEffect;
    private WaitForSeconds hitOff = new WaitForSeconds(0.5f);

    public GameObject aimObj;
    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        //ct = freeCam.gameObject.GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineTransposer>();
        cot = staticCam.gameObject.GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineOrbitalTransposer>();
        //currPos = ct.m_FollowOffset;
        freeCam.SetActive(false);
        staticCam.SetActive(true);
        SaveScript.spawnPoint = spawnPoint;
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].gameObject.SetActive(false);
        }
        hitEffect.SetActive(false);

    }

    private void LateUpdate()
    {
        Vector3 targetPos = transform.position + new Vector3(0, 2, 0);
        aimObj.transform.position = Vector3.Lerp(aimObj.transform.position, targetPos, 10 * Time.deltaTime);
    }
     

    void Update()
    {
        //Debug.Log(canMove);
        // nghe thông tin của animator 0
        playerInfo = anim.GetCurrentAnimatorStateInfo(0);
        //Tính toán tốc độ quán tính để di chuyển
        x = nav.velocity.x;
        z = nav.velocity.z;
        velocitySpeed = x + z;

       // pos = Input.mousePosition;

        
        //ct.m_FollowOffset = currPos;

        if (Input.GetMouseButton(1))
        {
            if (Input.GetAxis("Mouse X") > 0)
            {
                aimObj.transform.Rotate(0, 75*Time.deltaTime ,0);
            }

            if (Input.GetAxis("Mouse X") < 0)
            {
                aimObj.transform.Rotate(0, -75 * Time.deltaTime, 0);
            }
        }

        if (SaveScript.weaponChange)
        {
            SaveScript.weaponChange = false;
            for (int i = 0; i < weapons.Length; i++)
            {
                weapons[i].gameObject.SetActive(false);
            }
            weapons[SaveScript.weaponChoice].SetActive(true);
            StartCoroutine(TurnOffTrail());
        }

        // nhấn Z để sử dụng vũ khí 
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (SaveScript.carryingWeapon && SaveScript.staminaAmt > .2f)
            {
                anim.SetTrigger(attacks[SaveScript.weaponChoice]);
                audioPlayer.clip = weaponSounds[SaveScript.weaponChoice];
                SaveScript.staminaAmt -= staminaCost[SaveScript.weaponChoice];
            }
        }
        // kiểm tra xem transition có đang chuyển đổi hay không
        if (Input.GetMouseButtonDown(0) && playerInfo.IsTag("nonAttack") && !anim.IsInTransition(0)) // kiểm tra xem có nhấn chuột trái không
        {
            if (canMove)
            {
                //currPos=defautlePos;
                ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit, 300, moveLayer))
                {
                    if (hit.transform.gameObject.CompareTag("Enemy")|| hit.transform.gameObject.CompareTag("spider")
                        || hit.transform.gameObject.CompareTag("dragon"))
                    {
                        nav.isStopped = false;
                        SaveScript.theTarget = hit.transform.gameObject;
                        nav.destination = hit.point;
                        transform.LookAt(SaveScript.theTarget.transform);
                        StartCoroutine(MoveTo());
                    }
                    else
                    {
                        SaveScript.theTarget = null;
                        nav.destination = hit.point;
                        nav.isStopped = false;
                    }
                }
            }
        }

        if (velocitySpeed != 0)
        {
            if (!SaveScript.carryingWeapon)
            {
                anim.SetBool("sprinting", true);
                anim.SetBool("carryWeapon", false);
            }

            if (SaveScript.carryingWeapon)
            {
                anim.SetBool("sprinting", true);
                anim.SetBool("carryWeapon", true);
            }
            moving = true;
        }

        if (velocitySpeed == 0)
        {
            anim.SetBool("sprinting", false);
            moving = false;
        }

        // điều khiển xoay cho cam số 2
        if (Input.GetMouseButton(1)) // nhấn giữ chuột phải thì xoay được xung quanh nhân vật
        {
            cot.m_XAxis.m_InputAxisName = axisNamed;

            //if (pos.x != 0 || pos.y != 0)
            //{
            //    currPos = pos / 200;
            //}

        }
        // nhả chuột phải ra thì ko xoay dc 
        if (Input.GetMouseButtonUp(1))
        {
            cot.m_XAxis.m_InputAxisName = null;
            cot.m_XAxis.m_InputAxisValue = 0;
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            if (freeCamActive)
            {
                freeCam.SetActive(true);
                staticCam.SetActive(false);
                freeCamActive = false;
            }
            else if (!freeCamActive)
            {
                freeCam.SetActive(false);
                staticCam.SetActive(true);
                freeCamActive = true;
            }
        }
        // kiểm tra xem các bộ phận tay chân,.. của gameobj có đang được bật active hay ko 

        if (playerObjs[0].activeSelf)
        {
            if (SaveScript.invisible)
            {
                for (int i = 0; i < playerObjs.Length; i++)
                {
                    playerObjs[i].SetActive(false);
                }
            }
        }

        // phép tàng hình
        if (SaveScript.manaAmt <= 0.1f)
        {

            if (!playerObjs[0].activeSelf)
            {
                if (!SaveScript.invisible)
                {
                    for (int i = 0; i < playerObjs.Length; i++)
                    {
                        playerObjs[i].SetActive(true);
                        SaveScript.changeArmor=true;
                    }
                }
            }
        }

        // thay đổi trang phục
        if (SaveScript.changeArmor)
        {
            for (int i = 0; i < armorTorso.Length; i++)
            {
                armorTorso[i].SetActive(false);
            }
            armorTorso[SaveScript.armor].SetActive(true);

            for (int i = 0; i < armorLeg.Length; i++)
            {
                armorLeg[i].SetActive(false);
            }
            armorLeg[SaveScript.armor].SetActive(true);
            SaveScript.changeArmor = false;
        }

       

        if (currentHeath > SaveScript.playerHealth)
        {
            hitEffect.SetActive(true);
            currentHeath = SaveScript.playerHealth;
            StartCoroutine(hitEffectOff());
        }

    }

    IEnumerator hitEffectOff()
    {
        yield return hitOff;
        hitEffect.SetActive(false);
    }
    // bật hiệu ứng đường đánh khi sử dụng vũ khí
    public void TrailOn()
    {
        trailObj.GetComponent<Renderer>().enabled = true;
    }

    public void TrailOff()
    {
        trailObj.GetComponent<Renderer>().enabled = false;
    }

    public void PlayWeaponSound()
    {
        audioPlayer.Play();
    }

    IEnumerator MoveTo()
    {
        yield return approachEnemy;
        nav.isStopped = true;
    }

    IEnumerator TurnOffTrail()
    {
        yield return trailOffTime;
        trailObj = GameObject.Find("Trail");
        trailObj.GetComponent<Renderer>().enabled = false;
    }
}
