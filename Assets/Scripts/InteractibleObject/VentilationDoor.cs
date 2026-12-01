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


        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        inGameUiLayer.ShowDialog("Найден проход в закрытую комнату");


        gameController.gameState.ventilationDoorOpened = true;
        this.enabled = false;

        base.Use();
    }
}
