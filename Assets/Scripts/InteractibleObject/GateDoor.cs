using UnityEngine;

public class GateDoor : Door
{
    public AudioClipEffect lockedAudioClipEffect;
    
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

            inGameUiLayer.ShowDialog("Ворота открылись");

            //gameController.uiController.ShowInfo("ИГРА ПРОЙДЕНА");

            //gameController.uiController.ShowLayer(gameController.uiController.mainMenuUiLayer);

            (gameController.uiController.inGameUiLayer as InGameUiLayer).ShowGameEndScreen();

            base.Use();
        }
        else
        {
            gameController.PlayAudioClipEffect(lockedAudioClipEffect);
            inGameUiLayer.ShowDialog("Заперто");
        }
    }
}
