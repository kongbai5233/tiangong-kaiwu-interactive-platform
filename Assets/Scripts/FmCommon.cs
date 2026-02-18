using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;
using SimpleJSON;

public class FmCommon : MonoBehaviour
{
	public static FmCommon Inst;

	[SerializeField] RectTransform m_pnHiddenLoading;       // 隐蔽的加载界面
	[SerializeField] RectTransform m_pnConfirm;             // 确认对话框
	[SerializeField] RectTransform m_pnTipsPanel;           // 提示信息框

	[SerializeField] RectTransform m_pnLogTipsPanel;        // 日志提示信息框
	[SerializeField] TMP_Text m_texLogTips;                 // 日志提示
	[SerializeField] Image m_pnLogTipsBG;                   // 日志提示背景

	[SerializeField] RectTransform m_rctKaoPingSel;                                 // 考评选择
	[SerializeField] TMP_Text m_lbTiMu;                                             // 考评题目文本
	[SerializeField] List<SingleToggle> m_stgXuanXiangLst;                          // 选项列表
	[SerializeField] Button m_btnTrueSel;                                           // 提交答案
	[SerializeField] Button m_btnNext;                                              // 下一题
	[SerializeField] Button m_btnKaoPingClose;                                      // 退出考评选择

    [SerializeField] TMP_Text m_lbQuestionExplain;                                  // 新增：题目解析文本 <--- 添加这个变量
    [SerializeField] RectTransform m_pnQuestionExplain;                             // 新增：解析面板 <--- 添加这个变量

    [SerializeField] RectTransform m_rctRiGuiPN;            // 日晷介绍界面
	[SerializeField] SingleToggle[] m_stgRiGuiHightLen;
	[SerializeField] RectTransform m_rctRiGuiExplaInfoBg;
	[SerializeField] TMP_Text m_lbRiGuiExplaInfo;
	[SerializeField] Button m_btnRiGuiPNClose;


	private JSONNode KaoPingJS;                                                             // 考评js数据
    public int n_KaoPingIdx;                                                               // 考评题目索引
    public int RightNum;
	private Color[] OptionColor = new[] { Color.white, Color.blue, Color.green, Color.red };

	public Transform tm_SelMod;
	private string[] m_strRiGuiExplaInfoLen = new string[]
	{
		"子时（23:00—1:00）：夜半，又名子夜、中夜。",
		"丑时（1:00—3:00）：鸡鸣，又名荒鸡。",
		"寅时（3:00—5:00）：平旦，又称黎明、早晨。",
		"卯时（5:00—7:00）：日出，又名日始、破晓。",
		"辰时（7:00—9:00）：食时，又名早食。",
		"巳时（9:00—11:00）：隅中，又名日禺。",
		"午时（11:00—13:00）：日中，又名日正。",
		"未时（13:00—15:00）：日昳，又名日跌。",
		"申时（15:00—17:00）：哺时，又名日铺。",
		"酉时（17:00—19:00）：日入，又名日落。",
		"戌时（19:00—21:00）：黄昏，又名日夕。",
		"亥时（21:00—23:00）：人定，又名定昏。"
	};

	private void Awake()
	{
		Inst = this;

		m_texLogTips.color = new Color(1, 1, 1, 0);
		m_pnLogTipsBG.color = new Color(1, 1, 1, 0);
		RightNum = 0;

	}



    private void OnDestroy()
    {
		Inst = null;
	}

	/*-----------------------------------------------------------------------------------------*/

	#region 公用方法
	// 隐藏UI下的所有面板
	public void HideAllPanel()
	{
		ShowHiddenLoading(false);
		ShowConfirm(false);
		ShowTipsPanel(false);
	}
	#endregion

	#region 加载界面


	// 隐藏/显示隐蔽的加载界面
	public void ShowHiddenLoading(bool e)
	{
		m_pnHiddenLoading.gameObject.SetActive(e);
	}

