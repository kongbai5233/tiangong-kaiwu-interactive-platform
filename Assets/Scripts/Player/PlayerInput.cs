using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
  
    [SerializeField]
    private float speed = 5f;

    [SerializeField]
    private float lookSensitivity = 4f;

    [SerializeField]
    private float thrusterFroce = 20f;

    [SerializeField]
    private PlayerController controller;


  

    private static bool isTalk;

    private float eps = 0.01f;
    private float disToGround = 0f;
    [SerializeField]
    private Animator animator;
    float second; // Time Measurement
    public float startKocchi = 2; // Distance to camera for Kocchiflag firing <¡ñ><¡ñ>
    // Start is called before the first frame update
    void Start()
    {
        disToGround = GetComponentInChildren<Collider>().bounds.extents.y;
        isTalk = false;
        //animator = GetComponentInChildren<Animator>();

    }

    // Update is called once per frame

    public void SetIsTalk(bool _isTalk)
    {
        isTalk = _isTalk;
      
    }

    public bool GetIsTalk()
    {
        return isTalk;
    }

    void Update()
    {
        
        
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = 3 * speed;
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = 5f;
        }


        float xMov = Input.GetAxisRaw("Horizontal");
        float yMov = Input.GetAxisRaw("Vertical");
        Vector3 velocity = (transform.right * xMov + transform.forward * yMov).normalized * speed;

       

        float xMouse = Input.GetAxisRaw("Mouse X");
        float yMouse = Input.GetAxisRaw("Mouse Y");

        Vector3 yRotation = new Vector3(0f, xMouse, 0f) * lookSensitivity;
        Vector3 xRotation = new Vector3(-yMouse, 0f, 0f) * lookSensitivity;

        if (isTalk)velocity= yRotation= xRotation= Vector3.zero;
        

            controller.Move(velocity);
        controller.Rotate(yRotation, xRotation);
        if (System.Math.Abs(xMov) >eps || System.Math.Abs(yMov) > eps)
        {
            animator.SetBool("jumpFlag", false);
            animator.SetBool("walkFlag", true);
            animator.SetBool("idleFlag", false);
        }
        else
        {
            animator.SetBool("jumpFlag", false);
            animator.SetBool("walkFlag", false);
            animator.SetBool("idleFlag", true);
        }

       

        if (Input.GetButton("Jump")&&!isTalk)
        {
            //Debug.Log("Distance to ground: " + disToGround);
            if (Physics.Raycast(transform.position, -Vector3.up, disToGround + 0.1f))
            {
                Vector3 force = Vector3.up * thrusterFroce;
                controller.Thrust(force);
                animator.SetBool("jumpFlag", true);
                animator.SetBool("walkFlag", false);
                animator.SetBool("idleFlag", false);
            }

        }

        // Smile
        if (Input.GetKey("q"))
        {
            animator.SetBool("smileFlag", true);
        }
        else
        {
            animator.SetBool("smileFlag", false);
        }

        if (Input.GetKey("r")) controller.ResetPosition();


    }
}