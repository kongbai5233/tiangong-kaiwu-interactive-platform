using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartMeun : MonoBehaviour
{
    [SerializeField]
    private Button startGame; // 开始游戏按钮
    [SerializeField]
    private Button explainGame; // 游戏说明按钮
    [SerializeField]
    private Button quitGame; // 退出游戏按钮
    [SerializeField]
    private GameObject EnvCamera;
    [SerializeField]
    private GameObject player;
    
    
    [SerializeField]
    private GameObject explain;

    public GameObject User;

    void Start()
    {
        
        // 开始游戏按钮的点击事件
        startGame.onClick.AddListener(() => {
            closeButton();
            StartCoroutine(NewPlayer(0.5f)); // 延迟0.5秒生成玩家
        });

        // 游戏说明按钮的点击事件
        explainGame.onClick.AddListener(() => {
     
            ShowExplanation();
        });

        // 退出游戏按钮的点击事件
        quitGame.onClick.AddListener(() => {
     
            QuitGame();
        });


    }

    private void ShowExplanation()
    {
        if (explain.activeSelf) // 判断面板是否激活
        {
            explain.SetActive(false); // 如果激活，则关闭
        }
        else
        {
            explain.SetActive(true); // 如果没有激活，则打开
        }
    }

    IEnumerator NewPlayer(float delay)
    {
        yield return new WaitForSeconds(delay);
        User = Instantiate(player, new Vector3(815.65f, 4.38f, 920.58f), Quaternion.Euler(0f, 90f, 0f));
        EnvCamera.SetActive(false);
        this.gameObject.SetActive(false);
        AudioController audioController = FindObjectOfType<AudioController>();
        if (audioController != null)
        {
            audioController.SetPlayerInstance(User);
        }
        else
        {
            Debug.LogError("未找到AudioController脚本");
        }
    }

    private void closeButton()
    {
        Cursor.lockState = CursorLockMode.Locked;
        StartCoroutine(NewPlayer(0.5f)); // 延迟1秒生成
    }

    private void QuitGame()
    {
        Application.Quit(); // 在构建的游戏版本中退出游戏
    }
}
