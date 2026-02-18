using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    
    public bool licence= false;
    public bool OpenDoor= false;

    public static Player single;

    private void Awake()
    {
        single = this;
    }


}
