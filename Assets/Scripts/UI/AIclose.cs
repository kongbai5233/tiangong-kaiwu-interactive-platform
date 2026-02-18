using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AIclose : MonoBehaviour
{
    [SerializeField]
    private Button quitAI; // 退出游戏按钮
    [SerializeField]
    private GameObject playerCamera;
    [SerializeField]
    private GameObject NowEnv;
    // Start is called before the first frame update
    void Start()
    {
        // 添加按钮点击事件监听
        quitAI.onClick.AddListener(OnQuitButtonClicked);

        // 尝试自动查找玩家相机（如果未手动分配）
        if (playerCamera == null )
        {
            FindPlayerCamera();
        }
    }

    // 查找玩家相机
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
            Camera cameraComponent = player.GetComponentInChildren<Camera>(true);

            if (cameraComponent != null)
            {
                playerCamera = cameraComponent.gameObject;
                Debug.Log($"找到玩家相机: {playerCamera.name}");
                return;
            }
        }

        Debug.LogWarning("在玩家对象中未找到相机组件");
    }

    // 退出按钮点击事件处理
    private void OnQuitButtonClicked()
    {
       
    
      

        // 激活玩家相机
        if (playerCamera != null)
        {
            Debug.Log($"激活玩家相机: {playerCamera.name}");
            playerCamera.SetActive(true);
        }
        else
        {
            // 尝试再次查找玩家相机
            FindPlayerCamera();

            if (playerCamera != null)
            {
                playerCamera.SetActive(true);
            }
            else
            {
                Debug.LogError("无法找到玩家相机!");
            }
        }

        NowEnv.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }
}
