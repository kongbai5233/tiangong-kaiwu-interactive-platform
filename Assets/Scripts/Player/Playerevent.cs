using System.Collections;
using System.Collections.Generic;
using NodeCanvas.Tasks.Actions;
using UnityEngine;

public class Playerevent : MonoBehaviour
{
    [SerializeField]
    private float rayLength = 3f;


    private TipManager Tipmanager;


    private Player player;
    private PlayerInput playerInput;
    private int isAiTalk;
    // Start is called before the first frame update
    private void Start()
    {
        player = GetComponent<Player>();
        Tipmanager = GameObject.Find("TipUI").GetComponentInChildren<TipManager>();
        playerInput=GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isAiTalk==1) return;
        Camera mainCamera = Camera.main;
        Vector3 rayOrigin = mainCamera.transform.position;
        Vector3 rayDirection = mainCamera.transform.forward;


        Ray ray = new Ray(rayOrigin, rayDirection);
        
        TalkTOGuard(ray);

        GetToken(ray);
        //print("eventlicence:  " + player.licence);

    }

    void GetToken(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayLength))
        {
   
            if (hit.collider.gameObject.name == "license")
            {
                Tipmanager.rightTipActive();
                if (Input.GetKey(KeyCode.F))
                {
                    Player.single.licence = true;
                    Destroy(hit.collider.gameObject);
                    Tipmanager.TopMiddleTipActive("获得道具——进城信物");
                    // 启动协程，5 秒后隐藏提示
                    StartCoroutine(HideTipAfterDelay(5f));
                }

            }
        }
    }
    // 协程：延迟一段时间后隐藏提示
    private IEnumerator HideTipAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待指定的时间
        Tipmanager.TopMiddleTipUnActive(); // 隐藏提示
    }
    void TalkTOGuard(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayLength))
        {
            if (hit.collider.gameObject.name == "menwei")
            {
                Tipmanager.rightTipActive();
                if (Input.GetKey(KeyCode.F))
                {
                    hit.collider.gameObject.GetComponent<EnteringCityDialogue>().Talk();
                }

            }
            if (hit.collider.gameObject.name == "Zhushou")
            {
                Tipmanager.rightTipActive();
                if (Input.GetKey(KeyCode.F))
                {
                    
                    Tipmanager.rightTipUnActive();
                    hit.collider.gameObject.GetComponent<Zhushou>().OpenAI();
                    
                }

            }
        }
        else
        {
            Tipmanager.rightTipUnActive();
        }
        if (playerInput.GetIsTalk())
        {
            Tipmanager.rightTipUnActive();
        }
    }

   
}
