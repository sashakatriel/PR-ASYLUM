using UnityEngine;

public class LockedDoor : IBaseInteractibleObject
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

        inGameUiLayer.ShowDialog("Заперто");

        base.Use();

    }
}