	// 显示确认对话框
	public void ShowConfirm(bool show, string msg = null, UnityAction fnOK = null, UnityAction fnCancel = null)
	{
		m_pnConfirm.gameObject.SetActive(show);
		var btnOK = m_pnConfirm.Find("bg/btn_Sure").GetComponent<Button>();
		var btnCancel = m_pnConfirm.Find("bg/btn_Cancel").GetComponent<Button>();
		var btnClose = m_pnConfirm.Find("bg/btn_close").GetComponent<Button>();
		if (show)
		{
			m_pnConfirm.Find("bg/lable").GetComponent<TMP_Text>().text = msg;
			btnOK.onClick.RemoveAllListeners();
			btnCancel.onClick.RemoveAllListeners();
			btnClose.onClick.RemoveAllListeners();
			btnOK.onClick.AddListener(fnOK);
			if (fnCancel != null)
			{
				btnCancel.onClick.AddListener(fnCancel);
				btnClose.onClick.AddListener(fnCancel);
			}
			else
			{
				btnCancel.onClick.AddListener(delegate
				{
					ShowConfirm(false);
				});

				btnClose.onClick.AddListener(delegate
				{
					ShowConfirm(false);
				});
			}

		}
		else
		{
			btnOK.onClick.RemoveAllListeners();
			btnCancel.onClick.RemoveAllListeners();
			btnClose.onClick.RemoveAllListeners();
		}
	}

	// 显示提示信息对话框
	public void ShowTipsPanel(bool show, string msg = null, UnityAction fnOK = null)
	{
		m_pnTipsPanel.gameObject.SetActive(show);
		var btnOK = m_pnTipsPanel.Find("Panel/btn_Sure").GetComponent<Button>();
		//var btnClose = m_pnTipsPanel.Find("Panel/btn_Close").GetComponent<Button>();
		if (show)
		{
			m_pnTipsPanel.Find("Panel/Msg").GetComponent<TMP_Text>().text = msg;
			btnOK.onClick.RemoveAllListeners();
			//btnClose.onClick.RemoveAllListeners();
			if (fnOK == null)
			{
				fnOK = delegate
				{
					ShowTipsPanel(false);
				};
			}
			btnOK.onClick.AddListener(fnOK);
			//btnClose.onClick.AddListener(fnOK);
		}
		else
		{
			btnOK.onClick.RemoveAllListeners();
			//btnClose.onClick.RemoveAllListeners();
		}
	}

	// 显示日志提示信息对话框
	public void ShowLogTipsPanel(string msg = "提交成功", float dur = 1.5f)
	{
		StartCoroutine(ShowLogWait(dur, msg));
	}

	IEnumerator ShowLogWait(float dur, string msg = null)
	{
		m_texLogTips.text = "";
		m_pnLogTipsPanel.gameObject.SetActive(true);
		m_texLogTips.text = msg;
		m_texLogTips.DOColor(Color.white, 1f);

		m_pnLogTipsBG.DOColor(new Color(1, 1, 1, 1), 1f);

		yield return dur;
		m_pnLogTipsPanel.gameObject.SetActive(false);

		m_texLogTips.DOColor(new Color(1, 1, 1, 0), 1f);
		m_pnLogTipsBG.DOColor(new Color(1, 1, 1, 0), 1f);

	}
	#endregion

	#region 考评
	//填充考评信息
	public void FileKaoPingInfo(JSONNode js)
	{
		KaoPingJS = js;
		m_rctKaoPingSel.DOScaleX(1, 0.5f);
		InitKaoPingInfo();
		m_lbTiMu.text = KaoPingJS[n_KaoPingIdx]["QuestionName"].AsString;
		for (int i = 0; i < 4; i++)
		{
			TMP_Text lb = m_stgXuanXiangLst[i].transform.Find("lb_text").GetComponent<TMP_Text>();
			lb.text = KaoPingJS[n_KaoPingIdx]["Option"][i].AsString;
		}
	}

	//初始化考评信息	
	private void InitKaoPingInfo()
	{
		m_lbTiMu.text = "";
     
        m_lbQuestionExplain.text = ""; // 新增：清空解析文本
        m_pnQuestionExplain.gameObject.SetActive(false); // 新增：隐藏解析面板
        for (int i = 0; i < 4; i++)
		{
			m_stgXuanXiangLst[i].enabled = true;
			TMP_Text lb = m_stgXuanXiangLst[i].transform.Find("lb_text").GetComponent<TMP_Text>();
			lb.text = "";
			lb.color = OptionColor[0];
			m_stgXuanXiangLst[i].IsOn = false;
			RectTransform rct = m_stgXuanXiangLst[i].gOn.transform as RectTransform;
			rct.GetChild(0).gameObject.SetActive(true);
			rct.GetChild(1).gameObject.SetActive(false);
			rct.GetChild(2).gameObject.SetActive(false);
		}
		m_btnNext.interactable = false;
	}

