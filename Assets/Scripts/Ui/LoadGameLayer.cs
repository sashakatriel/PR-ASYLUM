using UnityEngine;
using UnityEngine.UI;

using System.IO;

public class LoadGameLayer : IUiLayer
{
    public Button loadGameButton;

    public Transform saveListContainer;
    public SaveListItem saveListItemPrefab;

    //string[] _filenames;
    //int _selectedFilename = -1;

    //SaveListItem[] _saveItems;
    //int _selectedSaveItem = -1;

    SaveListItem _selectedSaveItem = null;

    public override void Show()
    {
        base.Show();
        //gameController.musicBackground.Play();
        loadGameButton.interactable = false;

        //_selectedSaveItem = -1;

        _selectedSaveItem = null;

        RefreshSaveList();
    }

    private void RefreshSaveList()
    {
        if (!Directory.Exists("Saves"))
        {
            Directory.CreateDirectory("Saves");
        }

        string[] filenames = Directory.GetFiles("Saves", "*.save");

        System.Array.Sort(filenames, (a, b) =>
            File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a))
        );

        foreach (Transform child in saveListContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < filenames.Length; i++)
        {
            SaveListItem item = Instantiate(
                saveListItemPrefab,
                saveListContainer
            );

            item.Initialize(this, filenames[i], i);
        }
    }

    public override void Hide()
    {
        base.Hide();
        //gameController.musicBackground.Stop();
    }

    void Start()
    {

    }

    public void OnSelectItem(SaveListItem selectedSaveItem)
    {
        if (_selectedSaveItem != null)
            _selectedSaveItem.SetSelected(false);

        _selectedSaveItem = selectedSaveItem;

        _selectedSaveItem.SetSelected(true);

        loadGameButton.interactable = true;
    }

    public void OnLoadSelectedItemButton()
    {
        if (_selectedSaveItem == null)
            return;

        GameState gameState =
            gameController.LoadGame(_selectedSaveItem.filename);

        if (gameState == null)
            return;

        uiController.ShowLayer(uiController.inGameUiLayer);
        gameController.StartGame(gameState);
        Hide();
    }

    public void OnBackButton()
    {
        Hide();
    }

    void Update()
    {

    }
}
