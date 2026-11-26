using UnityEngine;

public class GateKeyItem : IBaseInteractibleObject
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

        inGameUiLayer.ShowDialog("Найден ключ от главных ворот лечебницы!");

        gameController.gameState.hasGateKey = true;

        this.enabled = false;

        Destroy(gameObject);
    }
}
