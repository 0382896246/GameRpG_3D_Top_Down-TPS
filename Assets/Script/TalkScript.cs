using System.Collections;
using UnityEngine;

public class TalkScript : MonoBehaviour
{
    [SerializeField] private GameObject messageBox;
    public int tarvenIndex;

    public string answer;
    public GameObject question;
    private bool haveRead;
    private GameObject miniMapView;
    private GameObject miniMapCompass;
    private GameObject inventoryObj;
    private void Start()
    {
        inventoryObj = GameObject.Find("InventoryCanvas");
        miniMapView = GameObject.FindGameObjectWithTag("miniMapItem");
        miniMapCompass = GameObject.FindGameObjectWithTag("compass");
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            messageBox.SetActive(true);
            miniMapView.SetActive(false);
            miniMapCompass.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            messageBox.GetComponentInChildren<MessageScript>().shopNu = tarvenIndex;
            for (int i = 0; i < inventoryObj.GetComponent<InventoryItems>().messages.Length; i++)
            {
                if (answer == inventoryObj.GetComponent<InventoryItems>().messages[i].text)
                {
                    haveRead = true;
                }
            }
            if (!haveRead)
            {
                haveRead = false;
                question.GetComponent<MessageScript>().shopMessage = answer;
       
            }
            else if (haveRead)
            {
                question.GetComponent<MessageScript>().shopMessage = "not much going on around here";
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            messageBox.SetActive(false);
            miniMapView.SetActive(true);
            miniMapCompass.SetActive(true);
        }
    }

    
}
