using UnityEngine;

public class SewerMapGuide : IBaseInteractibleObject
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

        inGameUiLayer.ShowImageNote(noteImage, "Похоже на карту");

        //inGameUiLayer.ShowDialog("Похоже на карту");

        base.Use();

    }
}
