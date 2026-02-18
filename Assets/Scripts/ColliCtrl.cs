using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;
using UnityEngine.Events;
using UnityEngine.UI;
using UltimateFracturing;

public class ColliCtrl : MonoBehaviour
{
    [SerializeField] Player User;

    public bool IsActive;
    private Animator Anim;
    private RectTransform rct_Menu;

    [SerializeField]
    private GameObject ball1;
    [SerializeField]
    private GameObject ball2;

    private JSONNode js_Question;
    // Start is called before the first frame update
    void Start()
    {
        IsActive = false;
        Anim = transform.GetComponent<Animator>();
        JSONNode js = UIManager.Inst.js_Question;
        for (int i = 0; i < js.Count; i++)
        {
            if (js[i]["name"].AsString == transform.name)
            {
                js_Question = js[i]["Question"];
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(rct_Menu != null  && IsActive)
        {
            rct_Menu.anchoredPosition = Camera.main.WorldToViewportPoint(transform.position);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        SetState(true);
        if (!IsActive)
        {
            ActiveState();
        }
        else
        {
            if(transform.name != "日晷")
            {
                rct_Menu = UIManager.Inst.ModMenu as RectTransform;
                rct_Menu.gameObject.SetActive(true);
                Button m_btnPlay = rct_Menu.Find("btn_Play").GetComponent<Button>();
                Button m_btnStop = rct_Menu.Find("btn_Stop").GetComponent<Button>();
                switch (transform.name)
                {
                    case "投石车":
                        ball1.GetComponent<Rigidbody>().isKinematic = false;
                        m_btnPlay.transform.Find("_lb_TouShi").gameObject.SetActive(true);
                        m_btnStop.transform.Find("_lb_Close").gameObject.SetActive(true);
                        break;
                    case "攻城车":
                        ball2.GetComponent<Rigidbody>().isKinematic = false;
                        m_btnPlay.transform.Find("_lb_GongCheng").gameObject.SetActive(true);
                        m_btnStop.transform.Find("_lb_Close").gameObject.SetActive(true);
                        break;
                    default:
                        m_btnPlay.transform.Find("_lb_Play").gameObject.SetActive(true);
                        m_btnStop.transform.Find("_lb_Stop").gameObject.SetActive(true);
                        break;
                }
                m_btnPlay.onClick.AddListener(OnClick_Play);
                m_btnStop.onClick.AddListener(OnClick_Stop);
            }
            else
            {
                FmCommon.Inst.tm_SelMod = transform;
                FmCommon.Inst.ShowRiGuiPN(true);
            }
        }
    }

    public void SetState(bool e)
    {
        if(Player.single != null && User == null)
                User = UIManager.Inst.startMenu.User.GetComponent<Player>();
        User.GetComponent<PlayerController>().enabled = !e;
        Cursor.visible = e;
        Cursor.lockState = e ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void ActiveState()
    {
        UnityAction fnOK = () =>
        {
            FmCommon.Inst.ShowConfirm(false);
            FmCommon.Inst.tm_SelMod = transform;
            FmCommon.Inst.n_KaoPingIdx = 0;
            FmCommon.Inst.FileKaoPingInfo(js_Question);
        };
        UnityAction fnCancel = () =>
        {
            FmCommon.Inst.ShowConfirm(false);
            SetState(false);
        };
        FmCommon.Inst.ShowConfirm(true, "是否开始答题解锁机械？", fnOK, fnCancel);
    }
    private void OnClick_Play()
    {
        SetState(false);
        Anim.SetBool("IsAnim", true);
        rct_Menu.gameObject.SetActive(false);
        Button m_btnPlay = rct_Menu.Find("btn_Play").GetComponent<Button>();
        Button m_btnStop = rct_Menu.Find("btn_Stop").GetComponent<Button>();
        m_btnPlay.onClick.AddListener(OnClick_Play);
        m_btnStop.onClick.AddListener(OnClick_Stop);
        m_btnPlay.transform.Find("_lb_TouShi").gameObject.SetActive(false);
        m_btnPlay.transform.Find("_lb_GongCheng").gameObject.SetActive(false);
        m_btnPlay.transform.Find("_lb_Play").gameObject.SetActive(false);
        m_btnStop.transform.Find("_lb_Close").gameObject.SetActive(false);
        m_btnStop.transform.Find("_lb_Stop").gameObject.SetActive(false);
        UnityAction fn = () =>
        {
            Anim.SetBool("IsAnim", false);
        };
        switch (transform.name)
        {
            case "投石车": StartCoroutine(__GetAnimState(fn)); break;
            case "攻城车": StartCoroutine(__GetAnimState(fn)); break;
            default: break;
        }
    }

    private void OnClick_Stop()
    {
        SetState(false);
        Anim.SetBool("IsAnim", false);
        rct_Menu.gameObject.SetActive(false);
        Button m_btnPlay = rct_Menu.Find("btn_Play").GetComponent<Button>();
        Button m_btnStop = rct_Menu.Find("btn_Stop").GetComponent<Button>();
        m_btnPlay.onClick.AddListener(OnClick_Play);
        m_btnStop.onClick.AddListener(OnClick_Stop);
        m_btnPlay.transform.Find("_lb_TouShi").gameObject.SetActive(false);
        m_btnPlay.transform.Find("_lb_GongCheng").gameObject.SetActive(false);
        m_btnPlay.transform.Find("_lb_Play").gameObject.SetActive(false);
        m_btnStop.transform.Find("_lb_Close").gameObject.SetActive(false);
        m_btnStop.transform.Find("_lb_Stop").gameObject.SetActive(false);
    }

    IEnumerator __GetAnimState(UnityAction fn = null)
    {
        yield return new WaitForSeconds(0.5f);
        float AnimLength = Anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(AnimLength - 0.5f);
        fn?.Invoke();
    }
}
