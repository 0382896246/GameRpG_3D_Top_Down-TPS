using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbientPlay : MonoBehaviour
{
    private AudioSource audioSource;
    public WaitForSeconds waitTime = new WaitForSeconds(4);
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        StartCoroutine(AnimalSound());
    }

    IEnumerator AnimalSound()
    {
       yield return waitTime;
        audioSource.Play();
       StartCoroutine(AnimalSound());
    }

    
}
