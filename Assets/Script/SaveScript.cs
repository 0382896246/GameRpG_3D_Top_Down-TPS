using System.IO;
using UnityEngine;



public class SaveScript : MonoBehaviour
{
    public static SaveScript instance;
    public static int pchar = 0;
    public static string pname = "player";
    public static Vector3 savePosition;
    public static Quaternion saveRotation;
    public static GameObject spawnPoint;
    public static GameObject theTarget;
    public static float manaAmt = 1f;
    public static float staminaAmt = 1f;
    public static bool invisible;
    public static bool invulnerable;
    public static float strengthAmt = .1f;
    public static float manaPowerAmt = .1f;
    public static float staminaPowerAmt = .1f;
    public static int killAmt;
    public static int weaponChoice;
    public static bool weaponChange;
    public static bool carryingWeapon;
    public static int armor;
    public static bool changeArmor;
    public static int weaponIncrease;
    public static int strengthIncrease;

    private int checkAmt = 1;
    public static float playerLevel = .1f;
    public static float playerHealth = 1f;
    public static float armorValue = 0;
    public static int enemiesOnScreen;

    public static bool saving = false;
    public static bool continueData = false;
    public static bool newGame = false;
    private bool checkForLoad = false;
    private GameObject inventoryObj;

    //public save data 

    public int pcharS;
    public string pnameS;
    public Vector3 savePositionS;
    public Quaternion saveRotationS;
    public float strengthAmtS;
    public float manaPowerAmtS;
    public float staminaPowerAmtS;
    public int killAmtS;
    public int weaponChoiceS;
    public bool carryingWeaponS;
    public int armorS;
    public float playerLevelS;
    public int weaponIncreaseS;
    public float playerHealthS;
    public int strengthIncreaseS;
    public float armorValueS;
    public int goldS;
    public bool keyS;
    public int redMushroomsS;
    public int purpleMushroomsS;
    public int brownMushroomsS;
    public int blueFlowersS;
    public int redFlowersS;
    public int rootsS;
    public int leafDewS;
    public int dragonEggS;
    public int redPotionS;
    public int bluePotionS;
    public int greenPotionS;
    public int purplePotionS;
    public int breadS;
    public int cheeseS;
    public int meatS;
    public bool magicCollectedS;
    public bool spellsCollectedS;
    public bool[] weaponS;
    public int[] objectTypeS;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Start()
    {

        if (newGame)
        {
            pname = "player";
            manaAmt = 1.0f;
            staminaAmt = 1.0f;
            strengthAmt = 0.1f;
            manaPowerAmt = 0.1f;
            staminaPowerAmt = 0.1f;
            invisible = false;
            invulnerable = false;
            killAmt = 0;
            weaponChoice = 0;
            weaponChange = false;
            carryingWeapon = false;
            armor = 0;
            changeArmor = false;
            playerLevel = 0.1f;
            weaponIncrease = 0;
            playerHealth = 1.0f;
            strengthIncrease = 0;
            armorValue = 0;
            enemiesOnScreen = 0;
            BookCollect.magicCollected = false;
            BookCollect.spellCollected = false;
            
        }

        if (continueData)
        {
            //Debug.Log("1");
            string fileLocation = Application.persistentDataPath + "/save.dat";
            StreamReader reader = new StreamReader(fileLocation);
            string saveData = reader.ReadToEnd();
            reader.Close();
            JsonUtility.FromJsonOverwrite(saveData, this);// mục đích khôi phục lại tiến độ theo đúng object đang chạy

            pchar = pcharS;

            savePosition=savePositionS;
            saveRotation = saveRotationS;
          
           
            checkForLoad = true;
        }
    }

