using UnityEngine;

public class GameController : MonoBehaviour
{

    public UiController uiController;

    void Awake()
    {
        uiController = FindAnyObjectByType<UiController>();
    }

    void Start()
    {
        uiController.Initialize();
        
        uiController.ShowLayer(uiController.mainMenuUiLayer);
    }

    void Update()
    {

    }
}
