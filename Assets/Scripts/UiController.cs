using UnityEngine;
using System.Collections;

public class UiController : MonoBehaviour
{

    public GameController gameController;

    public RectTransform uiLayersContainer;

    public FadeOverlayUiLayer fadeOverlayUiLayer;

    public IUiLayer startupUiLayer = null;

    public IUiLayer mainMenuUiLayer = null;
    public IUiLayer inGameUiLayer = null;
    public IUiLayer loadGameLayer = null;

    private IUiLayer _currentUiLayer = null;

    void Awake()
    {
        gameController = FindAnyObjectByType<GameController>();
    }

    public void Initialize()
    {
        for (int i = 0; i < uiLayersContainer.childCount; i++)
        {
            IUiLayer uiLayer = uiLayersContainer.GetChild(i).GetComponent<IUiLayer>();
            if (uiLayer != null)
            {
                uiLayer.Initialize(this);
                if (startupUiLayer != uiLayer)
                {
                    uiLayer.gameObject.SetActive(false);
                }
            }
        }

        /*if (startupUiLayer != null)
        {
            ShowLayer(startupUiLayer);
        }*/
    }

    /*public void ShowLayer(IUiLayer uiLayer)
    {
        if (_currentUiLayer != null)
        {
            _currentUiLayer.Hide();
        }

        _currentUiLayer = uiLayer;

        if (_currentUiLayer != null)
        {
            _currentUiLayer.Show();
        }
    }*/

    public void ShowLayer(IUiLayer uiLayer, bool dialogMode = false)
    {
        if (!dialogMode){
            StartCoroutine(ShowLayerRoutine(uiLayer));
        }
        else
        {
            uiLayer.Show();
        }
    }

    private IEnumerator ShowLayerRoutine(IUiLayer uiLayer)
    {
        // Затемняем экран
        yield return fadeOverlayUiLayer.FadeOut();

        // Переключаем слои
        if (_currentUiLayer != null)
            _currentUiLayer.Hide();

        _currentUiLayer = uiLayer;

        if (_currentUiLayer != null)
            _currentUiLayer.Show();

        // Возвращаем изображение
        yield return fadeOverlayUiLayer.FadeIn();
    }

    void Update()
    {

    }
}
