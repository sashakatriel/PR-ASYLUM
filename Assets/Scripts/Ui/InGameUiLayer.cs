using UnityEngine;

public class InGameUiLayer : IUiLayer
{
    public override void Show()
    {
        base.Show();

        HideInGameMenu();
    }

    public override void Hide()
    {
        base.Hide();
    }

    public GameObject inGameMenu;

    void Start()
    {

    }

    public void ToggleInGameMenu()
    {
        if (inGameMenu.activeSelf)
        {
            HideInGameMenu();
        }
        else
        {
            ShowInGameMenu();
        }
    }

    public void ShowInGameMenu()
    {
        inGameMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        gameController.playerController.mouseLook = false;
    }

    public void HideInGameMenu()
    {
        inGameMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        gameController.playerController.mouseLook = true;
    }

    public void OnResumeButtonClick()
    {
        HideInGameMenu();
    }

    public void OnToMainMenuButtonClick()
    {
        uiController.ShowLayer(uiController.mainMenuUiLayer);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleInGameMenu();
        }
    }
}
