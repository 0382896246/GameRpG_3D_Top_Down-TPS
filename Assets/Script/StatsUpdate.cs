using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatsUpdate : MonoBehaviour
{
    public Text nameText;
    public Text currencyText;
    public Text killAmtText;

    public Image strengthBar;
    public Image manaBar;
    public Image staminaBar;

    public GameObject[] weaponButtons;
    public GameObject inventoryObj;
    public bool updatedWeapons = true;
  


    void Start()
    {
        nameText.text = SaveScript.pname;
        
    }

    // Update is called once per frame
    void Update()
    {
        currencyText.text= InventoryItems.gold.ToString();
        killAmtText.text= SaveScript.killAmt.ToString();
        strengthBar.fillAmount= SaveScript.strengthAmt;
        manaBar.fillAmount= SaveScript.manaPowerAmt;
        staminaBar.fillAmount= SaveScript.staminaPowerAmt;

        if (updatedWeapons)
        {
            for (int i = 0; i < weaponButtons.Length; i++)
            {
                if (inventoryObj.GetComponent<InventoryItems>().weapons[i])
                {
                    weaponButtons[i].SetActive(true);
                }
            }
        }

        if (this.isActiveAndEnabled)
        {
            updatedWeapons = false;
        }
    }
}
