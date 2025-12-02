using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text buttonText;
    public Text shopOwerText;
    public Color32 messageOn;
    public Color32 messageOff;
    [SerializeField] private GameObject[] shopUI;

    [HideInInspector]
    public int shopNu = 0;

    public string shopMessage;
    public GameObject inventoryObj;
    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = messageOn;
        PlayerMove.canMove = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.color = messageOff;
        PlayerMove.canMove = true;

    }

    // Start is called before the first frame update
    void Start()
    {
        shopOwerText.text = "hello " + SaveScript.pname + " how can i held you ?";
    }

    public void Message1()
    {
        shopOwerText.text = shopMessage;
        if (inventoryObj != null)
        {
            if (shopMessage != "not much going on around here")
            {

                inventoryObj.GetComponent<InventoryItems>().UpdateMessages(shopMessage);
            }
        }
    }
    public void Message2()
    {
        shopOwerText.text = "select items from the list";
        shopUI[shopNu].SetActive(true);
        if (shopNu < 6)
        {
            shopUI[shopNu].GetComponent<BuyScript>().UpdateGold();
        }
    }

    private void Update()
    {
        if (PlayerMove.canMove && PlayerMove.moving)
        {
            if (shopUI != null)
            {
                shopOwerText.text = "hello " + SaveScript.pname + " how can i held you ?";
                shopUI[shopNu].SetActive(false);
            }
        }
    }
}
