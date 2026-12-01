using UnityEngine;

public class CrowbarItem : IBaseInteractibleObject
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

        inGameUiLayer.ShowDialog("Вау, это же палки из Half-Life!\n ЛКМ - использовать монтировку ");

        //gameController.gameState.hasCrowbar = true;

        //gameController.playerController.ToggleTorch();
        //gameController.playerController.SwitchWeapon();

        this.enabled = false;

        base.Use();

        Destroy(gameObject);

    }
}
