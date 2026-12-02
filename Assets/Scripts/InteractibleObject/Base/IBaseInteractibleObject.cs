using UnityEngine;

public class IBaseInteractibleObject : MonoBehaviour
{
    public GameController gameController;

    public string objectName = "Объект";
    public string actionName = "Взять предмет";

    public string useMessage = "";
    public AudioClipEffect useAudioClipEffect;

    public void Awake()
    {
        gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    public virtual void Initialize()
    {
       
    }

    public string ActionToString()
    {
        return actionName + ": " + objectName;
    }

    /*public virtual void Action()
    {
        (gameController.uiController.inGameUiLayer as InGameUiLayer).UpdateActionStatusBar(ActionToString(), true);
    }*/

    public virtual void Use()
    {
        gameController.PlayAudioClipEffect(useAudioClipEffect);
    }
}
