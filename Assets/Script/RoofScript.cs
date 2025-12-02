using UnityEngine;

public class RoofScript : MonoBehaviour
{
    [SerializeField] private GameObject roof;
    [SerializeField] private GameObject prop;
    [SerializeField] private GameObject myCamera;
    public bool tavern;
    public bool wizard;
    public bool blacksmith;
    void Start()
    {
        roof.SetActive(true);
        prop.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            //Debug.Log("da vao player");
            roof.SetActive(false);
            prop.SetActive(true);
            if (tavern)
            {
                myCamera.GetComponent<AudioManager>().musicState = 2;
                myCamera.GetComponent<AudioManager>().canPlay = true;

            }

            if (wizard)
            {
                myCamera.GetComponent<AudioManager>().musicState = 4;
                myCamera.GetComponent<AudioManager>().canPlay = true;

            }

            if (blacksmith)
            {
                myCamera.GetComponent<AudioManager>().musicState = 5;
                myCamera.GetComponent<AudioManager>().canPlay = true;

            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            roof.SetActive(true);
            prop.SetActive(false);
            myCamera.GetComponent<AudioManager>().musicState = 1;
            myCamera.GetComponent<AudioManager>().canPlay = true;

        }
    }
}
