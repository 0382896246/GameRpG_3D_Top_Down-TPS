using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PotionItem : MonoBehaviour
{
    public GameObject theCanvas;
    public int objID;
    [HideInInspector]
    public Image thisImage;
    [HideInInspector]
    public Color32 startColor = new Color32(255,255,255,160);
    [HideInInspector]
    public Color32 endColor = new Color32(255, 255, 255, 255);

    public GameObject inventory;
    private bool check = true;

    
    void Start()
    {
        thisImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        // nếu có item đó trong kho thì sáng lên
        if (theCanvas.GetComponent<CreatePotion>().thisValue == objID)
        {
            thisImage.color =endColor;
            if (check)
            {
                check = false;
                inventory.GetComponent<InventoryItems>().currentID = objID;
                inventory.GetComponent<InventoryItems>().CheckStatics();
            }
        }

        // khi chuyển qua mỗi set đồ thì set nó về màu ban đầu
        if (theCanvas.GetComponent<CreatePotion>().thisValue == 0)
        {
            check = true;
            thisImage.color = startColor;
        }

    }
}
