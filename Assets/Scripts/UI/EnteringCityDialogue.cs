using System.Collections;
using System.Collections.Generic;
using NodeCanvas.DialogueTrees;
using UnityEngine;

public class EnteringCityDialogue : MonoBehaviour
{
    private DialogueTreeController dialogueTreeController;
    // Start is called before the first frame update

    [SerializeField]
    private PlayerInput Playerinput;

    void Start()
    {
        dialogueTreeController = GetComponent<DialogueTreeController>();
    }

    // Update is called once per frame
    public void Talk()
    {
     
        dialogueTreeController.StartDialogue();
        
    }

    public void UnlockMouse()
    {
        Playerinput.SetIsTalk(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockMouse()
    {
        Playerinput.SetIsTalk(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

}
