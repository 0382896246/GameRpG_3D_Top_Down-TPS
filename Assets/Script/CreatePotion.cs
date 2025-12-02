using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CreatePotion : MonoBehaviour
{
    public int[] values;
    [HideInInspector]
    public int excpectedValue;
    [HideInInspector]
    public int value;
    public Image[] emptySlots;
    public Sprite[] icon;
    public Sprite emptyIcon;

    [HideInInspector]
    public int itemID = 0;
    private int max;
    [HideInInspector]
    public int thisValue;

    private int maxTwo;

    public GameObject inventoryObject;
    private AudioSource audioPlayer;
    void Start()
    {
        excpectedValue = values[0];  
        max=emptySlots.Length;
        maxTwo=emptySlots.Length;
        audioPlayer = inventoryObject.GetComponent<AudioSource>();
        Create();
    }

    public void Create()
    {
        if (excpectedValue == value)
        {
            for (int i = 0; i < max; i++)
            {
                if (emptySlots[i].sprite == emptyIcon)
                {
                    max= i;
                    emptySlots[i].sprite= icon[itemID];

                    // hiện thông báo
                    emptySlots[i].transform.gameObject.GetComponent<HintMess>().objectType=itemID+20;
                    audioPlayer.clip = inventoryObject.GetComponent<InventoryItems>().createPotionSound;
                    audioPlayer.Play();
                    value = 0;
                    thisValue = 0;
                }
            }
            max= emptySlots.Length;
        }
    }

    public void Remove(int index)
    {
          for (int i = 0; i < maxTwo; i++)
        {
            if (emptySlots[i].sprite == icon[index])
            {
                maxTwo = i;
                emptySlots[i].sprite = emptyIcon;
                emptySlots[i].transform.gameObject.GetComponent<HintMess>().objectType = 0;
            }
        }
          maxTwo = emptySlots.Length;
    }

    public void UpdateValue()
    {
        value += thisValue;
        excpectedValue = values[itemID];

    }

}
