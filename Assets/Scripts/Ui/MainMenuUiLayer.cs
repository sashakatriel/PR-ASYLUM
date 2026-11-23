using UnityEngine;

public class MainMenuUiLayer : IUiLayer
{
    public override void Show()
    {
        base.Show();
        //gameController.musicBackground.Play();
    }

    public override void Hide()
    {
        base.Hide();
        //gameController.musicBackground.Stop();
    }

    void Start()
    {

    }

    void Update()
    {

    }

    public void OnPlayButtonClick()
    {
        uiController.ShowLayer(uiController.inGameUiLayer);
        gameController.StartGame();
    }

    public void OnExitButtonClick()
    {
        Application.Quit();
    }
}
