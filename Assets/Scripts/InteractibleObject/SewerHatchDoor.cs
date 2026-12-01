using UnityEngine;

public class SewerHatchDoor : Door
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

        if (gameController.gameState.hasSewerKey == true)
        {

            inGameUiLayer.ShowDialog("Люк открылся");
            gameController.gameState.sewerDoorOpened = true;
            base.Use();
        }
        else
        {
            inGameUiLayer.ShowDialog("Заперто");
        }
    }
}
