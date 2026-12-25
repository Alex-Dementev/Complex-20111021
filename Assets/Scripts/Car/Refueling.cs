using UnityEngine;

public class Refueling : MonoBehaviour, IInteractable
{
    public Controls Controls;
    public HandItemSpawner HandItemSpawner;
    public GameObject HandledObject;
    public Transform HandledSpawnObject;
    public LiftAnObject LiftAnObject;
    public Transform ConnectTransform;
    public AllID AllID;
    private bool Started;
    private float Distance;
    private float AnimationToRefuel = -1;
    private bool Actions;
    private float FuelAmount;



    public void LeftClick()
    {
        if(InventorySlots.Instance.IndexSlots[0] >= AllID.Butteries && InventorySlots.Instance.IndexSlots[0] < AllID.Tanks)
        {
            if(InventorySlots.Instance.SettingsSlots[0] >= 0.05f && !Started)
            {
                Started = true;
                HandledObject = HandItemSpawner.Object;
                Distance = Vector3.Distance(HandledObject.transform.position, transform.position);
                AnimationToRefuel = 0f;
                Actions = true;
            }
            else if(!Started)
            {
                LiftAnObject.Instance.StartTrableAnimator("Канистра пустая!");
            }
        }
    }
    public void RelaseLeftClick()
    {
        Started = false;
    }

    void Update()
    {
        if(Actions)
        {
            if(HandledObject == null)
            {
                Started = false;
                Actions = false;
                return;
            }

            Distance = Vector3.Distance(HandledObject.transform.position, HandledSpawnObject.position);
            Debug.Log(Distance);
            if(Distance >= 3.3f)
                Started = false;

            if(Started)
            {
                if(AnimationToRefuel >= 1)
                {
                    if(InventorySlots.Instance.SettingsSlots[0] <= 0 || Controls.MaxFuel < Controls.CurrentFuel)
                        Started = false;
                    else
                    {
                        FuelAmount = Mathf.Min(InventorySlots.Instance.SettingsSlots[0], 0.5f * Time.deltaTime);
                        InventorySlots.Instance.SettingsSlots[0] -= FuelAmount;
                        Controls.CurrentFuel += FuelAmount;
                        InventorySlots.Instance.UpplySlots(0);
                        InventorySlots.Instance.UpplyQuickAccess(0);
                        HandledObject.transform.position = ConnectTransform.position;
                        HandledObject.transform.rotation = ConnectTransform.rotation;
                    }  
                }
                else
                {
                    AnimationToRefuel += Time.deltaTime * 3f;

                    HandledObject.transform.position = Vector3.Lerp(HandledSpawnObject.position, ConnectTransform.position, AnimationToRefuel);
                    HandledObject.transform.rotation = Quaternion.Lerp(Quaternion.Euler(HandledSpawnObject.eulerAngles.x, HandledSpawnObject.eulerAngles.y - 90f, HandledSpawnObject.eulerAngles.z), ConnectTransform.rotation, AnimationToRefuel);
                }
            }
            else if(AnimationToRefuel >= -0.005)
            {
                AnimationToRefuel -= Time.deltaTime * 4f;

                HandledObject.transform.position = Vector3.Lerp(HandledSpawnObject.position, ConnectTransform.position, AnimationToRefuel);
                HandledObject.transform.rotation = Quaternion.Lerp(Quaternion.Euler(HandledSpawnObject.eulerAngles.x, HandledSpawnObject.eulerAngles.y - 90f, HandledSpawnObject.eulerAngles.z), ConnectTransform.rotation, AnimationToRefuel);
            }
            else if(AnimationToRefuel <= -0.005)
            {
                Actions = false;
            }
        }
    }

    public void RightClick(){}
    public void RelaseRightClick(){}

    public string GetName()
    {
        return "Бак: " + (int)Controls.CurrentFuel + "/" + Controls.MaxFuel + " литров";
    }

    public bool GetLCM()
    {
        return true;
    }

    public bool GetDestroyBuild(){return false;}
}
