
using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    public Transform[] Wheel;
    public WheelCollider[] WheelsCollider;

    [HideInInspector] public int MoveInputForward;
    [HideInInspector] public bool BackVelosity;
    [HideInInspector] public float MoveInputRight;
    [HideInInspector] public bool Engine;
    [HideInInspector] public bool Stop;

    public Rigidbody CarRb;



    void Start()
    {
        CarRb.centerOfMass = new Vector3(0, -0.4f, 0);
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
    }

    void FixedUpdate()
    {
        MoveCar();
    }

    void MoveCar()
    {
        if(!Engine)
        {
            int brakeTorqueStop = Stop ? 11000000 : 0;
            for (int i = 0; i < 4; i++)
            {
                WheelsCollider[i].motorTorque = 0;
                WheelsCollider[i].brakeTorque = brakeTorqueStop;
            }
            return;
        }

        
        WheelsCollider[2].steerAngle = MoveInputRight;
        WheelsCollider[3].steerAngle = MoveInputRight;

        if(!BackVelosity)
        {
            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].brakeTorque = 0;
                    WheelsCollider[i].motorTorque = 15000f;
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 4500000f;
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 8500000f;
                }
            }
        }
        else
        {
            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].brakeTorque = 0;
                    WheelsCollider[i].motorTorque = -8000f;
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 5000000f;
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 8000000f;
                }
            }
        }

        int brakeTorque = Stop ? 11000000 : 0;
        for (int i = 0; i < 4; i++)
        {
            WheelsCollider[i].brakeTorque = WheelsCollider[i].brakeTorque + brakeTorque;
        }
    }
}
