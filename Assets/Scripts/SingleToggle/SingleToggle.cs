using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

public class SingleToggle : MonoBehaviour,
    IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public const int NormalOff = 0;
    public const int HLightedOff = 1;
    public const int PressedOff = 2;
    public const int DisabledOff = 3;
    public const int NormalOn = 4;
    public const int HLightedOn = 5;
    public const int PressedOn = 6;
    public const int DisabledOn = 7;

    public enum EmActType
    {
        None,
        Color,
        Sprite,
        Animation,
    }

    public bool Interactable = true;
    public SingleToggleGroup m_mcGroup;
    public Graphic gOff;
    public Graphic gOn;
    [SerializeField] EmActType m_theActType = EmActType.Color;

    // Color Mode
    public Color[] m_rrColors;

    // Sprite Mode
    public Sprite[] m_rrSprites;

    // Animation Mode
    public string[] m_rrAnimNames;

    [System.Serializable]
    public class OnValueChanged : UnityEvent<bool> { }
    public OnValueChanged onValueChanged = new OnValueChanged();

    [SerializeField] bool isOn;
    bool m_isEnter;
    int m_nProtect;

    public bool isColorStatic;

    public bool IsOn
    {
        get { return isOn; }
        set
        {
            if (isOn != value)
            {
                if (GroupLogic(value) is false)
                    return;

                Set_IsOn_IgnoreGroup(value);
            }
        }
    }

    public EmActType TheTranType
    {
        get => m_theActType;
#if UNITY_EDITOR
        set
        {
            if (UnityEditor.EditorApplication.isPlaying)
            {
                Debug.LogError("此属性只可以在编辑模式更改");
                return;
            }
            m_theActType = value;
        }
#endif
    }

    #region Core
    public void Init()
    {
        var tm = new GameObject("gOff").transform;
        tm.SetParent(transform);
        tm.localPosition = Vector3.zero;
        tm.localScale = Vector3.one;
        gOff = tm.gameObject.AddComponent<Image>();

        tm = new GameObject("gOn").transform;
        tm.SetParent(transform);
        tm.localPosition = Vector3.zero;
        tm.localScale = Vector3.one;
        gOn = tm.gameObject.AddComponent<Image>();

        m_theActType = EmActType.Color;
        ResetColor();

        IsOn = true;
    }

    public void ResetColor()
    {
        m_rrColors = new Color[8]
        {
            new Color(1, 1, 1, 1),
            new Color(0.96f, 0.96f, 0.96f, 1),
            new Color(0.78f, 0.78f, 0.78f, 1),
            new Color(0.78f, 0.78f, 0.78f, 0.5f),
            new Color(1, 1, 1, 1),
            new Color(0.96f, 0.96f, 0.96f, 1),
            new Color(0.78f, 0.78f, 0.78f, 1),
            new Color(0.78f, 0.78f, 0.78f, 0.5f)
        };
    }

    private void OnDisable()
    {
        m_isEnter = false;
        if (isColorStatic == false)
        {
            switch (m_theActType)
            {
                case EmActType.Color: SetColor(NormalOff, NormalOn); break;
                case EmActType.Sprite: SetSprite(NormalOff, NormalOn); break;
                case EmActType.Animation: SetAnim(NormalOff, NormalOn); break;
            }
        }
    }
    #endregion Core

    #region Public
    /// <summary>
    /// 可交互性设置
    /// </summary>
    /// <param name="flag">是否可交互</param>
    public void Set_Interactable(bool flag)
    {
        Interactable = flag;
        if (!flag)
        {
            switch (m_theActType)
            {
                case EmActType.Color: SetColor(DisabledOff, DisabledOn); break;
                case EmActType.Sprite: SetSprite(DisabledOff, DisabledOn); break;
                case EmActType.Animation: SetAnim(DisabledOff, DisabledOn); break;
            }
        }
        else
        {
            if (m_isEnter)
            {
                switch (m_theActType)
                {
                    case EmActType.Color: SetColor(HLightedOff, HLightedOn); break;
                    case EmActType.Sprite: SetSprite(HLightedOff, HLightedOn); break;
                    case EmActType.Animation: SetAnim(HLightedOff, HLightedOn); break;
                }
            }
            else
            {
                switch (m_theActType)
                {
                    case EmActType.Color: SetColor(NormalOff, NormalOn); break;
                    case EmActType.Sprite: SetSprite(NormalOff, NormalOn); break;
                    case EmActType.Animation: SetAnim(NormalOff, NormalOn); break;
                }
            }
        }
    }

    /// <summary>
    /// 设置toggle状态，忽略toggle组的约束，会触发事件
    /// </summary>
    /// <param name="flag">新状态</param>
    public void Set_IsOn_IgnoreGroup(bool flag)
    {
        isOn = flag;
        gOn.gameObject.SetActive(isOn);
        gOff.gameObject.SetActive(!isOn);

        if (onValueChanged != null)
        {
            onValueChanged.Invoke(isOn);
        }
    }

    /// <summary>
    /// 设置toggle状态，会受toggle组的约束，不会触发事件
    /// </summary>
    /// <param name="flag">新状态</param>
    public void Set_IsOn_TriggerOff(bool flag)
    {
        if (GroupLogic(flag) is false)
            return;

        isOn = flag;
        gOn.gameObject.SetActive(isOn);
        gOff.gameObject.SetActive(!isOn);
    }

    /// <summary>
    /// 设置toggle状态，不会受任何约束，也不会触发事件
    /// </summary>
    /// <param name="flag">新状态</param>
    public void Set_IsOn_Pure(bool flag)
    {
        isOn = flag;
        gOn.gameObject.SetActive(isOn);
        gOff.gameObject.SetActive(!isOn);
    }

    /// <summary>
    /// 颜色模式下改变正常状态的颜色
    /// </summary>
    /// <param name="off">off的颜色</param>
    /// <param name="on">on的颜色</param>
    public void SetNormalColor(Color off, Color on)
    {
        if (m_theActType == EmActType.Color)
        {
            m_rrColors[NormalOff] = off;
            m_rrColors[NormalOn] = on;
        }
    }

    /// <summary>
    /// sprite模式下改变sprite，normal的sprite不通过这里改变
    /// </summary>
    /// <param name="location">改变的位置（normalOff和normalOn会无效）</param>
    /// <param name="newSp">新的sprite</param>
    public void ChangeSprite(int location, Sprite newSp)
    {
        if (m_theActType == EmActType.Sprite && m_rrSprites != null && m_rrSprites.Length > 0)
        {
            if (location != NormalOff && location != NormalOn)
            {
                var imgOff = gOff as Image;
                var imgOn = gOn as Image;
                if (imgOff.overrideSprite != null && imgOff.overrideSprite == m_rrSprites[location])
                    imgOff.overrideSprite = newSp;
                if (imgOn.overrideSprite != null && imgOn.overrideSprite == m_rrSprites[location])
                    imgOn.overrideSprite = newSp;
                m_rrSprites[location] = newSp;
            }
        }
    }
    #endregion Public

    #region Implement
    void IPointerClickHandler.OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && Interactable)
        {
            IsOn = !isOn;
            m_nProtect = Time.frameCount;
        }
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        m_isEnter = true;
        if (isColorStatic == false && Interactable)
        {
            switch (m_theActType)
            {
                case EmActType.Color: SetColor(HLightedOff, HLightedOn); break;
                case EmActType.Sprite: SetSprite(HLightedOff, HLightedOn); break;
                case EmActType.Animation: SetAnim(HLightedOff, HLightedOn); break;
            }
        }
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        if (m_nProtect == Time.frameCount - 1)
        {
            m_nProtect = -1;
            return;
        }

        m_isEnter = false;
        if (isColorStatic == false && Interactable)
        {
            switch (m_theActType)
            {
                case EmActType.Color: SetColor(NormalOff, NormalOn); break;
                case EmActType.Sprite: SetSprite(NormalOff, NormalOn); break;
                case EmActType.Animation: SetAnim(NormalOff, NormalOn); break;
            }
        }
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (isColorStatic == false && Interactable)
            {
                switch (m_theActType)
                {
                    case EmActType.Color: SetColor(PressedOff, PressedOn); break;
                    case EmActType.Sprite: SetSprite(PressedOff, PressedOn); break;
                    case EmActType.Animation: SetAnim(PressedOff, PressedOn); break;
                }
            }
        }
    }

    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (m_isEnter && isColorStatic == false && Interactable)
            {
                switch (m_theActType)
                {
                    case EmActType.Color: SetColor(HLightedOff, HLightedOn); break;
                    case EmActType.Sprite: SetSprite(HLightedOff, HLightedOn); break;
                    case EmActType.Animation: SetAnim(HLightedOff, HLightedOn); break;
                }
            }
        }
    }
    #endregion Implement

    #region Private
    void SetColor(int off, int on)
    {
        if (gOff != null)
            gOff.color = m_rrColors[off];
        if (gOn != null)
            gOn.color = m_rrColors[on];
    }

    void SetSprite(int off, int on)
    {
        if (gOff != null)
            (gOff as Image).overrideSprite = m_rrSprites[off];
        if (gOn != null)
            (gOn as Image).overrideSprite = m_rrSprites[on];
    }

    void SetAnim(int off, int on)
    {
        if (gOff != null)
        {
            var anim = gOff.GetComponent<Animation>();
            if (anim != null)
                if (string.IsNullOrEmpty(m_rrAnimNames[on]) is false)
                    anim.Play(m_rrAnimNames[off]);
                else
                    anim.Stop();
        }
        if (gOn != null)
        {
            var anim = gOn.GetComponent<Animation>();
            if (anim != null)
                if (string.IsNullOrEmpty(m_rrAnimNames[on]) is false)
                    anim.Play(m_rrAnimNames[on]);
                else
                    anim.Stop();
        }
    }

    bool GroupLogic(bool value)
    {
        if (m_mcGroup != null)
        {
            if (value)
            {
                var rr = m_mcGroup.GetGroupMembers();
                int count = rr.Length;
                for (int i = 0; i < count; i++)
                {
                    if (rr[i].m_mcGroup == m_mcGroup && rr[i].IsOn)
                        rr[i].Set_IsOn_IgnoreGroup(false);
                }
            }
            else if (!value && !m_mcGroup.IsAllowEmpty)
            {
                return false;
            }
        }
        return true;
    }
    #endregion Private
}
