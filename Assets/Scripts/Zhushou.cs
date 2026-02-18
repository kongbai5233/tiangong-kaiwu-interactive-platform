using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zhushou : MonoBehaviour
{

    private GameObject playerCamera;
    [SerializeField]
    private GameObject NowEnv;

    // Start is called before the first frame update
   
    private void FindPlayerCamera()
    {
        // 查找所有带有Player标签的游戏对象
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        if (players.Length == 0)
        {
            Debug.LogWarning("未找到带有'Player'标签的对象");
            return;
        }

        // 遍历所有玩家对象，查找相机
        foreach (GameObject player in players)
        {
            // 在玩家对象及其子对象中查找相机
            Camera cameraComponent = player.GetComponentInChildren<Camera>();

            if (cameraComponent != null)
            {
                playerCamera = cameraComponent.gameObject;
                Debug.Log($"找到玩家相机: {playerCamera.name}");
                return;
            }
        }

        Debug.LogWarning("在玩家对象中未找到相机组件");
    }

    public void OpenAI()
    {
        FindPlayerCamera();
        playerCamera.SetActive(false);
        NowEnv.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
  
}
