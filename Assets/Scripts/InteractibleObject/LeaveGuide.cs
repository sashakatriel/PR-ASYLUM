using UnityEngine;

public class LeaveGuide : IBaseInteractibleObject
{
    void Start()
    {

    }

    void Update()
    {

    }

    public override void Use()
    {
        //base.Use();

        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        inGameUiLayer.ShowDialog("Похоже выход надо искать под землей");

        base.Use();

    }
}
