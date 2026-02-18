using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleToggleGroup : MonoBehaviour {

    public bool IsAllowEmpty;

    public SingleToggle[] GetGroupMembers()
    {
        SingleToggle[] res = GetComponentsInChildren<SingleToggle>(true);
        return res;
    }
}
