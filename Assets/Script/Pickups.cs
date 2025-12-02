using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickups : MonoBehaviour
{
    public int number;
    [SerializeField] private bool blueFlowers;
    [SerializeField] private bool redFlowers;
    [SerializeField] private bool redMushrooms;
    [SerializeField] private bool purpleMushrooms;
    [SerializeField] private bool brownMushrooms;
    [SerializeField] private bool key;
    [SerializeField] private bool coins;
    [SerializeField] private bool isdragon;
    private GameObject invertoryObject;
    private AudioSource audioPlayer;

    private void Start()
    {
        invertoryObject = GameObject.Find("InventoryCanvas");
        audioPlayer=invertoryObject.GetComponent<AudioSource>();
        if (coins)
        {
            Destroy(gameObject, 5);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            audioPlayer.clip = invertoryObject.GetComponent<InventoryItems>().pickUpSound;
            audioPlayer.Play();
            // tránh nhặt lại trùng chiếm quá nhiều slot cho icon này 
            if (redMushrooms)
            {
                if (InventoryItems.redMushrooms == 0)
                {

                    Display();
                }
                InventoryItems.redMushrooms++;
                Destroy(gameObject);
            }
            else if (blueFlowers)
            {
                if (InventoryItems.blueFlowers == 0)
                {

                    Display();
                }
                InventoryItems.blueFlowers++;
                Destroy(gameObject);
            }
            else if (brownMushrooms)
            {
                if (InventoryItems.brownMushrooms == 0)
                {

                    Display();
                }
                InventoryItems.brownMushrooms++;
                Destroy(gameObject);
            }
            else if (purpleMushrooms)
            {
                if (InventoryItems.purpleMushrooms == 0)
                {

                    Display();
                }
                InventoryItems.purpleMushrooms++;
                Destroy(gameObject);
            }
            else if (redFlowers)
            {
                if (InventoryItems.redFlowers == 0)
                {

                    Display();
                }
                InventoryItems.redFlowers++;
                Destroy(gameObject);
            }
            else if (key)
            {
                Display();
                InventoryItems.key = true;
                Destroy(gameObject);
            }
            else if (coins)
            {
               if (isdragon)
                {
                    InventoryItems.gold += 500;
                    Destroy(gameObject);
                }
               else
                {

                    InventoryItems.gold += Random.Range(5, 250);
                    Destroy(gameObject);
                }
            }
            else
            {
                Display();
                Destroy(gameObject);
            
            }

        }
    }

    private void Display()
    {
        InventoryItems.newIcon = number;
        InventoryItems.iconUpdate = true;
    }
}
