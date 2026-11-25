using UnityEngine;

public class LoadGameLayer : IUiLayer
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

    public void OnSelectItem()
    {

    }

    public void OnLoadSelectedItemButton()
    {

    }

    public void OnBackButton()
    {
        Hide();
    }

    void Update()
    {

    }
}
