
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
    public Controls Controls;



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
        WheelsCollider[2].steerAngle = MoveInputRight;
        WheelsCollider[3].steerAngle = MoveInputRight;

        if(!BackVelosity)
        {
            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /3);

            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    if(Engine)
                    {
                        if(Controls.CurrentFuel <= 0)
                        {
                            WheelsCollider[i].brakeTorque = 500000;
                            WheelsCollider[i].motorTorque = 0;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /3);
                        }
                        else if(Controls.CurrentFuel <= 1)
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = 5000f;
                            Controls.CurrentFuel -= Time.unscaledDeltaTime /3 * 0.002f;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, Controls.CurrentVolume / 1.4f, Time.unscaledDeltaTime /3);
                        }
                        else
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = 15000f;
                            Controls.CurrentFuel -= Time.unscaledDeltaTime /3 * 0.006f;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, Controls.CurrentVolume, Time.unscaledDeltaTime /3);
                        }
                    }
                    else
                    {
                        WheelsCollider[i].brakeTorque = 500000;
                        WheelsCollider[i].motorTorque = 0;
                        Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /3);
                    }
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 500000;
                    Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /3);
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 8500000f;
                    Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /3);
                }
            }
        }
        else
        {
            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /3);

            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    if(Engine)
                    {
                        if(Controls.CurrentFuel <= 0)
                        {
                            WheelsCollider[i].brakeTorque = 500000;
                            WheelsCollider[i].motorTorque = 0;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /3);
                        }
                        else if(Controls.CurrentFuel <= 1)
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = -2500f;
                            Controls.CurrentFuel -= Time.unscaledDeltaTime /3 * 0.0015f;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, Controls.CurrentVolume / 1.4f, Time.unscaledDeltaTime /3);
                        }
                        else
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = -8000f;
                            Controls.CurrentFuel -= Time.unscaledDeltaTime /3 * 0.0045f;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, Controls.CurrentVolume, Time.unscaledDeltaTime /3);
                        }
                    }
                    else
                    {
                        WheelsCollider[i].brakeTorque = 500000;
                        WheelsCollider[i].motorTorque = 0;
                        Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /3);
                    }
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 500000;
                    Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /3);
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 8000000f;
                    Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /3);
                }
            }
        }

        int brakeTorque = Stop ? 1500000 : 0;
        for (int i = 0; i < 4; i++)
        {
            WheelsCollider[i].brakeTorque = WheelsCollider[i].brakeTorque + brakeTorque;
        }
    }
}
