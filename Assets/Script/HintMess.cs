using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HintMess : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    public GameObject hintBox;
    public Text message;
    private Vector3 screenPoint;
    [SerializeField] private Canvas canvas;
    private RectTransform hintBoxRectTransform;

    private bool displaying = true;
    private bool overIcon = false;
    public int objectType;

    public GameObject theCanvas;

    public Sprite cursorBasic;
    public Sprite cursorHand;
    public Image cursorImage;
    private AudioSource audioPlayer;

    public GameObject inventoryObject;
    public bool magic;
    public bool spell;

    public bool left=true;
    public void OnPointerEnter(PointerEventData eventData)
    {
        overIcon = true;
        if (displaying)
        {
            cursorImage.sprite = cursorHand;
            // hiện gợi ý 
            hintBox.SetActive(true);

            if (left)
            {
                screenPoint.x = Input.mousePosition.x + Screen.width /3; // tính từ vị trí cộng gợi ý bằng 1/3 độ rộng màn hình
            }
            else
            {
                screenPoint.x = Input.mousePosition.x - 400; // tính từ vị trí trừ gợi ý bằng 400 độ rộng màn hình
            }
            screenPoint.y = Input.mousePosition.y;// bảng gợi ý hiện theo trục y của vị trí chuột
            screenPoint.z = 1f;

            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPoint,
                canvas.worldCamera,
                out localPoint
            );

            hintBoxRectTransform.anchoredPosition = localPoint;
            MessageDisplay();
        }
    }


    private void MessageDisplay()
    {
        if (objectType == 0)
        {
            message.text = "Empty";
        }
        if (objectType == 1)
        {
            message.text = InventoryItems.redMushrooms.ToString() + " red mushrooms to be used in potions";
        }
        if (objectType == 2)
        {
            message.text = InventoryItems.purpleMushrooms.ToString() + " purple mushrooms to be used in potions";
        }
        if (objectType == 3)
        {
            message.text = InventoryItems.brownMushrooms.ToString() + " brown mushrooms to be used in potions";
        }
        if (objectType == 4)
        {
            message.text = InventoryItems.blueFlowers.ToString() + " blue flowers to be used in potions";
        }
        if (objectType == 5)
        {
            message.text = InventoryItems.redFlowers.ToString() + " red flowers to be used in potions";
        }
        if (objectType == 6)
        {
            message.text = InventoryItems.roots.ToString() + " roots to be used in potions";
        }
        if (objectType == 7)
        {
            message.text = InventoryItems.leafDew.ToString() + " leafDew to be used in potions";
        }
        if (objectType == 8)
        {
            message.text = "key to open chests";
        }
        if (objectType == 9)
        {
            message.text = InventoryItems.dragonEgg.ToString() + " dragon eggs to be used in potions";
        }
        if (objectType == 10)
        {
            message.text = InventoryItems.bluePotion.ToString() + " blue potion to be used in potions";
        }
        if (objectType == 11)
        {
            message.text = InventoryItems.purplePotion.ToString() + " purple potion to be used in potions";
        }
        if (objectType == 12)
        {
            message.text = InventoryItems.greenPotion.ToString() + " green potion to be used in potions";
        }
        if (objectType == 13)
        {
            message.text = InventoryItems.redPotion.ToString() + " red potion to be used in potions";
        }
        if (objectType == 14)
        {
            message.text = InventoryItems.bread.ToString() + " bread used to replenish health";
        }
        if (objectType == 15)
        {
            message.text = InventoryItems.cheese.ToString() + " cheese used to replenish health";
        }
        if (objectType == 16)
        {
            message.text = InventoryItems.meat.ToString() + " meat used to replenish health";
        }

        if (objectType == 20)
        {
            message.text = " explosive fire attack";
        }
        if (objectType == 21)
        {
            message.text = " replenishes full health";
        }
        if (objectType == 22)
        {
            message.text = " become invisible for as long as mana lasts";
        }
        if (objectType == 23)
        {
            message.text = " become invunarability for as long as mana lasts";
        }
        if (objectType == 24)
        {
            message.text = " double streng for as long as mana lasts";
        }
        if (objectType == 25)
        {
            message.text = " swirl attack";
        }

        if (objectType == 30)
        {
            message.text = " magic attack 1";
        }

        if (objectType == 31)
        {
            message.text = " magic attack 2";
        }

        if (objectType == 32)
        {
            message.text = " magic attack 3";
        }

        if (objectType == 33)
        {
            message.text = " magic attack 4";
        }

        if (objectType == 34)
        {
            message.text = " magic attack 5";
        }

        if (objectType == 35)
        {
            message.text = " magic attack 6";
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursorImage.sprite = cursorBasic;
        overIcon = false;
        hintBox.SetActive(false);
    }

    void Awake()
    {
        // Tìm RectTransform của hintBox tự động
        if (hintBox != null)
        {
            hintBoxRectTransform = hintBox.GetComponent<RectTransform>();
        }
    }
    void Start()
    {
        hintBox.SetActive(false);
        audioPlayer=inventoryObject.GetComponent<AudioSource>();
    }


    void Update()
    {
        //khi nhấn vào thì biến mất hintbox
        if (overIcon)
        {
            if (Input.GetMouseButtonDown(0))
            {
                audioPlayer.clip=inventoryObject.GetComponent<InventoryItems>().selectSound;
                audioPlayer.Play();
                displaying = false;
                hintBox.SetActive(false);
                if (magic)
                {
                    if (objectType != 0)
                    {

                        // khi trỏ chuột vào thì lấy ra được objectType
                        inventoryObject.GetComponent<InventoryItems>().selected = objectType - 20;
                        //Debug.Log("objectType "+objectType);
                        inventoryObject.GetComponent<InventoryItems>().set = true;
                    }



                }
                if (spell)
                {
                    if (objectType != 0)
                    {

                        // khi trỏ chuột vào thì lấy ra được objectType
                        inventoryObject.GetComponent<InventoryItems>().selected = objectType - 30;
                        inventoryObject.GetComponent<InventoryItems>().setTwo = true;
                    }
                }

                if (objectType == 14)
                {
                    SaveScript.playerHealth += .05f;
                    InventoryItems.bread--;
                }
                if (objectType == 15)
                {
                    SaveScript.playerHealth += .08f;
                    InventoryItems.cheese--;
                }
                if (objectType == 16)
                {
                    SaveScript.playerHealth += .1f;
                    InventoryItems.meat--;
                }

                Debug.Log("select " + inventoryObject.GetComponent<InventoryItems>().selected);
            }
        }
        // set lại displaying đã sẳn sàng để hiển thị
        if (Input.GetMouseButtonUp(0))
        {
            displaying = true;

        }
    }

    // kiểm tr và cập nhật value của potion  khi click vào vật phẩm
    public void OnPointerClick(PointerEventData eventData)
    {
        theCanvas.GetComponent<CreatePotion>().thisValue = objectType;
        theCanvas.GetComponent<CreatePotion>().UpdateValue();
    }
}
