
using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    public Transform[] Wheel;
    public WheelCollider[] WheelsCollider;
    private float[] LayerWheelNerfForce = new float[4];
    private float[] LayerWheelNerfBreak = new float[4];

    [HideInInspector] public int MoveInputForward;
    [HideInInspector] public bool BackVelosity;
    [HideInInspector] public float MoveInputRight;
    [HideInInspector] public bool Engine;
    [HideInInspector] public bool Stop;

    public Rigidbody CarRb;
    public Controls Controls;
    public int currentCarMass;
    public float EngineForce;
    public float BreakeForce;
    private bool Stopped;



    void Start()
    {
        CarRb.centerOfMass = new Vector3(0, -0.55f, -1);
    }

    void Update()
    {
        for (int i = 0; i < 4; i++)
        {
            WheelsCollider[i].GetWorldPose(out Vector3 position, out Quaternion rotation);

            if(WheelsCollider[i].radius != 0)
            {
                if (i == 0 || i == 2)
                    Wheel[i].SetPositionAndRotation(position, rotation * Quaternion.Euler(0, -90, 0));
                else
                    Wheel[i].SetPositionAndRotation(position, rotation * Quaternion.Euler(0, 90, 0));
            }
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

        for (int i = 0; i < 4; i++)
        {
            LayerWheelNerfForce[i] = GetWheelTraction(i);
            LayerWheelNerfBreak[i] = GetWheelTractionBreake(i);
        }

        if(!BackVelosity)
        {
            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /5);

            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    if(Engine)
                    {
                        if(Controls.CurrentFuel <= 0)
                        {
                            if(Controls.CurrentSpeed <= 0.5f)
                                WheelsCollider[i].brakeTorque = 0;
                            else if(Controls.CurrentSpeed <= 2f)
                                WheelsCollider[i].brakeTorque = 5;
                            else
                                WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                            WheelsCollider[i].motorTorque = 0;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /5);
                        }
                        else if(Controls.CurrentFuel <= 1)
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = 5000f * LayerWheelNerfForce[i];
                            Controls.CurrentFuel -= Time.deltaTime * 0.00075f;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, Controls.CurrentVolume / 1.4f, Time.unscaledDeltaTime /5);
                        }
                        else
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = 15000f * LayerWheelNerfForce[i];
                            Controls.CurrentFuel -= Time.deltaTime * 0.002f;
                            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, Controls.CurrentVolume, Time.unscaledDeltaTime /5);
                        }
                    }
                    else
                    {
                        if(Controls.CurrentSpeed <= 0.5f)
                            WheelsCollider[i].brakeTorque = 0;
                        else if(Controls.CurrentSpeed <= 2f)
                            WheelsCollider[i].brakeTorque = 5;
                        else
                            WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                        WheelsCollider[i].motorTorque = 0;
                        Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /5);
                    }
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    if(Controls.CurrentSpeed <= 0.5f)
                        WheelsCollider[i].brakeTorque = 0;
                    else if(Controls.CurrentSpeed <= 2f)
                        WheelsCollider[i].brakeTorque = 5;
                    else
                        WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                    Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /5);
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 15000f * LayerWheelNerfBreak[i];
                    Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /5);
                }
            }
        }
        else
        {
            Controls.EngineForwardAS.volume = Mathf.MoveTowards(Controls.EngineForwardAS.volume, 0, Time.unscaledDeltaTime /5);

            if(MoveInputForward == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    if(Engine)
                    {
                        if(Controls.CurrentFuel <= 0)
                        {
                            if(Controls.CurrentSpeed <= 0.5f)
                                WheelsCollider[i].brakeTorque = 0;
                            else if(Controls.CurrentSpeed <= 2f)
                                WheelsCollider[i].brakeTorque = 5;
                            else
                                WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                            WheelsCollider[i].motorTorque = 0;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /5);
                        }
                        else if(Controls.CurrentFuel <= 1)
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = -2500f * LayerWheelNerfForce[i];
                            Controls.CurrentFuel -= Time.deltaTime * 0.0005f;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, Controls.CurrentVolume / 1.4f, Time.unscaledDeltaTime /5);
                        }
                        else
                        {
                            WheelsCollider[i].brakeTorque = 0;
                            WheelsCollider[i].motorTorque = -8000f * LayerWheelNerfForce[i];
                            Controls.CurrentFuel -= Time.deltaTime * 0.0016f;
                            Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, Controls.CurrentVolume, Time.unscaledDeltaTime /5);
                        }
                    }
                    else
                    {
                        if(Controls.CurrentSpeed <= 0.5f)
                            WheelsCollider[i].brakeTorque = 0;
                        else if(Controls.CurrentSpeed <= 2f)
                            WheelsCollider[i].brakeTorque = 5;
                        else
                            WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                        WheelsCollider[i].motorTorque = 0;
                        Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /5);
                    }
                }
            }
            else if (MoveInputForward == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    if(Controls.CurrentSpeed <= 0.5f)
                        WheelsCollider[i].brakeTorque = 0;
                    else if(Controls.CurrentSpeed <= 2f)
                        WheelsCollider[i].brakeTorque = 5;
                    else
                        WheelsCollider[i].brakeTorque = Controls.CurrentSpeed * 1400 * LayerWheelNerfBreak[i];
                    Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /5);
                }
            }
            else if (MoveInputForward == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    WheelsCollider[i].motorTorque = 0;
                    WheelsCollider[i].brakeTorque = 15000f * LayerWheelNerfBreak[i];
                    Controls.EngineBackAS.volume = Mathf.MoveTowards(Controls.EngineBackAS.volume, 0, Time.unscaledDeltaTime /5);
                }
            }
        }

        int brakeTorque = Stop ? 30000 : 0;
        for (int i = 0; i < 4; i++)
        {
            WheelsCollider[i].brakeTorque += brakeTorque * LayerWheelNerfForce[i];
        }
    }

    float GetWheelTraction(int i)
    {
        float MassTraction = currentCarMass / CarRb.mass;

        if (Physics.CheckSphere(WheelsCollider[i].transform.position, 0.3f, LayerMask.GetMask("Water"), QueryTriggerInteraction.Collide))
            return MassTraction * ((1f - Controls.CurrentSpeed * 0.055f) * EngineForce) * 0.4f;

        return MassTraction * ((1f - Controls.CurrentSpeed * 0.02f) * EngineForce);
    }
    float GetWheelTractionBreake(int i)
    {
        float MassTraction = CarRb.mass / currentCarMass;

        if (Physics.CheckSphere(WheelsCollider[i].transform.position, 0.3f, LayerMask.GetMask("Water"), QueryTriggerInteraction.Collide))
            return MassTraction * ((1f + Controls.CurrentSpeed * 0.055f) * BreakeForce);

        return MassTraction * ((1f + Controls.CurrentSpeed * 0.02f) * BreakeForce);
    }
}
