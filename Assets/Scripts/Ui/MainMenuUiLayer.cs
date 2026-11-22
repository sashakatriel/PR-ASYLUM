using UnityEngine;

public class MainMenuUiLayer : IUiLayer
{
    public override void Show()
    {
        base.Show();
    }

    public override void Hide()
    {
        base.Hide();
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
