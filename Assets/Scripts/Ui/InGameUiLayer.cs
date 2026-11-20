using UnityEngine;

public class InGameUiLayer : IUiLayer
{
    public override void Show()
    {
        base.Show();

        inGameMenu.SetActive(false);
    }

    public override void Hide()
    {
        base.Hide();
    }

    public GameObject inGameMenu;

    void Start()
    {

    }

    public void OnResumeButtonClick()
    {
        inGameMenu.SetActive(false);
    }

    public void OnToMainMenuButtonClick()
    {
        uiController.ShowLayer(uiController.mainMenuUiLayer);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            inGameMenu.SetActive(!inGameMenu.activeSelf);
        }
    }
}
