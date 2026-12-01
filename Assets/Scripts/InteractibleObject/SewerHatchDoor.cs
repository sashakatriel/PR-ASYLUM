using UnityEngine;

public class SewerHatchDoor : Door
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

        if (gameController.gameState.hasSewerKey == true)
        {

            inGameUiLayer.ShowDialog("Люк открылся");
            gameController.gameState.sewerDoorOpened = true;
            base.Use();
        }
        else
        {
            gameController.PlayAudioClipEffect(lockedAudioClipEffect);
            inGameUiLayer.ShowDialog("Заперто");
        }
    }
}
