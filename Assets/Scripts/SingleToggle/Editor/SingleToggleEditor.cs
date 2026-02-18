using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Collections;


[CanEditMultipleObjects]
[CustomEditor(typeof(SingleToggle))]
public class SingleToggleEditor : Editor
{

    SingleToggle m_mcEn;

    [MenuItem("GameObject/UI/SingleToggle")]
    public static void CreateSingleToggle()
    {
        RectTransform parent;
        if (Selection.activeGameObject && Selection.activeGameObject.transform is RectTransform)
            parent = Selection.activeGameObject.transform as RectTransform;
        else
            parent = FindObjectOfType<RectTransform>();

        if (parent == null)
        {
            Debug.LogError("Creating UI Need a Canvas");
            return;
        }

        GameObject go = new GameObject("SingleToggle");
        Transform tm = go.AddComponent<RectTransform>();
        tm.SetParent(parent);
        tm.localPosition = Vector3.zero;
        tm.localScale = Vector3.one;

        SingleToggle st = go.AddComponent<SingleToggle>();
        st.Init();

        Selection.activeGameObject = go;
    }


    public override void OnInspectorGUI()
    {
        if (m_mcEn == null)
            m_mcEn = target as SingleToggle;

        Undo.RecordObject(m_mcEn, "Toggle");

        EditorGUILayout.BeginVertical();

        var grp = EditorGUILayout.ObjectField("Group", m_mcEn.m_mcGroup, typeof(SingleToggleGroup), true) as SingleToggleGroup;
        if (grp != m_mcEn.m_mcGroup)
        {
            foreach (var item in targets)
            {
                var mc = item as SingleToggle;
                mc.m_mcGroup = grp;
            }
        }

        m_mcEn.gOff = EditorGUILayout.ObjectField("Off Graphic", m_mcEn.gOff, typeof(Graphic), true) as Graphic;
        m_mcEn.gOn = EditorGUILayout.ObjectField("On Graphic", m_mcEn.gOn, typeof(Graphic), true) as Graphic;

        var isOn = EditorGUILayout.Toggle("Is On", m_mcEn.IsOn);
        if (isOn != m_mcEn.IsOn)
        {
            foreach (var it in targets)
            {
                var mc = it as SingleToggle;
                mc.IsOn = isOn;
            }
        }
        var isInter = EditorGUILayout.Toggle("Interactable", m_mcEn.Interactable);
        if (isInter != m_mcEn.Interactable)
        {
            foreach (var it in targets)
            {
                var mc = it as SingleToggle;
                mc.Interactable = isInter;
            }
        }

        if (EditorApplication.isPlaying == false)
        {
            var type = (SingleToggle.EmActType)EditorGUILayout.EnumPopup("TranType", m_mcEn.TheTranType);
            if (type != m_mcEn.TheTranType)
            {
                foreach (var it in targets)
                {
                    var mc = it as SingleToggle;
                    mc.TheTranType = type;
                }
            }
        }
        else
            EditorGUILayout.LabelField("TranType", m_mcEn.TheTranType.ToString());

        switch (m_mcEn.TheTranType)
        {
            case SingleToggle.EmActType.None:
                {
                    if (m_mcEn.m_rrColors != null)
                        m_mcEn.m_rrColors = null;
                    if (m_mcEn.m_rrSprites != null)
                        m_mcEn.m_rrSprites = null;
                    if (m_mcEn.m_rrAnimNames != null)
                        m_mcEn.m_rrAnimNames = null;
                }
                break;
            case SingleToggle.EmActType.Color:
                {
                    if (m_mcEn.m_rrColors == null || m_mcEn.m_rrColors.Length != 8)
                        m_mcEn.ResetColor();
                    if (m_mcEn.m_rrSprites != null)
                        m_mcEn.m_rrSprites = null;
                    if (m_mcEn.m_rrAnimNames != null)
                        m_mcEn.m_rrAnimNames = null;

                    GUILayout.BeginHorizontal();
                    var orig = GUI.color;
                    GUI.color = Color.gray;
                    EditorGUILayout.ColorField("NormalOff", m_mcEn.m_rrColors[SingleToggle.NormalOff]);
                    GUI.color = orig;
                    if (GUILayout.Button("Set"))
                        m_mcEn.m_rrColors[SingleToggle.NormalOff] = m_mcEn.gOff.color;
                    GUILayout.EndHorizontal();
                    m_mcEn.m_rrColors[SingleToggle.HLightedOff] = EditorGUILayout.ColorField("HighLightColorOff", m_mcEn.m_rrColors[SingleToggle.HLightedOff]);
                    m_mcEn.m_rrColors[SingleToggle.PressedOff] = EditorGUILayout.ColorField("PressedColorOff", m_mcEn.m_rrColors[SingleToggle.PressedOff]);
                    m_mcEn.m_rrColors[SingleToggle.DisabledOff] = EditorGUILayout.ColorField("DisableColorOff", m_mcEn.m_rrColors[SingleToggle.DisabledOff]);
                    GUILayout.BeginHorizontal();
                    GUI.color = Color.gray;
                    EditorGUILayout.ColorField("NormalOn", m_mcEn.m_rrColors[SingleToggle.NormalOn]);
                    GUI.color = orig;
                    if (GUILayout.Button("Set"))
                        m_mcEn.m_rrColors[SingleToggle.NormalOn] = m_mcEn.gOn.color;
                    GUILayout.EndHorizontal();
                    m_mcEn.m_rrColors[SingleToggle.HLightedOn] = EditorGUILayout.ColorField("HighLightColorOn", m_mcEn.m_rrColors[SingleToggle.HLightedOn]);
                    m_mcEn.m_rrColors[SingleToggle.PressedOn] = EditorGUILayout.ColorField("PressedColorOn", m_mcEn.m_rrColors[SingleToggle.PressedOn]);
                    m_mcEn.m_rrColors[SingleToggle.DisabledOn] = EditorGUILayout.ColorField("DisableColorOn", m_mcEn.m_rrColors[SingleToggle.DisabledOn]);
                    m_mcEn.isColorStatic = EditorGUILayout.Toggle("Is Static", m_mcEn.isColorStatic);
                }
                break;
            case SingleToggle.EmActType.Sprite:
                {
                    if (m_mcEn.m_rrColors != null)
                        m_mcEn.m_rrColors = null;
                    if (m_mcEn.m_rrSprites == null || m_mcEn.m_rrSprites.Length != 8)
                        m_mcEn.m_rrSprites = new Sprite[8];
                    if (m_mcEn.m_rrAnimNames != null)
                        m_mcEn.m_rrAnimNames = null;
                    GUILayout.BeginHorizontal();
                    var orig = GUI.color;
                    GUILayout.Space(40);
                    GUI.color = Color.yellow;
                    GUILayout.Label("HLight");
                    GUI.color = Color.blue;
                    GUILayout.Label("Pressed");
                    GUI.color = Color.gray;
                    GUILayout.Label("Disabled");
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                    GUI.color = Color.red;
                    GUILayout.Label("Off");
                    GUI.color = orig;
                    m_mcEn.m_rrSprites[SingleToggle.HLightedOff] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.HLightedOff], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    m_mcEn.m_rrSprites[SingleToggle.PressedOff] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.PressedOff], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    m_mcEn.m_rrSprites[SingleToggle.DisabledOff] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.DisabledOff], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                    GUI.color = Color.green;
                    GUILayout.Label("On");
                    GUI.color = orig;
                    m_mcEn.m_rrSprites[SingleToggle.HLightedOn] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.HLightedOn], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    m_mcEn.m_rrSprites[SingleToggle.PressedOn] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.PressedOn], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    m_mcEn.m_rrSprites[SingleToggle.DisabledOn] = EditorGUILayout.ObjectField(m_mcEn.m_rrSprites[SingleToggle.DisabledOn], typeof(Sprite), true, GUILayout.Width(70), GUILayout.Height(70)) as Sprite;
                    GUILayout.EndHorizontal();
                }
                break;
            case SingleToggle.EmActType.Animation:
                {
                    if (m_mcEn.m_rrColors != null)
                        m_mcEn.m_rrColors = null;
                    if (m_mcEn.m_rrSprites != null)
                        m_mcEn.m_rrSprites = null;
                    if (m_mcEn.m_rrAnimNames == null || m_mcEn.m_rrAnimNames.Length != 8)
                        m_mcEn.m_rrAnimNames = new string[8];
                    m_mcEn.m_rrAnimNames[SingleToggle.NormalOff] = EditorGUILayout.TextField("NormalOff", m_mcEn.m_rrAnimNames[SingleToggle.NormalOff]);
                    m_mcEn.m_rrAnimNames[SingleToggle.HLightedOff] = EditorGUILayout.TextField("HighLightOff", m_mcEn.m_rrAnimNames[SingleToggle.HLightedOff]);
                    m_mcEn.m_rrAnimNames[SingleToggle.PressedOff] = EditorGUILayout.TextField("PressedOff", m_mcEn.m_rrAnimNames[SingleToggle.PressedOff]);
                    m_mcEn.m_rrAnimNames[SingleToggle.DisabledOff] = EditorGUILayout.TextField("DisabledOff", m_mcEn.m_rrAnimNames[SingleToggle.DisabledOff]);
                    m_mcEn.m_rrAnimNames[SingleToggle.NormalOn] = EditorGUILayout.TextField("NormalOn", m_mcEn.m_rrAnimNames[SingleToggle.NormalOn]);
                    m_mcEn.m_rrAnimNames[SingleToggle.HLightedOn] = EditorGUILayout.TextField("HighLightOn", m_mcEn.m_rrAnimNames[SingleToggle.HLightedOn]);
                    m_mcEn.m_rrAnimNames[SingleToggle.PressedOn] = EditorGUILayout.TextField("PressedOn", m_mcEn.m_rrAnimNames[SingleToggle.PressedOn]);
                    m_mcEn.m_rrAnimNames[SingleToggle.DisabledOn] = EditorGUILayout.TextField("DisabledOn", m_mcEn.m_rrAnimNames[SingleToggle.DisabledOn]);
                }
                break;
        }

        GUILayout.Space(30);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("onValueChanged"));
        serializedObject.ApplyModifiedProperties();

        if (GUILayout.Button("Fit Children"))
        {
            foreach (var it in targets)
            {
                var mc = it as SingleToggle;
                FitChildren(mc);
            }
        }

        EditorGUILayout.EndVertical();
    }

    void FitChildren(SingleToggle stg)
    {
        var cnt = stg.transform as RectTransform;
        Undo.RecordObject(cnt, "constraintParent");

        int count = cnt.childCount;
        RectTransform[] rr = new RectTransform[count];
        for (int i = 0; i < count; i++)
        {
            rr[i] = cnt.GetChild(i) as RectTransform;
        }
        Undo.RecordObjects(rr, "ConstraintParentChildren");

        while (cnt.childCount > 0)
        {
            cnt.GetChild(0).SetParent(cnt.parent);
        }

        Vector2 min = new Vector2(Mathf.Infinity, Mathf.Infinity);
        Vector2 max = new Vector2(Mathf.NegativeInfinity, Mathf.NegativeInfinity);

        for (int i = 0; i < count; i++)
        {
            if (rr[i].rect.xMin + rr[i].localPosition.x < min.x)
                min.x = rr[i].rect.xMin + rr[i].localPosition.x;
            if (rr[i].rect.xMax + rr[i].localPosition.x > max.x)
                max.x = rr[i].rect.xMax + rr[i].localPosition.x;

            if (rr[i].rect.yMin + rr[i].localPosition.y < min.y)
                min.y = rr[i].rect.yMin + rr[i].localPosition.y;
            if (rr[i].rect.yMax + rr[i].localPosition.y > max.y)
                max.y = rr[i].rect.yMax + rr[i].localPosition.y;
        }
        Vector3 pos = (max + min) * 0.5f;
        pos.z = 0;
        var origPivot = cnt.pivot;
        cnt.pivot = new Vector2(0.5f, 0.5f);
        var origMin = cnt.anchorMin;
        var origMax = cnt.anchorMax;
        cnt.anchorMin = new Vector2(0.5f, 0.5f);
        cnt.anchorMax = new Vector2(0.5f, 0.5f);

        cnt.offsetMin = min;
        cnt.offsetMax = max;
        cnt.localPosition = pos;

        var delta = origPivot - cnt.pivot;
        delta.Scale(cnt.sizeDelta);
        cnt.localPosition += (Vector3)delta;
        cnt.pivot = origPivot;

        var origLocalPos = cnt.localPosition;
        cnt.anchorMin = origMin;
        cnt.anchorMax = origMax;
        cnt.localPosition = origLocalPos;

        for (int i = 0; i < count; i++)
        {
            rr[i].SetParent(cnt);
        }
    }
}

