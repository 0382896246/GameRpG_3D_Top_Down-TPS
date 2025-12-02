using System.Collections;
using UnityEngine;

public class BookCollect : MonoBehaviour
{

    [SerializeField] private GameObject magicUI;
    [SerializeField] private GameObject spellUI;

    public static bool magicCollected;
    public static bool spellCollected;
    public bool magicBook;
    public bool spellBook;

    public GameObject spellMessage;
    public GameObject magicMessage;
    public GameObject inventoryObj;
    public AudioClip openBook;

    void Start()
    {
        if (spellBook)
        {
            spellUI.SetActive(true);
            magicMessage.SetActive(false);
        }

        if (magicUI)
        {
            magicUI.SetActive(true);
            spellMessage.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (magicBook)
            {
                if (!magicCollected)
                {
                    magicUI.SetActive(true);
                    magicCollected = true;
                    StartCoroutine(DisplayMessageUI());
                    //Destroy(gameObject);
                }
            }

            if (spellBook)
            {
                if (!spellCollected)
                {
                    spellUI.SetActive(true);
                    spellCollected = true;
                    //Destroy(gameObject);
                }
            }
        }
    }

    IEnumerator DisplayMessageUI()
    {
        yield return new WaitForSeconds(.5f);
        inventoryObj.GetComponent<AudioSource>().clip = openBook;
        inventoryObj.GetComponent<AudioSource>().Play();
        if (magicBook)
        {
            magicMessage.SetActive(true);
        }
        if (spellBook)
        {
            spellMessage.SetActive(true);
        }
        yield return new WaitForSeconds(2f);
        if (magicBook)
        {
            magicMessage.SetActive(false);
        }
        if (spellBook)
        {
            spellMessage.SetActive(false);
        }
        Destroy(gameObject);
    }
}
