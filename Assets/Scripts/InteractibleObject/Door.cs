using UnityEngine;

public class Door : IBaseInteractibleObject
{
    //public string message = "";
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

        /*if (message != "")
        {
            var inGameUiLayer = (gameController.uiController.inGameUiLayer as InGameUiLayer);

            inGameUiLayer.ShowDialog(message);

        }*/

        base.Use();

        this.enabled = false;
    }
}
