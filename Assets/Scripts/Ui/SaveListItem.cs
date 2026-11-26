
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

    //public Image backgroundImage;

    private Color _normalColor;
    private Color _highlightedColor;
    private Color _pressedColor;
    private Color _selectedColor;

    public Color selectedColor = new Color(0.7f, 0.8f, 1f);

    public void Awake()
    {
        _normalColor = button.colors.normalColor;
        _highlightedColor = button.colors.highlightedColor;
        _pressedColor = button.colors.pressedColor;
        _selectedColor = button.colors.selectedColor;
    }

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
        ColorBlock colors = button.colors;

        if (selected)
        {
            colors.normalColor = selectedColor;
            colors.selectedColor = selectedColor;
            colors.highlightedColor = selectedColor;
            colors.pressedColor = selectedColor;
        }
        else
        {
            colors.normalColor = _normalColor;
            colors.selectedColor = _selectedColor;
            colors.highlightedColor = _highlightedColor;
            colors.pressedColor = _pressedColor;
        }

        button.colors = colors;
    }
}
