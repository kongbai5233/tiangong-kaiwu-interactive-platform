using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private Camera cam;

    private Vector3 velocity = Vector3.zero;

    private Vector3 yRotation = Vector3.zero;
    private Vector3 xRotation = Vector3.zero;

    private float cameraRotationTotal = 0f;
    private float recoilForce;

    [SerializeField]
    private float cameraRotationLimit = 85f;

    private Vector3 ThrusterForce = Vector3.zero;

    private float eps = 0.01f;
    private Vector3 lastFramePosition = Vector3.zero;
    private float disToGround = 0f;
    private CharacterController controller;
    private void Start()
    {
       
            rb.freezeRotation = true; // 禁止物理引擎修改旋转
        
        disToGround = GetComponentInChildren<Collider>().bounds.extents.y;
        controller = GetComponentInChildren<CharacterController>();
        lastFramePosition = transform.position;
       
    }
    public void Rotate(Vector3 _yRotation, Vector3 _xRotation)
    {
        yRotation = _yRotation;
        xRotation = _xRotation;
    }

    public void AddRecoilForce(float newRecoilForce)
    {
        recoilForce = newRecoilForce;
    }
    public void Thrust(Vector3 _ThrusterForce)
    {
        ThrusterForce = _ThrusterForce;
    }
    public void Move(Vector3 _velocity)
    {
        velocity = _velocity;
    }

    private void PerformMovement()
    {
        if (velocity != Vector3.zero)
        {
            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

        }
        if (ThrusterForce != Vector3.zero)
        {
            rb.AddForce(ThrusterForce);
            ThrusterForce = Vector3.zero;
        }
        
    }

    private void PerformRotation()
    {
        
        if (yRotation != Vector3.zero )
        {
            rb.transform.Rotate(yRotation);
        }
        if (xRotation != Vector3.zero )
        {
            cameraRotationTotal += xRotation.x ;
            cameraRotationTotal = Mathf.Clamp(cameraRotationTotal, -cameraRotationLimit, cameraRotationLimit);
            cam.transform.localEulerAngles = new Vector3(cameraRotationTotal, 0f, 0f);
        }
       
    }


    public void ResetPosition()
    {
        Vector3 currentPosition = rb.transform.position;
        rb.transform.position = new Vector3(currentPosition.x, 20f, currentPosition.z);
    }

    // Start is called before the first frame update
    private void FixedUpdate()
    {
        PerformMovement();
        CheckAndResetZRotation();

    }

    private void Update()
    {
        if (Mathf.Approximately(Time.timeScale, 0f)) return;
        PerformRotation();

    }

    // 检查并重置 Z 轴旋转角度
    private void CheckAndResetZRotation()
    {
        Vector3 currentRotation = rb.transform.localEulerAngles;

      

        // 如果 Z 轴旋转角度不在 [-1, 1] 范围内，重置为 0
        if (currentRotation.z < -1f || currentRotation.z > 1f)
        {
            rb.transform.localEulerAngles = new Vector3(currentRotation.x, currentRotation.y, 0f);
        }
    }

}
