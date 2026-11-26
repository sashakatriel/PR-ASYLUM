using UnityEngine;

public class Door : IBaseInteractibleObject
{

    public Animator animator;

    void Start()
    {

    }

    void Update()
    {

    }

    public override void Use()
    {
        //base.Use();

        //var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        //inGameUiLayer.ShowDialog("Вау, это же палки из Half-Life!\n ЛКМ - использовать монтировку ");

        this.enabled = false;


    }
}
