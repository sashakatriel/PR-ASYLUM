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

    public override void Initialize()
    {
        if (gameController.gameState.sewerDoorOpened)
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

        if (gameController.gameState.hasSewerKey == true)
        {

            inGameUiLayer.ShowDialog("Люк открылся");

            if (animator != null)
            {
                animator.SetBool("isOpen", true);
            }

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
