using UnityEngine;

public class WheelsRemove : MonoBehaviour, IInteractable
{
    public bool WheelDisabled;
    public WheelCollider WheelCollider;
    public MeshRenderer WheelRender;
    public Transform WheelTransform;
    public float WheelRadius;

    private float removeDelay = -1;
    private bool WheelNormalizeSize;



    public void LeftClick()
    {
        if(WheelDisabled == false)
            removeDelay = 0;
        else
        {
            WheelNormalizeSize = true;
            WheelDisabled = false;
        }
    }
    public void RelaseLeftClick()
    {
        removeDelay = -1;
    }


    public void RightClick(){}
    public void RelaseRightClick(){}

    public string GetName()
    {
        if(WheelDisabled)
            return "Поставить";
        else
            return "holdКолесо";
    }

    public bool GetLCM(){return true;}
    public bool GetDestroyBuild(){return false;}


    void Update()
    {
        if(removeDelay >= -0.1f)
        {
            removeDelay += Time.deltaTime;

            if(removeDelay >= 0.5f)
            {
                WheelRender.enabled = false;
                WheelDisabled = true;
                WheelCollider.radius = 0;
                WheelTransform.localPosition = WheelTransform.localPosition + Vector3.forward;
                removeDelay = -1;
            }
        }

        if(WheelNormalizeSize)
        {
            if(WheelCollider.radius == WheelRadius)
            {
                WheelNormalizeSize = false;
                WheelRender.enabled = true;
            }
            else
            {
                WheelCollider.radius = Mathf.MoveTowards(WheelCollider.radius, WheelRadius, Time.deltaTime * 0.005f);
            }
        }
    }
}
