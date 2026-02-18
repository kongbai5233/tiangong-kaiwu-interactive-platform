using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TipManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private GameObject rightTip;

    [SerializeField]
    private GameObject letfTip;

    [SerializeField]
    private GameObject TopMiddleTip;

    [SerializeField]
    private TextMeshProUGUI TopMiddleTipText;

    [SerializeField]
    private TextMeshProUGUI letfTipText;


    private void Start()
    {
        rightTip.SetActive(false);
        letfTip.SetActive(false);
        TopMiddleTip.SetActive(false);
    }
    public void rightTipActive()
    {
        rightTip.SetActive(true);
    }
    public void rightTipUnActive()
    {
        rightTip.SetActive(false);
    }

    public void letfTipUnActive()
    {
        letfTip.SetActive(false);
    }
    public void letfTipActive()
    {
        letfTip.SetActive(true);
    }

    public void TopMiddleTipUnActive()
    {
        TopMiddleTip.SetActive(false);
    }
    public void TopMiddleTipActive(string info)
    {
        TopMiddleTip.SetActive(true);
        
        TopMiddleTipText.text = info;


    }


}
