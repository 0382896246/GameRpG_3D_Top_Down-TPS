using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayArmor : MonoBehaviour
{

    public GameObject[] armorTorso;
    public GameObject[] armorLeg;

    
    public void UpdataArmor()
    {
        for (int i = 0; i < armorTorso.Length; i++)
        {
            armorTorso[i].SetActive(false);
        }
        armorTorso[SaveScript.armor].SetActive(true);

        for (int i = 0; i < armorLeg.Length; i++)
        {
            armorLeg[i].SetActive(false);
        }
        armorLeg[SaveScript.armor].SetActive(true);
      
    }
}
