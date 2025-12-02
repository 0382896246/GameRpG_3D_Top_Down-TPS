using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeedScript : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObj;
    public Text[] deeds;
    public bool canUpdate;

    private void Update()
    {
        if (canUpdate)
        {
            canUpdate = false;
            for (int i = 0; i < inventoryObj.GetComponent<InventoryItems>().messages.Length; i++)
            {
                if (!inventoryObj.GetComponent<InventoryItems>().messages[i].text.Equals("blank"))
                {
                    deeds[i].text = inventoryObj.GetComponent<InventoryItems>().messages[i].text;
                    deeds[i].color = new Color(255, 255, 255, 255);
                }
            }
        }
    }
}
