using UnityEngine;

public class GateKeyItem : IBaseInteractibleObject
{

    void Start()
    {

    }

    void Update()
    {

    }

    public override void Initialize()
    {
        if (gameController.gameState.hasGateKey)
        {
            Destroy(gameObject);
        }

        base.Initialize();
    }

    public override void Use()
    {
        //base.Use();

        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        inGameUiLayer.ShowDialog("Найден ключ!");

        gameController.gameState.hasGateKey = true;

        this.enabled = false;

        base.Use();

        Destroy(gameObject);
    }
}