	//考评提交答案
	public void OnClick_KaoPingTrueSel()
	{
		bool IsSel = false;
		for (int i = 0; i < 4; i++)
		{
			if (m_stgXuanXiangLst[i].IsOn)
			{
				IsSel = true;
				break;
			}
		}
		if (!IsSel)
		{
			ShowTipsPanel(true, "请选择选项后提交答案");
			return;
		}
		int RightAnswer = KaoPingJS[n_KaoPingIdx]["QuestionAnswer"].AsInt - 1;
		for (int i = 0; i < 4; i++)
		{
			m_stgXuanXiangLst[i].enabled = false;
			TMP_Text lb = m_stgXuanXiangLst[i].transform.Find("lb_text").GetComponent<TMP_Text>();
			if (i != RightAnswer)
			{
				if (m_stgXuanXiangLst[i].IsOn)
					lb.color = OptionColor[3];
			}
			else
			{
				if(m_stgXuanXiangLst[i].IsOn)
                {
					lb.color = OptionColor[2];
					RightNum++;
				}
			}
		}
        // 新增：显示题目解析 =====================================
        m_lbQuestionExplain.text = KaoPingJS[n_KaoPingIdx]["QuestionExplain"].AsString;
        m_pnQuestionExplain.gameObject.SetActive(true);
        // ======================================================


        if (n_KaoPingIdx != KaoPingJS.Count - 1)
			m_btnNext.interactable = true;
		else
		{
            // 答题结束时隐藏解析面板
            StartCoroutine(DelayedCloseKaoPingPanel());
            
		}
	}
    // 新增：延迟关闭考评面板协程
    private IEnumerator DelayedCloseKaoPingPanel()
    {
        // 等待2秒让用户查看解析
        yield return new WaitForSeconds(2f);

        m_pnQuestionExplain.gameObject.SetActive(false);

        m_rctKaoPingSel.DOScaleX(0, 0.5f);
        if (RightNum == 3)
        {
            UnityAction fnOK = () =>
            {
                tm_SelMod.GetComponent<ColliCtrl>().IsActive = true;
                tm_SelMod.GetComponent<ColliCtrl>().SetState(false);
                ShowTipsPanel(false);
            };
            ShowTipsPanel(true, "答题结束，已解锁当前机械!", fnOK);
        }
        else
        {
            UnityAction fnOK = () =>
            {
                ShowConfirm(false);
                FileKaoPingInfo(KaoPingJS);
            };
            UnityAction fnCancel = () =>
            {
                ShowConfirm(false);
                tm_SelMod.GetComponent<ColliCtrl>().SetState(false);
            };
            ShowConfirm(true, "答题结束，是否重新答题尝试解锁？", fnOK, fnCancel);
        }
        n_KaoPingIdx = 0;
        RightNum = 0;
    }
    //下一题
    public void OnClick_KaoPingNext()
	{
		n_KaoPingIdx++;
		FileKaoPingInfo(KaoPingJS);
	}

	//退出考评
	public void OnClick_KaoPingClose()
	{
		m_rctKaoPingSel.DOScaleX(0, 0.5f);
	}

	#region OnVC
	//选择考评选项
	public void OnVC_SelXuanXiang(SingleToggle stg)
	{
		bool e = stg.IsOn;
		TMP_Text lb = stg.transform.Find("lb_text").GetComponent<TMP_Text>();
		if (e)
			lb.color = OptionColor[1];
		else
			lb.color = OptionColor[0];
	}
	#endregion
	#endregion

	public void ShowRiGuiPN(bool e)
	{
		m_rctRiGuiPN.gameObject.SetActive(e);
		if (e)
        {
			m_rctRiGuiExplaInfoBg.gameObject.SetActive(false);
			SingleToggleGroup stgG = m_rctRiGuiPN.GetComponent<SingleToggleGroup>();
			stgG.IsAllowEmpty = true;
			for (int i = 0; i < m_stgRiGuiHightLen.Length; i++)
            {
				m_stgRiGuiHightLen[i].Set_IsOn_TriggerOff(false);
            }
		}
        else
			tm_SelMod.GetComponent<ColliCtrl>().SetState(false);
	}

	public void OnVC_ShowRiGuiExplaInfo(SingleToggle stg)
	{
		bool e = stg.IsOn;
		SingleToggleGroup stgG = m_rctRiGuiPN.GetComponent<SingleToggleGroup>();
		if(e)
        {
			int idx = stg.transform.GetSiblingIndex();
			if (stgG.IsAllowEmpty)
				stgG.IsAllowEmpty = false;
			if (!m_rctRiGuiExplaInfoBg.gameObject.activeSelf)
				m_rctRiGuiExplaInfoBg.gameObject.SetActive(true);
			m_lbRiGuiExplaInfo.text = m_strRiGuiExplaInfoLen[idx];
		}
	}
}
