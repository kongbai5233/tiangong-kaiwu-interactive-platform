using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;
using System.IO;

public class UIManager : MonoBehaviour
{
    public static UIManager Inst;
    [SerializeField]
    public StartMeun startMenu;

    [SerializeField]
    private GameObject pauseMenu;
    [SerializeField]
    private GameObject TipMenu;
    [SerializeField] public FmCommon fmCommon;
    [SerializeField] public Transform ModMenu;

    public JSONNode js_Question;

    void Awake()
    {
        Inst = this;
        pauseMenu.SetActive(true);
        startMenu.gameObject.SetActive(true);
        TipMenu.SetActive(true);
        GetQuestion();
    }

    private void GetQuestion()
    {
        string path = Application.streamingAssetsPath + "/Question.json";
        js_Question = JSONArray.Parse(File.ReadAllText(path));
    }

}
