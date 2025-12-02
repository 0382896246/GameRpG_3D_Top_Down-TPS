using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BuyScript : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;
    [SerializeField] private int[] amt;
    [SerializeField] private int[] cost;
    [SerializeField] private int[] iconNum;
    [SerializeField] private int[] inventoryItems;
    [SerializeField] private Text[] itemsAmtText;
    [SerializeField] private Text currencyText;
    private AudioSource audioPlayer;

    [SerializeField] private GameObject invetoryObject;
    private Text compare;
    public bool tavern = true;
    private int max = 0;

    private bool canClick = true;
    private void Start()
    {
        max = itemsAmtText.Length;
        currencyText.text = InventoryItems.gold.ToString();
        audioPlayer=invetoryObject.GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
          //  Time.timeScale = 0;
            PlayerMove.nav.isStopped = true;
        }
    }

    public void Close()
    {
        shopUI.SetActive(false);
       // Time.timeScale = 1;
        PlayerMove.nav.isStopped = false;
    }

    

    public void BuyButton()
    {
        if (canClick)
        {
            for (int i = 0; i < max; i++)
            {
                if (itemsAmtText[i] == compare)
                {
                    max = i;
                    if (amt[i] > 0)
                    {
                        if (tavern) // khi cửa hàng còn mở
                        {
                            UpdateTavernItem();
                        }
                        else
                        {
                            UpdateWizardAmt();
                        }
                        if (InventoryItems.gold >= cost[i])
                        {
                            // kiểm tra vật phẩm này đã có trong kho hàng chưa
                            if (inventoryItems[i] == 0)
                            {
                                InventoryItems.newIcon = iconNum[i];
                                InventoryItems.iconUpdate = true; // cho update icon vào ô
                            }
                            InventoryItems.gold -= cost[i];
                            audioPlayer.clip= invetoryObject.GetComponent<InventoryItems>().buySound;
                            audioPlayer.Play();
                            // nếu vật phẩm đã có rồi chỉ việc update số lượng
                            if (tavern)
                            {
                                // tăng số lượng vật phẩm mua lên
                                SetTavernAmt(i);
                            }
                            else
                            {

                                SetWizardAmt(i);
                            }
                        }
                    }
                }
            }
        }

    }

    private void SetWizardAmt(int i)
    {
        // cập nhật số lượng đã mua trong kho đồ của player
        switch (i)
        {

            case 0:
                InventoryItems.redPotion++;
                Debug.Log("run");
                break;
            case 1:
                InventoryItems.purplePotion++;
                break;
            case 2:
                InventoryItems.bluePotion++;
                break;
            case 3:
                InventoryItems.greenPotion++;
                break;
            case 4:
                InventoryItems.dragonEgg++;
                break;
            case 5:
                InventoryItems.roots++;
                break;
            case 6:
                InventoryItems.leafDew++;
                break;

        }


        // cập nhật lại số lượng mặt hàng có trong cửa hàng hiện tại và vàng hiện có
        UpdataAll(i);
    }

    private void UpdataAll(int i)
    {
        amt[i]--;
        itemsAmtText[i].text = amt[i].ToString();
        UpdateGold();
        max = itemsAmtText.Length;
    }

    private void UpdateWizardAmt()
    {
        inventoryItems[0] = InventoryItems.redPotion;
        inventoryItems[1] = InventoryItems.purplePotion;
        inventoryItems[2] = InventoryItems.bluePotion;
        inventoryItems[3] = InventoryItems.greenPotion;
        inventoryItems[4] = InventoryItems.dragonEgg;
        inventoryItems[5] = InventoryItems.roots;
        inventoryItems[6] = InventoryItems.leafDew;
    }

    private void SetTavernAmt(int i)
    {
        // cập nhật số lượng đã mua trong kho đồ của player
        switch (i)
        {
            case 0:
                InventoryItems.bread++;
                break;
            case 1:
                InventoryItems.cheese++;
                break;
            case 2:
                InventoryItems.meat++;
                break;
        }

        // cập nhật lại số lượng mặt hàng có trong cửa hàng hiện tại và vàng hiện có
        UpdataAll(i);
    }

    public void UpdateGold()
    {
        currencyText.text = InventoryItems.gold.ToString();
    }

    private void UpdateTavernItem()
    {
        inventoryItems[0] = InventoryItems.bread;
        inventoryItems[1] = InventoryItems.cheese;
        inventoryItems[2] = InventoryItems.meat;
    }

    public void bread()
    {
        compare = itemsAmtText[0];
        Check(0);
    }

    public void cheese()
    {
        compare = itemsAmtText[1];
        Check(1);
    }

    public void meat()
    {
        compare = itemsAmtText[2];
        Check(2);
    }

    public void RedPotion()
    {
        compare = itemsAmtText[0];
        Check(0);
    }

    public void PurplrePotion()
    {
        compare = itemsAmtText[1];
        Check(1);
    }

    public void BluePotion()
    {
        compare = itemsAmtText[2];
        Check(2);
    }

    public void GreenPotion()
    {
        compare = itemsAmtText[3];
        Check(3);
    }

    public void DragonEgg()
    {
        compare = itemsAmtText[4];
        Check(4);
    }

    public void Root()
    {
        compare = itemsAmtText[5];
        Check(5);
    }

    public void Dew()
    {
        compare = itemsAmtText[6];
        Check(6);
    }
    void Check(int i)
    {
        if (amt[i] > 0)
        {
            canClick = true;
        }
        else
        {
            canClick = false;
        }
    }
}
