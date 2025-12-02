using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Choose : MonoBehaviour
{
    [SerializeField] private GameObject[] characters;
    private int q;
    public Text playerName;
    void Start()
    {
        
    }

    // Update is called once per frame
     public void Next()
    {
       if (q < characters.Length-1)
        {
            characters[q].SetActive(false);
            q++;
            characters[q].SetActive(true);
        }

    }

    public void Back()
    {
        if (q > 0)
        {
            characters[q].SetActive(false);
            q--;
            characters[q].SetActive(true);
        }
    }

    public void Accept()
    {
        SaveScript.pchar = q;
        SaveScript.pname= playerName.text;
        SceneManager.LoadScene(2);
    }

}
