using UnityEngine;

public class Up : MonoBehaviour, IInteractable
{
    public GameObject UpPosition;



    public void LeftClick()
    {
        if(PlayerController.Instance.SitPositionObject != null)
        {
            PlayerController.Instance.SitPositionObject = UpPosition;
            PlayerController.Instance.SitID = -2;
            PlayerController.Instance.StartSitAnimation();
        }
    }

    public void RightClick(){}

    public string GetName()
    {
        if(PlayerController.Instance.SitPositionObject != null)
            return "Встать";
        else
            return "null";
    }

    public bool GetLCM()
    {
        return PlayerController.Instance.SitPositionObject != null;
    }

    public bool GetDestroyBuild(){return false;}
}