    // Update is called once per frame
    void Update()
    {

   
        if (manaAmt < 1)
        {
            manaAmt += (manaPowerAmt / 10 + 0.04f) * Time.deltaTime;
        }

        if (manaAmt <= 0)
        {
            manaAmt = 0;
        }
        if (manaAmt < 0.03f)
        {
            invisible = false;
            invulnerable = false;
            strengthIncrease = 0;
        }

        if (staminaAmt < 1)
        {
            staminaAmt += (staminaPowerAmt / 10 + 0.04f) * Time.deltaTime;
        }

        if (staminaAmt <= 0)
        {
            staminaAmt = 0;
        }


        // tăng cấp khi diệt quái
        if (killAmt == checkAmt)
        {
            playerLevel += .1f;
            checkAmt = killAmt + 10;
            strengthAmt = playerLevel;
            manaPowerAmt = playerLevel;
            staminaPowerAmt = playerLevel;
            // tăng cấp tăng dame cho vũ khí 
            weaponIncrease = System.Convert.ToInt32(weaponIncrease * 90); // làm tròn từ các chữ số thập phân
        }

        if (armor == 1)
        {
            armorValue = 0.002f;
        }
        if (armor == 2)
        {
            armorValue = 0.004f;
        }

        //saving
        if (saving)
        {
            saving = false;
            if (inventoryObj == null)
            {
                inventoryObj = GameObject.Find("InventoryCanvas");
            }
            pcharS = pchar;
            pnameS = pname;
            savePositionS = savePosition;
            saveRotationS = saveRotation;
            strengthAmtS = strengthAmt;
            manaPowerAmtS = manaPowerAmt;
            staminaPowerAmtS = staminaPowerAmt;
            killAmtS = killAmt;
            weaponChoiceS = weaponChoice;
            carryingWeaponS = carryingWeapon;
            armorS = armor;
            playerLevelS = playerLevel;
            weaponIncreaseS = weaponIncrease;
            playerHealthS = playerHealth;
            strengthIncreaseS = strengthIncrease;
            armorValueS = armorValue;
            goldS = InventoryItems.gold;
            keyS = InventoryItems.key;
            redMushroomsS = InventoryItems.redMushrooms;
            purpleMushroomsS = InventoryItems.purpleMushrooms;
            brownMushroomsS = InventoryItems.brownMushrooms;
            blueFlowersS = InventoryItems.blueFlowers;
            redFlowersS = InventoryItems.redFlowers;
            rootsS = InventoryItems.roots;
            leafDewS = InventoryItems.leafDew;
            dragonEggS = InventoryItems.dragonEgg;
            redPotionS = InventoryItems.redPotion;
            bluePotionS = InventoryItems.bluePotion;
            greenPotionS = InventoryItems.greenPotion;
            purplePotionS = InventoryItems.purplePotion;
            breadS = InventoryItems.bread;
            cheeseS = InventoryItems.cheese;
            meatS = InventoryItems.meat;
            magicCollectedS = BookCollect.magicCollected;
            spellsCollectedS = BookCollect.spellCollected;
            weaponS = inventoryObj.GetComponent<InventoryItems>().weapons;

            for (int i = 0; i < 16; i++)
            {
                objectTypeS[i] = inventoryObj.GetComponent<InventoryItems>().emptySlot[i].transform.gameObject.GetComponent<HintMess>().objectType;
            }

            // biến đổi class này thành file json
            string saveData = JsonUtility.ToJson(this);

            // lưu thành 1 file có tên là save.dat trên máy người chơi
            string fileLocation = Application.persistentDataPath + "/save.dat";
            // mở file đó trên máy người chơi.Nếu chưa có thì tạo mới file
            StreamWriter writer = new StreamWriter(fileLocation);
            // ghi lại saveData lên file 
            writer.WriteLine(saveData);
            writer.Close();//đóng lại hoàn thành quá trình ghi
                           //load lại thông tin cho UI sau khi đã load xong scene tránh không đồng bộ
           

        }
        if (checkForLoad)
        {
            if (inventoryObj == null)
            {
                inventoryObj = GameObject.Find("InventoryCanvas");
            }
            if (inventoryObj != null)
            {
                PlayerMove.canMove = true;
                pname = pnameS;
                strengthAmt = strengthAmtS;
                manaPowerAmt = manaPowerAmtS;
                staminaPowerAmt = staminaPowerAmtS;
                killAmt = killAmtS;
                weaponChoice = weaponChoiceS;
                carryingWeapon = carryingWeaponS;
                armor = armorS;
                playerLevel = playerLevelS;
                weaponIncrease = weaponIncreaseS;
                playerHealth = playerHealthS;
                strengthIncrease = strengthIncreaseS;
                armorValue = armorValueS;
                InventoryItems.gold = goldS;
                InventoryItems.key = keyS;
                InventoryItems.redMushrooms = redMushroomsS;
                InventoryItems.purpleMushrooms = purpleMushroomsS;
                InventoryItems.brownMushrooms = brownMushroomsS;
                InventoryItems.blueFlowers = blueFlowersS;
                InventoryItems.redFlowers = redFlowersS;
                InventoryItems.roots = rootsS;
                InventoryItems.leafDew = leafDewS;
                InventoryItems.dragonEgg = dragonEggS;
                InventoryItems.redPotion = redPotionS;
                InventoryItems.bluePotion = bluePotionS;
                InventoryItems.greenPotion = greenPotionS;
                InventoryItems.purplePotion = purplePotionS;
                InventoryItems.bread = breadS;
                InventoryItems.cheese = cheeseS;
                InventoryItems.meat = meatS;
                BookCollect.magicCollected = magicCollectedS;
                BookCollect.spellCollected = spellsCollectedS;
                inventoryObj.GetComponent<InventoryItems>().weapons = weaponS;

                if (magicCollectedS)
                {
                    inventoryObj.GetComponent<InventoryItems>().magicUI.SetActive(true);
                }

                if (spellsCollectedS)
                {
                    inventoryObj.GetComponent<InventoryItems>().spellsUI.SetActive(true);
                }

                if (carryingWeapon)
                {
                    weaponChange = true;
                }
                if (armor > 0)
                {
                    changeArmor = true;
                }
                for (int i = 0; i < 16; i++)
                {
                    inventoryObj.GetComponent<InventoryItems>().emptySlot[i].sprite = inventoryObj.GetComponent<InventoryItems>().icons[objectTypeS[i]];
                    inventoryObj.GetComponent<InventoryItems>().emptySlot[i].transform.gameObject.GetComponent<HintMess>().objectType = objectTypeS[i];
                }
                checkForLoad = false;
            }
        }

    }
}
