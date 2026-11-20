using UnityEngine;

public class IUiLayer : MonoBehaviour
{

    public UiController uiController;
    public GameController gameController;

    public void Initialize(UiController uiController)
    {
        this.uiController = uiController;
        gameController = this.uiController.gameController;
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

}
