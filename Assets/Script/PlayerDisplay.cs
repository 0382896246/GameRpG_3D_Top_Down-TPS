using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDisplay : MonoBehaviour
{
    [SerializeField] private GameObject[] playersDisplay;
    void Start()
    {
        for (int i = 0; i < playersDisplay.Length; i++)
        {
            playersDisplay[i].SetActive(false);
        }
        playersDisplay[SaveScript.pchar].SetActive(true);
    }

    public void ChangeDisplayArmor()
    {
        playersDisplay[SaveScript.pchar].GetComponent<DisplayArmor>().UpdataArmor();
    }

}
