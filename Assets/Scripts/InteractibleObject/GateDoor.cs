using UnityEngine;

public class GateDoor : Door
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

        if (gameController.gameState.hasGateKey == true)
        {

            inGameUiLayer.ShowDialog("Главные ворота открылись");

            base.Use();
        }
        else
        {
            inGameUiLayer.ShowDialog("Заперто");
        }
    }
}
