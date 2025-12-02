using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{

    [SerializeField] private GameObject[] characters;
    public Transform spawmpoint;

    //private void Awake()
    //{
    //    if (instance == null)
    //    {
    //        instance = this;
    //        DontDestroyOnLoad(this.gameObject);
    //    }
    //    else
    //    {
    //        Destroy(this.gameObject);
    //    }
    //}
    private void Start()
    {

        if (SaveScript.newGame)
        {

            Instantiate(characters[SaveScript.pchar], spawmpoint.position, spawmpoint.rotation);
            PlayerMove.canMove = true;
            SaveScript.newGame=false;
        }
        else if (SaveScript.continueData)
        {
            //Debug.Log("2");
            if (SaveScript.savePosition == null)
            {
                Debug.Log("có null");
            }
            Instantiate(characters[SaveScript.pchar], SaveScript.savePosition,SaveScript.saveRotation);
            PlayerMove.canMove = true;
            SaveScript.continueData = false;
        }
        //Instantiate(characters[SaveScript.pchar], SaveScript.savePosition, SaveScript.saveRotation);
        //PlayerMove.canMove = true;
        //SaveScript.continueData = false;
    }
}
