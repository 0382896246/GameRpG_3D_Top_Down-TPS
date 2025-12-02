using System.Collections;
using UnityEngine;

public class MiniMapScript : MonoBehaviour
{
    [SerializeField] private GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FindPlayer());
    }

    private void LateUpdate()
    {
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            pos.y = transform.position.y;// di chuyển theo người chơi do đang xoay 90 độ
            transform.position = pos;
        }
    }
    IEnumerator FindPlayer()
    {
        yield return new WaitForSeconds(1f);
        player = GameObject.FindGameObjectWithTag("Player");
    }
}
