using UnityEngine;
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



    void Awake()
    {
        var playerMap = inputActions.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
    }
    void Start()
    {
        ID = Sit.ID;
        StartWheelRotation = steeringWheel.localRotation;
    }
    void Update()
    {
        if(CurrentSit)
            moveInput = moveAction.ReadValue<Vector2>();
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
            CurrentSit = true;
        else
        {
            CurrentSit = false;
            Sit.isSitting = false;
        }

        if(id == -1)
            collider.enabled = true;
    }
}
