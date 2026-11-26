using UnityEngine;
using UnityEngine.UI;

using System.Linq;

using System.IO;

public class MainMenuUiLayer : IUiLayer
{
    public Button continueButton;

    public override void Show()
    {
        base.Show();
        //gameController.musicBackground.Play();

        if (!Directory.Exists("Saves"))
        {
            Directory.CreateDirectory("Saves");
        }

        string[] filenames = Directory.GetFiles("Saves", "*.save");

        continueButton.interactable = filenames.Length > 0;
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

    public void OnContinueButtonClick()
    {
        //uiController.ShowLayer(uiController.inGameUiLayer);
        //gameController.StartGame(new GameState());

        if (!Directory.Exists("Saves"))
        {
            Directory.CreateDirectory("Saves");
        }

        string[] filenames = Directory.GetFiles("Saves", "*.save");

        if (filenames.Length == 0)
            return;

        string latestSaveFilename = filenames
            .OrderByDescending(File.GetLastWriteTime)
            .First();

        //Debug.Log("OnContinueButtonClick path '" + latestSaveFilename + "'");

        GameState gameState = gameController.LoadGame(latestSaveFilename);
        if (gameState != null)
        {
            uiController.ShowLayer(uiController.inGameUiLayer);
            gameController.StartGame(gameState);
        }
    }

    public void OnNewGameButtonClick()
    {
        uiController.ShowLayer(uiController.inGameUiLayer);
        gameController.StartGame(new GameState());
    }

    public void OnLoadGameButtonClick()
    {
        uiController.ShowLayer(uiController.loadGameLayer, true);
    }

    public void OnExitButtonClick()
    {
        Application.Quit();
    }
}
