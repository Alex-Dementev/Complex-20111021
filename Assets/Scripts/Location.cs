using UnityEngine;

public class LocationToRevive : MonoBehaviour
{
    public Transform TransformEmpty;
    public PlayerController PlayerController;
    public bool IsABase;
    public string BaseName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            PlayerController.BaseName = BaseName;
            Systems.LocationName?.Invoke(BaseName);
            if (IsABase)
                PlayerController.RevivePosition = TransformEmpty.position;
        }
    }

    private void OnDestroy()
    {
        if(!IsABase)
            return;
        PlayerController.RevivePosition = new Vector3(0, 0, 0);
    }

    public void InOut()
    {
        if(!IsABase)
            return;
        PlayerController.RevivePosition = TransformEmpty.position;
        Debug.Log("Сохранение позиции для возрождения!");
    }
}
