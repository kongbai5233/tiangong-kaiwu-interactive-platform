using UnityEngine;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
    [Header("组件绑定")]
    public Slider volumeSlider;           // 音量滑动条

    private AudioSource playerAudioSource; // 玩家预制体上的AudioSource
    private GameObject playerInstance;     // 存储创建的Player实例
    private AudioListener audioListener;
    void Start()
    {
        // 绑定UI事件
        volumeSlider.onValueChanged.AddListener(SetVolume);


        // 初始化为默认值
        volumeSlider.value = 0.7f;

        // 尝试获取已存在的Player
        FindPlayer();
    }

    //private void Update()
    //{
        
    //    AudioSource[] allSources = FindObjectsOfType<AudioSource>();
    //    Debug.Log($"场景中共有 {allSources.Length} 个AudioSource");
    //    foreach (AudioSource source in allSources)
    //    {
    //        Debug.Log($"- {source.gameObject.name} 音量: {source.volume}");
    //    }
    //    // 在InitializeAudioSource方法中添加
    //    AudioListener listener = FindObjectOfType<AudioListener>();
    //    if (listener != null)
    //    {
    //        Debug.Log($"找到AudioListener: {listener.gameObject.name}");
    //    }
    //    else
    //    {
    //        Debug.LogError("未找到AudioListener!");
    //    }
    //}

    // 提供给外部调用的方法，用于设置Player实例
    public void SetPlayerInstance(GameObject player)
    {
        playerInstance = player;
        InitializeAudioSource();
    }

    // 尝试查找场景中的Player
    private void FindPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerInstance = player;
            InitializeAudioSource();
        }
        else
        {
            Debug.Log("未找到玩家实例，将在实例化后设置");
        }
    }

    // 初始化音频源
    private void InitializeAudioSource()
    {
        if (playerInstance == null) return;

        // 在玩家预制体中查找Camera
        Camera playerCamera = playerInstance.GetComponentInChildren<Camera>();

        if (playerCamera != null)
        {
            // 获取Camera上的AudioSource组件
            playerAudioSource = playerCamera.GetComponent<AudioSource>();
           

            // 应用UI设置到音频源
            playerAudioSource.volume = volumeSlider.value;
  
        }
        else
        {
            Debug.LogError("在玩家预制体上未找到摄像机");
        }
    }

    // 设置音量
    public void SetVolume(float volume)
    {
        if (playerAudioSource != null)
        {
            playerAudioSource.volume = volume;
            Debug.LogError("设置成功");
           
        }
        else {
            FindPlayer();
            Debug.LogError("设置失败"); 
        }
    }
    

}