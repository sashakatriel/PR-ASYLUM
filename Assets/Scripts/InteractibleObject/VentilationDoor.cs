using UnityEngine;

public class VentialiomDoor : Door
{
    void Start()
    {

    }

    void Update()
    {

    }


    public override void Initialize()
    {
        if (gameController.gameState.ventilationDoorOpened)
        {
            if (animator != null)
            {
                animator.SetBool("isOpen", true);
                animator.Play("Opened", 0, 0);
            }
            this.enabled = false;
        }

        base.Initialize();
    }

    public override void Use()
    {
        //base.Use();


        var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

        inGameUiLayer.ShowDialog("Найден проход в закрытую комнату");

        if (animator != null)
        {
            animator.SetBool("isOpen", true);
        }

        gameController.gameState.ventilationDoorOpened = true;

        this.enabled = false;

        base.Use();
    }
}
