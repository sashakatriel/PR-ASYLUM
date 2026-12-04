using UnityEngine;

public class LeaveGuide : IBaseInteractibleObject
{
    public Texture2D noteImage;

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

        inGameUiLayer.ShowImageNote(noteImage, "Похоже выход надо искать под землей");

        //inGameUiLayer.ShowDialog("Похоже выход надо искать под землей");

        base.Use();

    }
}
