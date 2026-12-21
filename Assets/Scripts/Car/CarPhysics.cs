
using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    public Transform[] Wheel;
    public WheelCollider[] WheelsCollider;
    [HideInInspector] public float MoveInputForward;
    [HideInInspector] public float MoveInputRight;
    public Rigidbody CarRb;



    void Start()
    {
        
    }

    void Update()
    {
        for (int i = 0; i < 4; i++)
        {
            WheelsCollider[i].GetWorldPose(
                out Vector3 position,
                out Quaternion rotation
            );

            if (i == 0 || i == 2)
                Wheel[i].SetPositionAndRotation(position, rotation * Quaternion.Euler(0, -90, 0));
            else
                Wheel[i].SetPositionAndRotation(position, rotation * Quaternion.Euler(0, 90, 0));
        }

        Debug.Log("fr:" + MoveInputForward);
    }

    void FixedUpdate()
    {
        MoveCar();
    }

    void MoveCar()
    {
        WheelsCollider[2].steerAngle = MoveInputRight;
        WheelsCollider[3].steerAngle = MoveInputRight;

        if(MoveInputForward != 0)
        {
            for (int i = 0; i < 2; i++)
            {
                WheelsCollider[i].brakeTorque = 0;
                WheelsCollider[i].motorTorque = MoveInputForward * 120000f;
            }
        }

        if (MoveInputForward == 0)
        {
            for (int i = 0; i < 2; i++)
            {
                WheelsCollider[i].motorTorque = 0;
                WheelsCollider[i].brakeTorque = 50000f;
            }
        }
    }
}
