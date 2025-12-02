using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopMove : MonoBehaviour
{
    

    // Update is called once per frame
    void Update()
    {
        if (gameObject.activeSelf)
        {
            //  Time.timeScale = 0;
            PlayerMove.nav.isStopped = true;
        }
    }
}
