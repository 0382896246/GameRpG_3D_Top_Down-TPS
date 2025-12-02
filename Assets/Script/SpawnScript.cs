using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{

    public GameObject[] enemies;
    public Transform[] spawnPoints;
    public GameObject myCamera;
    private bool canSpawn = true;
    public bool reSpawn = true;

    // Update is called once per frame
    void Update()
    {
        // khi diệt hết quái thì sinh ra quái mới người chơi đánh quái theo từng đợt
        if (SaveScript.enemiesOnScreen <=0)
        {
            if (!canSpawn)
            {
                // nếu đã đi qua đánh quái ở khu vực đó r thì khi đi lại ko sinh lại quái nữa 
                if (reSpawn)
                {
                    canSpawn = true;
                }
                myCamera.GetComponent<AudioManager>().musicState = 1;
                myCamera.GetComponent<AudioManager>().canPlay = true;
            }

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canSpawn)
            {
                canSpawn = false;
                for (int i = 0; i < enemies.Length; i++)
                {
                    Instantiate(enemies[i], spawnPoints[i].position, Quaternion.identity);
                    SaveScript.enemiesOnScreen++;
                    myCamera.GetComponent<AudioManager>().musicState = 3;
                    myCamera.GetComponent<AudioManager>().canPlay = true;
                }
            }
        }
    }
}
