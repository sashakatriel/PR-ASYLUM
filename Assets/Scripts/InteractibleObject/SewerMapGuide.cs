using UnityEngine;

public class SewerMapGuide : IBaseInteractibleObject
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

        inGameUiLayer.ShowDialog("Похоже на карту");

        base.Use();

    }
}
