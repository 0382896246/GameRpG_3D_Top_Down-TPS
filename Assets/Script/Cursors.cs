using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cursors : MonoBehaviour
{
    public GameObject cursorObject;
    public Sprite cursorBasic;
    public Sprite cursorHand;
    public Image cursorImage;
    void Start()
    {
        Cursor.visible=false;
    }

    // Update is called once per frame
    void Update()
    {
        cursorObject.transform.position= new Vector3(Input.mousePosition.x+10,Input.mousePosition.y-30,0);

        if (Input.GetMouseButton(1))
        {
          cursorImage.sprite = cursorHand;
        }
         if (Input.GetMouseButtonUp(1))
        {
          cursorImage.sprite = cursorBasic;
        }


    }
}
