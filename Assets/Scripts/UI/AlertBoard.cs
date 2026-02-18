using System.Collections;
using System.Collections.Generic;
using NodeCanvas.Framework;
using UnityEngine;

public class AlertBoard : MonoBehaviour
{
 
   private Blackboard blackboard;

    [SerializeField]
    private Player player;
    [SerializeField]
    private GameObject door;

    private void Start()
    {
        blackboard = GetComponent<Blackboard>();

    }

    
    void Update()
    {
        if (Player.single == null|| Player.single.OpenDoor) return;
        
        blackboard.SetVariableValue("license", Player.single.licence);
        blackboard.SetVariableValue("Opendoor", Player.single.OpenDoor);
        //print(blackboard.GetVariableValue<bool>("license"));
        //print(blackboard.GetVariableValue<bool>("Opendoor"));
    }

    public void TOopenDoor()
    {
        Player.single.OpenDoor = true;
        blackboard.SetVariableValue("Opendoor", Player.single.OpenDoor);
        DestroyObject(door);
    }

}
