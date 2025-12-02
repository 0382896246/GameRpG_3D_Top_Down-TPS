using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveZone : MonoBehaviour
{ 
    public GameObject saveScreen;
    public GameObject saveText;
    public static Vector3 playerPos;
    public static Quaternion playerRota;
    private bool savePause=false;
    void Start()
    {
        saveScreen.SetActive(false);
        saveText.SetActive(false);  
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !savePause)
        {
            saveScreen.SetActive(true);
            Time.timeScale = 0;
            savePause = true;
            playerPos=other.gameObject.transform.position;
            playerRota=other.gameObject.transform.rotation;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && savePause)
        {
            savePause = false;

        }
    }

    public void ChooseYes()
    {
        SaveScript.saving = true;
        saveText.SetActive(true);
        Time.timeScale = 1;
        SaveScript.savePosition= playerPos;
        SaveScript.saveRotation = playerRota;
        StartCoroutine(Continue());
    }

    public void ChooseNo()
    {
        Time.timeScale = 1;
        saveScreen.SetActive(false);
    }

    IEnumerator Continue()
    {
        yield return new WaitForSeconds(1);
 
        saveScreen.SetActive(false);
        saveText.SetActive(false);
    }
}
