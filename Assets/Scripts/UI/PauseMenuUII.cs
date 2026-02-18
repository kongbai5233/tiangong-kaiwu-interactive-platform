using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUII : MonoBehaviour
{

    [SerializeField]
   private Button returnGame;

    [SerializeField]
    private Button exitGame;

    [SerializeField]
    private Button AIHelp;


    [SerializeField]
    private Zhushou zhushou;

    [SerializeField]
    private GameObject[] gameObjects;

    [SerializeField]
    private PlayerInput playerInput;
    private bool isPaused = false;

    // Start is called before the first frame update
    void Start()
    {
        returnGame.onClick.AddListener(() => {

            ResumeGame();
        });

        AIHelp.onClick.AddListener(() => {
            ResumeGame();
            zhushou.OpenAI();
        });

        exitGame.onClick.AddListener(() => {

            QuitGame();
        });
     
    }
    public void QuitGame()
    {
        Application.Quit(); // 在构建的游戏版本中退出游戏
    }

    public void ResumeGame()
    {
        
        foreach (GameObject gj in gameObjects) gj.SetActive(false);
        Time.timeScale = 1f; 
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PauseGame()
    {
        this.gameObject.SetActive(true);
        foreach (GameObject gj in gameObjects) gj.SetActive(true);
        Time.timeScale = 0f; // 将时间缩放设置为0，暂停游戏
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true; 
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)&& !playerInput.GetIsTalk())
        {
           TogglePause();
        }
    }

}
