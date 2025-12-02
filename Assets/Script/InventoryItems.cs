using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItems : MonoBehaviour
{
    public GameObject inventoryObject;
    public GameObject openBook;
    public GameObject closeBook;

    public GameObject messageBox;
    public GameObject potionBook;

    public GameObject inventoryScreen;
    public GameObject statsScreen;
    public GameObject deedsScreen;
    public GameObject optionScreen;
    public GameObject characterDisplay;

    public Image[] emptySlot;
    public Sprite[] icons;
    public Sprite emptyIcon;

    private bool openOption = false;
    private AudioSource audioPlayer;

    public AudioClip bookOpenSound;
    public AudioClip selectSound;
    public AudioClip buySound;
    public AudioClip createPotionSound;
    public AudioClip pickUpSound;

    public GameObject magicUI;
    public GameObject spellsUI;

    private GameObject playerObj;
    private Animator playerAnim;
    private float weightAmt = 1.0f;
    private bool changeWeight;
    private AnimatorStateInfo playerInfo;

    public static int redMushrooms = 0;
    public static int purpleMushrooms = 0;
    public static int brownMushrooms = 0;
    public static int blueFlowers = 0;
    public static int redFlowers = 0;
    public static int roots = 0;
    public static int leafDew = 0;
    public static int dragonEgg = 0;
    public static int redPotion = 0;
    public static int bluePotion = 0;
    public static int greenPotion = 0;
    public static int purplePotion = 0;
    public static int bread = 0;
    public static int cheese = 0;
    public static int meat = 0;
    public static bool key;

    public static int newIcon = 0;
    public static int gold = 200;
    public static bool iconUpdate;
    private int max;
    public GameObject theCanvas;

    [HideInInspector]
    public string entry;
    public string[] items;

    [HideInInspector]
    public int currentID = 0;
    [HideInInspector]
    public int checkAmt = 0;
    private int maxTwo;
    private int maxThree;

    public Image[] UISlots;
    public Sprite[] magicSlots;
    public Sprite[] spellSlots;


    public KeyCode[] keys;
    public bool set;
    public bool setTwo;
    [HideInInspector]
    public int selected = 0;
    public int[] magicAttack;

    public GameObject[] magicParticle;
    public AudioClip[] magicSound;
    public Image manaBar;
    public Image staminaBar;
    public Image healthImage;

    public bool[] weapons;
    public Text[] messages;
    private int maxFour;

    private GameObject miniMapView;
    private GameObject miniMapCompass;

    public GameObject mapCam;
    public GameObject mapScreen;

    public GameObject[] itemsBlackMith;
    //public int[] magicDamage;
    void Start()
    {
        optionScreen.SetActive(false);
        inventoryObject.SetActive(false);
        openBook.SetActive(false);
        closeBook.SetActive(true);
        deedsScreen.SetActive(false);
        max = emptySlot.Length;
        maxTwo = items.Length;
        maxThree = emptySlot.Length;
        potionBook.SetActive(false);
        audioPlayer = GetComponent<AudioSource>();
        playerObj = GameObject.FindGameObjectWithTag("Player");
        playerAnim = playerObj.GetComponent<Animator>();
        maxFour = messages.Length;

        miniMapView = GameObject.FindGameObjectWithTag("miniMapItem");
        miniMapCompass = GameObject.FindGameObjectWithTag("compass");

        if (SaveScript.newGame)
        {
            redMushrooms = 0;
            purpleMushrooms = 0;
            brownMushrooms = 0;
            blueFlowers = 0;
            redFlowers = 0;
            roots = 0;
            leafDew = 0;
            dragonEgg = 0;
            redPotion = 0;
            bluePotion = 0;
            greenPotion = 0;
            purplePotion = 0;
            bread = 0;
            cheese = 0;
            meat = 0;
            gold = 200;
            newIcon = 0;
            iconUpdate = false;
        }


        if (SaveScript.pchar == 0 || SaveScript.pchar == 2 || SaveScript.pchar == 3)
        {
            itemsBlackMith[0].SetActive(true);
        }
        else
        {
            itemsBlackMith[1].SetActive(true);
        }

    }

    // Update is called once per frame
    void Update()
    {

        if (SaveScript.newGame)
        {
            SaveScript.newGame = false;
        }
        // lấy thông tin của layer thứ nhất (magic)
        playerInfo = playerAnim.GetCurrentAnimatorStateInfo(1);

        healthImage.fillAmount = SaveScript.playerHealth;

        // nếu đã có vật phẩm đó rồi thì không cần update 
        if (iconUpdate)
        {
            for (int i = 0; i < max; i++)
            {
                if (emptySlot[i].sprite == emptyIcon)
                {
                    max = i;
                    emptySlot[i].sprite = icons[newIcon];
                    emptySlot[i].transform.gameObject.GetComponent<HintMess>().objectType = newIcon;
                }
            }
            StartCoroutine(Reset());
        }



        if (set)
        {

            for (int i = 0; i < UISlots.Length; i++)
            {
                if (Input.GetKeyDown(keys[i]))
                {
                    set = false;

                    UISlots[i].sprite = magicSlots[selected];
                    magicAttack[i] = selected; // gán lại index phép đã chọn

                    // nếu đã chọn phép đó rồi thì phép đó bị mất trong kho 
                    theCanvas.GetComponent<CreatePotion>().Remove(selected);
                }
            }
        }

        if (setTwo)
        {

            for (int i = 0; i < UISlots.Length; i++)
            {
                if (Input.GetKeyDown(keys[i]))
                {
                    setTwo = false;
                    UISlots[i].sprite = spellSlots[selected];
                    magicAttack[i] = selected += 6; // gán lại index phép đã chọn
                    // cộng 6 là vì 6 slot đầu của magic 6 slot sau là của spell là tổng cộng có 12 cái index

                }
            }
        }

        if (Input.anyKey && Time.timeScale == 1)
        {
            for (int i = 0; i < UISlots.Length; i++)
            {
                if (Input.GetKeyDown(keys[i]))
                {
                    if (UISlots[i].sprite != emptyIcon)
                    {
                        if (SaveScript.manaAmt > 0.1f)
                        {
                            Instantiate(magicParticle[magicAttack[i]], SaveScript.spawnPoint.transform.position,
                                SaveScript.spawnPoint.transform.rotation);
                            audioPlayer.clip = magicSound[magicAttack[i]];
                            audioPlayer.Play();
                            playerAnim.SetTrigger("magicAttack");
                            playerAnim.SetLayerWeight(1, 1);
                            weightAmt = 1;
                        }

                        if (magicAttack[i] < 6 && SaveScript.manaAmt > 0.1)
                        {
                            UISlots[i].sprite = emptyIcon;
                        }
                    }
                }
            }
        }

        manaBar.fillAmount = SaveScript.manaAmt;

        // nếu stamina không bằng với stamina trong savescript thì tăng từ từ lên 
        if (SaveScript.staminaAmt != staminaBar.fillAmount)
        {
            staminaBar.fillAmount = Mathf.Lerp(staminaBar.fillAmount, SaveScript.staminaAmt, 2 * Time.deltaTime);
        }

        if (playerInfo.IsTag("magic"))
        {
            changeWeight = true;
        }

        if (changeWeight)
        {
            weightAmt -= 0.4f * Time.deltaTime;
            playerAnim.SetLayerWeight(1, weightAmt);
            if (weightAmt <= 0)
            {
                changeWeight = false;
            }
        }
        if (cheese == 0)
        {
            RemoveIcon(15);
        }
        if (bread == 0)
        {
            RemoveIcon(14);
        }
        if (meat == 0)
        {
            RemoveIcon(16);
        }

    }

    public void UpdateMessages(string message)
    {
        for (int i = 0; i < maxFour; i++)
        {
            if (messages[i].text == "blank")
            {
                maxFour = i;
                messages[i].text = message;
            }
        }
        maxFour = messages.Length;
    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(.1f);
        iconUpdate = false;
        max = emptySlot.Length;
    }

    // kiểm tra số lượng sau khi chọn và nếu hết thì xóa lun icon
    public void CheckStatics()
    {
        for (int i = 0; i < maxTwo; i++)
        {
            if (i == currentID)
            {
                maxTwo = i;
                entry = items[i];
                checkAmt = System.Convert.ToInt32(typeof(InventoryItems).GetField(entry).GetValue(null));
                checkAmt--;
                typeof(InventoryItems).GetField(entry).SetValue(null, checkAmt);

                if (checkAmt == 0)
                {
                    RemoveIcon(i);
                }
            }
        }
        maxTwo = items.Length;
    }

    private void RemoveIcon(int item)
    {
        for (int i = 0; i < maxThree; i++)
        {
            if (emptySlot[i].sprite == icons[item])
            {
                maxThree = i;
                emptySlot[i].sprite = icons[0];
                emptySlot[i].transform.gameObject.GetComponent<HintMess>().objectType = 0;
            }
        }
        maxThree = emptySlot.Length;
    }

    public void Open()
    {
        messageBox.SetActive(false);
        inventoryObject.SetActive(true);
        openBook.SetActive(true);
        closeBook.SetActive(false);
        audioPlayer.clip = bookOpenSound;
        audioPlayer.Play();
        SaveScript.theTarget = null;
        OpenInventoryScreen();
        miniMapView.SetActive(false);
        miniMapCompass.SetActive(false);
        Time.timeScale = 0;
    }
    public void Close()
    {
        inventoryObject.SetActive(false);
        openBook.SetActive(false);
        closeBook.SetActive(true);
        audioPlayer.clip = bookOpenSound;
        audioPlayer.Play();
        characterDisplay.SetActive(false);
        miniMapView.SetActive(true);
        miniMapCompass.SetActive(true);
        Time.timeScale = 1;
    }

    public void OpenInventoryScreen()
    {
        statsScreen.SetActive(false);
        deedsScreen.SetActive(false);
        characterDisplay.SetActive(false);
        mapScreen.SetActive(false);
        mapCam.SetActive(false);
        inventoryScreen.SetActive(true);
    }

    public void OpenOptions()
    {
        if (!openOption)
        {
            optionScreen.SetActive(true);
            Time.timeScale = 0;
            openOption = true;
        }
        else if (openOption)
            {
                optionScreen.SetActive(false);
                Time.timeScale = 1;
                openOption = false;
            }
    }

    public void OpenStatsScreen()
    {
        inventoryScreen.SetActive(false);
        deedsScreen.SetActive(false);
        mapScreen.SetActive(false);
        mapCam.SetActive(false);
        statsScreen.SetActive(true);
        characterDisplay.SetActive(true);
        characterDisplay.GetComponent<PlayerDisplay>().ChangeDisplayArmor();
        statsScreen.GetComponent<StatsUpdate>().updatedWeapons = true;
    }

    public void OpenDeedsScreen()
    {
        inventoryScreen.SetActive(false);
        statsScreen.SetActive(false);
        mapScreen.SetActive(false);
        mapCam.SetActive(false);
        deedsScreen.SetActive(true);
        characterDisplay.SetActive(false);
        deedsScreen.GetComponent<DeedScript>().canUpdate = true;
    }

    public void OpenMapScreen()
    {
        inventoryScreen.SetActive(false);
        statsScreen.SetActive(false);
        deedsScreen.SetActive(false);
        mapScreen.SetActive(true);
        mapCam.SetActive(true);
        characterDisplay.SetActive(false);
        deedsScreen.GetComponent<DeedScript>().canUpdate = true;
    }

    public void OpenPotionBook()
    {
        potionBook.SetActive(true);
        theCanvas.GetComponent<CreatePotion>().value = 0;
        theCanvas.GetComponent<CreatePotion>().thisValue = 0;
    }

    public void ClosePotionBook()
    {
        theCanvas.GetComponent<CreatePotion>().value = 0;
        theCanvas.GetComponent<CreatePotion>().thisValue = 0;
        potionBook?.SetActive(false);
    }
}
