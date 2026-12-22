using UnityEngine;

public class InputToCar : MonoBehaviour, IInteractable
{
    public bool isBack;
    public bool isLight;
    public bool isEngine;
    public bool isStop;

    public Animator Animator;

    public CarPhysics CarPhysics;
    public Controls Controls;

    private bool Back;
    private bool Light;
    private bool Engine;
    private bool Stop;




    public void LeftClick()
    {
        if(isLight)
        {
            Light = !Light;
            Controls.isLight = Light;

            if(!Light)
                Animator.CrossFade("on", 0.2f);
            else
                Animator.CrossFade("off", 0.2f);
        }
        else if(isEngine)
        {
            Engine = !Engine;
            CarPhysics.Engine = Engine;

            if(!Engine)
                Animator.CrossFade("on", 0.2f);
            else
                Animator.CrossFade("off", 0.2f);
        }
        else if(isBack)
        {
            Back = !Back;
            CarPhysics.BackVelosity = Back;

            if(!Back)
                Animator.CrossFade("Forward", 0.2f);
            else
                Animator.CrossFade("Back", 0.2f);
        }
        else if(isStop)
        {
            Stop = !Stop;
            CarPhysics.Stop = Stop;

            if(!Stop)
                Animator.CrossFade("off", 0.2f);
            else
                Animator.CrossFade("on", 0.2f);
        }

        if(!Controls.isLight || !CarPhysics.Engine)
            Controls.Light.SetActive(false);
        else
            Controls.Light.SetActive(true);
    }


    public void RightClick(){}

    public string GetName()
    {
        if(isBack)
        {
            if(Back)
                return "Включить переднюю";
            else
                return "Включить заднюю";
        }
        else if(isEngine)
        {
            if(Engine)
                return "Отключить двигатель";
            else
                return "Запустить двигатель";
        }
        else if(isLight)
        {
            if(Light)
                return "Выключить фары";
            else
                return "Включить фары";
        }
        else if(isStop)
        {
            if(Stop)
                return "Убрать с ручника";
            else
                return "Поставить на ручник";
        }

        return "null";
    }

    public bool GetLCM()
    {
        return true;
    }

    public bool GetDestroyBuild(){return false;}
}
