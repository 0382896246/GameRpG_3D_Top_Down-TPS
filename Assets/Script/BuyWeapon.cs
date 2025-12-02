using UnityEngine;
using UnityEngine.UI;

public class BuyWeapon : MonoBehaviour
{
    public int weaponNumber;
    public int armorNumber;
    public int cost;
    public Text currencyText;
    public GameObject inventoryObj;
    public AudioSource audioPlayer;
    void Start()
    {
        currencyText.text = InventoryItems.gold.ToString();
        audioPlayer = inventoryObj.GetComponent<AudioSource>();
    }

    public void BuyWeaponButton()
    {
        if (InventoryItems.gold >= cost)
        {
            InventoryItems.gold -= cost;
            inventoryObj.GetComponent<InventoryItems>().weapons[weaponNumber] = true;
            audioPlayer.clip = inventoryObj.GetComponent<InventoryItems>().buySound;
            audioPlayer.Play();
            currencyText.text = InventoryItems.gold.ToString();
        }
    }

    public void BuyArmor()
    {
        if (InventoryItems.gold >= cost)
        {
            SaveScript.armor = armorNumber;
            SaveScript.changeArmor = true;
            InventoryItems.gold -= cost;
            audioPlayer.clip = inventoryObj.GetComponent<InventoryItems>().buySound;
            audioPlayer.Play();
            currencyText.text = InventoryItems.gold.ToString();
        }
    }
}
