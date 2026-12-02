using UnityEngine;

public class SewerKeyItem : IBaseInteractibleObject
{

    void Start()
    {

    }

    void Update()
    {

    }

    public override void Initialize()
    {
        if (gameController.gameState.hasSewerKey)
        {
            Destroy(gameObject);
        }

        base.Initialize();
    }

    public override void Use()
    {
        //base.Use();

        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        inGameUiLayer.ShowDialog("Найден ключ от канализационного люка!");

        gameController.gameState.hasSewerKey = true;

        this.enabled = false;

        base.Use();

        Destroy(gameObject);
    }
}
