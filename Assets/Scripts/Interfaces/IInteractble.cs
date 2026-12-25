public interface IInteractable
{
    string GetName();
    bool GetLCM();
    bool GetDestroyBuild();

    void LeftClick();
    void RelaseLeftClick();

    void RightClick();
    void RelaseRightClick();
}
