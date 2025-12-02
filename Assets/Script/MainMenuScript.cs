using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public GameObject continueBtn;
    public GameObject loadingScreen;
    public GameObject saveObj;
   
    void Start()
    {
        // Debug.Log(Application.persistentDataPath);
        if (File.Exists(Application.persistentDataPath + "/save.dat"))
        {
            continueBtn.SetActive(true);
        }
        else
        {
            continueBtn.SetActive(false);
        }
        Time.timeScale = 1;

        Cursor.visible = true;
    }

    public void ContinueGame()
    {
        loadingScreen.SetActive(true);
        saveObj.SetActive(true);

        SaveScript.continueData=true;
        StartCoroutine(WaitForLoad());
    }

    public void NewGame()
    {
        SaveScript.playerHealth = 1.0f;
        SaveScript.newGame = true;

        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator WaitForLoad()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(2);
    }
}
