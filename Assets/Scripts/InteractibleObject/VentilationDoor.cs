using UnityEngine;

public class VentialiomDoor : Door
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

        if (message != "")
        {
            var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

            inGameUiLayer.ShowDialog(message);

        }
        gameController.gameState.ventilationDoorOpened = true;
        this.enabled = false;


    }
}
