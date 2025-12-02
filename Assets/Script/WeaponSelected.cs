using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSelected : MonoBehaviour
{
    public int weaponNumber;
    public AudioSource soundPlayer;
    public AudioClip selection;

    public void ChooseWeapon()
    {
        SaveScript.weaponChoice = weaponNumber;
        SaveScript.weaponChange = true;
        SaveScript.carryingWeapon = true; 
        soundPlayer.clip = selection;
        soundPlayer.Play();
    }
}
