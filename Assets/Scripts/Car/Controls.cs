using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Controls : MonoBehaviour
{
    public Sit Sit;
    public Transform steeringWheel;
    private int ID;
    private bool CurrentSit = false;
    public InputActionAsset inputActions;
    private InputAction moveAction;
    private Vector2 moveInput;
    public Animator MovePedalAnimator;
    public Animator StopPedalAnimator;
    private int OldMovePedalAnimatorState;
    private Quaternion StartWheelRotation;
    private float WheelAngle;
    public CarPhysics CarPhysics;
    public Collider collider;
    public GameObject Light;
    public bool isLight;
    public Animator CarAnimatorUI;
    public Text SpeedText;
    public Slider FuelSlider;
    public Rigidbody CarRB;
    private bool OnSave;
    private bool Load;
    private bool FuelZero;
    public float CurrentFuel;
    public int MaxFuel;
    public InputToCar LightInputToCar;
    public InputToCar BackInputToCar;
    public InputToCar EngineInputToCar;
    public InputToCar StopInputToCar;

    public AudioSource EngineIdleAS;
    public AudioSource EngineForwardAS;
    public AudioSource EngineBackAS;
    public AudioSource WheelsAS;
    [HideInInspector] public float CurrentVolume;
    private bool Paused;
    [HideInInspector] public float CurrentSpeed;




    void Awake()
    {
        var playerMap = inputActions.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
    }
    void Start()
    {
        ID = Sit.ID;
        StartWheelRotation = steeringWheel.localRotation;

        WheelsAS.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
        EngineBackAS.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
        EngineForwardAS.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
        EngineIdleAS.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
    }
    void Update()
    {
        CurrentVolume = AudioManager.Instance.MoveTowardsFloatSound;
        WheelsAS.volume = CurrentVolume;
        CurrentSpeed = CarRB.linearVelocity.magnitude;

        if(EngineIdleAS.volume == 0 && PauseController.IsActive)
        {
            WheelsAS.Pause();
            EngineBackAS.Pause();
            EngineForwardAS.Pause();
            EngineIdleAS.Pause();
            Paused = true;
        }
        else if(PauseController.IsActive)
        {
            WheelsAS.volume = Mathf.MoveTowards(WheelsAS.volume, 0, Time.unscaledDeltaTime * 1.5f);
            EngineBackAS.volume = Mathf.MoveTowards(EngineBackAS.volume, 0, Time.unscaledDeltaTime * 1.5f);
            EngineForwardAS.volume = Mathf.MoveTowards(EngineForwardAS.volume, 0, Time.unscaledDeltaTime * 1.5f);
            EngineIdleAS.volume = Mathf.MoveTowards(EngineIdleAS.volume, 0, Time.unscaledDeltaTime * 1.5f);
        }
        else if(Paused)
        {
            Paused = false;
            WheelsAS.UnPause();
            EngineBackAS.UnPause();
            EngineForwardAS.UnPause();
            EngineIdleAS.UnPause();
        }


        if(CenterSpawnedObjects.Load)
        {
            if(!Load)
                UpdateState();

            if(!OnSave && PauseController.InvisibleOperations && Load)
                UpdateSave();
            else if(!PauseController.InvisibleOperations)
                OnSave = false;
        }

        if(Light.activeSelf)
        {
            CurrentFuel -= Time.deltaTime * 0.0015f;
            Systems.Visibility?.Invoke(0.1f * Time.deltaTime);
        }

        if(CurrentFuel >= 0.005f && EngineInputToCar.Engine)
        {
            Systems.Visibility?.Invoke((0.15f + CurrentSpeed / 100) * Time.deltaTime);

            if(CurrentVolume < EngineIdleAS.volume)
                EngineIdleAS.volume = CurrentVolume;
            EngineIdleAS.volume = Mathf.MoveTowards(EngineIdleAS.volume, CurrentVolume / 1.2f, Time.unscaledDeltaTime / 2.5f);

            CurrentFuel -= Time.deltaTime * 0.008f;

            if(FuelZero)
            {
                FuelZero = false;
                LightInputToCar.UpdateStatus();
            }
        }
        else if(CurrentFuel <= 0f)
        {
            if(CurrentVolume < EngineIdleAS.volume)
                EngineIdleAS.volume = CurrentVolume;
            EngineIdleAS.volume = Mathf.MoveTowards(EngineIdleAS.volume, 0, Time.unscaledDeltaTime / 1.5f);

            CurrentFuel = 0;

            if(!FuelZero)
            {
                FuelZero = true;
                LightInputToCar.UpdateStatus();
            }
        }
        else
        {
            if(CurrentVolume < EngineIdleAS.volume)
                EngineIdleAS.volume = CurrentVolume;
            EngineIdleAS.volume = Mathf.MoveTowards(EngineIdleAS.volume, 0, Time.unscaledDeltaTime / 1.5f);
        }

        if(CurrentSit)
        {
            moveInput = moveAction.ReadValue<Vector2>();
            SpeedText.text = (CurrentSpeed * 2).ToString("F0") + "км/ч";
            FuelSlider.maxValue = MaxFuel;
            FuelSlider.value = CurrentFuel;
        }
        else
            moveInput = new Vector2(0, 0);

        if(moveInput.y > 0 && OldMovePedalAnimatorState != 1)
        {
            if(OldMovePedalAnimatorState == -1)
                StopPedalAnimator.CrossFade("OutLeft", 0.1f);

            MovePedalAnimator.CrossFade("InRight", 0.1f);
            OldMovePedalAnimatorState = 1;
            CarPhysics.MoveInputForward = 1;
        }
        else if(moveInput.y < 0 && OldMovePedalAnimatorState != -1)
        {
            if(OldMovePedalAnimatorState == 1)
                MovePedalAnimator.CrossFade("OutRight", 0.1f);

            StopPedalAnimator.CrossFade("InLeft", 0.1f);
            OldMovePedalAnimatorState = -1;
            CarPhysics.MoveInputForward = -1;
        }
        else if(moveInput.y == 0 && OldMovePedalAnimatorState != 0)
        {
            if(OldMovePedalAnimatorState == 1)
                MovePedalAnimator.CrossFade("OutRight", 0.1f);
            else if(OldMovePedalAnimatorState == -1)
                StopPedalAnimator.CrossFade("OutLeft", 0.1f);
            OldMovePedalAnimatorState = 0;
            CarPhysics.MoveInputForward = 0;
        }

        if(moveInput.x != 0)
        {
            if(moveInput.x > 0 && WheelAngle < 0 || moveInput.x < 0 && WheelAngle > 0)
                WheelAngle = Mathf.MoveTowards(WheelAngle, 270f * Mathf.Sign(moveInput.x), 450f * Time.deltaTime);
            else
                WheelAngle = Mathf.MoveTowards(WheelAngle, 270f * Mathf.Sign(moveInput.x), 270f * Time.deltaTime);
        }
        else
            WheelAngle = Mathf.MoveTowards(WheelAngle, 0f, 450f * Time.deltaTime);

        steeringWheel.localRotation = StartWheelRotation * Quaternion.Euler(0, 0, WheelAngle);
        CarPhysics.MoveInputRight = WheelAngle / 8f;
    }

    void OnEnable()
    {
        CarSitEvent.CheckCarSitEvent += CheckCarSit;
        moveAction.Enable();
    }
    void OnDisable()
    {
        CarSitEvent.CheckCarSitEvent -= CheckCarSit;
        moveAction.Disable();
    }

    private void CheckCarSit(int id)
    {
        if(id == ID)
        {
            CurrentSit = true;
            CarAnimatorUI.CrossFade("Start", 0.2f);
        }
        else
        {
            CurrentSit = false;
            Sit.isSitting = false;
            CarAnimatorUI.CrossFade("End", 0.2f);
        }

        if(id == -1)
            collider.enabled = true;
    }


    public void UpdateSave()
    {
        OnSave = true;

        CenterSpawnedObjects.Instance.CarPosition[ID] = transform.position;
        CenterSpawnedObjects.Instance.CarRotation[ID] = transform.eulerAngles;

        CenterSpawnedObjects.Instance.CarVelocity[ID] = CarRB.linearVelocity;
        CenterSpawnedObjects.Instance.CarAngularVelocity[ID] = CarRB.angularVelocity;

        CenterSpawnedObjects.Instance.CarEngine[ID] = EngineInputToCar.Engine;
        CenterSpawnedObjects.Instance.CarBack[ID] = BackInputToCar.Back;
        CenterSpawnedObjects.Instance.CarStop[ID] = StopInputToCar.Stop;
        CenterSpawnedObjects.Instance.CarLight[ID] = LightInputToCar.Light;
        CenterSpawnedObjects.Instance.CarFuel[ID] = CurrentFuel;
    }

    public void UpdateState()
    {
        Load = true;

        if(CenterSpawnedObjects.Instance.CarPosition[ID] == Vector3.zero)
            return;
        
        transform.position = CenterSpawnedObjects.Instance.CarPosition[ID];
        transform.eulerAngles = CenterSpawnedObjects.Instance.CarRotation[ID];

        CarRB.linearVelocity = CenterSpawnedObjects.Instance.CarVelocity[ID];
        CarRB.angularVelocity = CenterSpawnedObjects.Instance.CarAngularVelocity[ID];

        EngineInputToCar.Engine = CenterSpawnedObjects.Instance.CarEngine[ID];
        BackInputToCar.Back = CenterSpawnedObjects.Instance.CarBack[ID];
        StopInputToCar.Stop = CenterSpawnedObjects.Instance.CarStop[ID];
        LightInputToCar.Light = CenterSpawnedObjects.Instance.CarLight[ID];
        CurrentFuel = CenterSpawnedObjects.Instance.CarFuel[ID];

        EngineInputToCar.UpdateStatus();
        BackInputToCar.UpdateStatus();
        StopInputToCar.UpdateStatus();
        LightInputToCar.UpdateStatus();
    }   
}
