using UnityEngine;
using UnityEngine.UI;

public class ChangeButtery : MonoBehaviour
{
    public Image ButteryImage;
    public Text ButteryText;
    public Animator ChangeButteryAnimator;
    private AllID AllID;



    void Start()
    {
        AllID = InventorySlots.Instance.AllID;
    }

    void Update()
    {
        
    }
}
