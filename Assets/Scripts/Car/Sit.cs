using UnityEngine;

public class Sit : MonoBehaviour, IInteractable
{
    public GameObject sitPosition;
    public int ID;
    public bool isSitting = false;
    public Collider collider;



    public void LeftClick()
    {
        if(PlayerController.Instance.SitPositionObject == null)
        {
            PlayerController.Instance.SitPositionObject = sitPosition;
            PlayerController.Instance.SitID = ID;
            PlayerController.Instance.StartSitAnimation();
            CarSitEvent.CheckCarSitEvent(ID);
            isSitting = true;
            collider.enabled = false;
        }
    }
    public void RelaseLeftClick(){}

    void OnEnable()
    {
        CarSitEvent.CheckCarSitEvent += CheckCarSit;
    }
    void OnDisable()
    {
        CarSitEvent.CheckCarSitEvent -= CheckCarSit;
    }
    private void CheckCarSit(int id)
    {
        if(id == ID)
        {
            isSitting = true;
            collider.enabled = false;
            PlayerController.Instance.SitPositionObject = sitPosition;
        }
    }


    public void RightClick(){}
    public void RelaseRightClick(){}

    public string GetName()
    {
        if(!isSitting)
            return "Управлять";
        else
            return "null";
    }

    public bool GetLCM()
    {
        return !isSitting;
    }

    public bool GetDestroyBuild(){return false;}
}
