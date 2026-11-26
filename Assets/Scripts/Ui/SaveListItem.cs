
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class SaveListItem : MonoBehaviour
{
    public Button button;
    public TMP_Text filenameText;
    //public TMP_Text dateText;

    public string filename = ""; // тут путь

    private int _index;
    private LoadGameLayer _parent;

    public Image backgroundImage;

    public Color normalColor = Color.white;
    public Color selectedColor = new Color(0.7f, 0.8f, 1f);

    public void Initialize(
        LoadGameLayer parent,
        string filename,
        int index)
    {
        _parent = parent;
        _index = index;

        this.filename = filename;

        filenameText.text = Path.GetFileNameWithoutExtension(filename);

       // dateText.text = File.GetLastWriteTime(filename)
       //     .ToString("dd.MM.yyyy HH:mm");

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            _parent.OnSelectItem(this);
        });
    }

    public void SetSelected(bool selected)
    {
        backgroundImage.color = selected
            ? selectedColor
            : normalColor;
    }
}
