using UnityEngine;

public class TorchFlashlightItem : IBaseInteractibleObject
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

        inGameUiLayer.ShowDialog("О боже, это же фонарик! Невероятно!\n F - использовать фонарик ");

        gameController.gameState.hasTorch = true;

        gameController.playerController.ToggleTorch();

        this.enabled = false;

        base.Use();

        Destroy(gameObject);

    }
}
