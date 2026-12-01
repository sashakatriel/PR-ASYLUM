using UnityEngine;
using System.Collections;

using TMPro;

using UnityEngine.UI;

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

    [Header("Info")]
    public GameObject infoBar;
    public float infoShowTime = 1.111f;
    public TMP_Text infoLabel;
    public float fadeDuration = 0.333f;

    private Coroutine _infoCoroutine;

    void Awake()
    {
        gameController = FindAnyObjectByType<GameController>();
    }

    public void ShowInfo(string text)
    {
        if (!gameObject.activeSelf)
            return;

        infoLabel.text = text;

        if (_infoCoroutine != null)
            StopCoroutine(_infoCoroutine);

        _infoCoroutine = StartCoroutine(
            UpdateInfoCoroutine()
        );
    }

    private IEnumerator UpdateInfoCoroutine()
    {
        float elapsed = 0f;

        infoBar.SetActive(true);

        Color transparent = Color.white;
        transparent.a = 0;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (fadeDuration);

            infoLabel.color = Color.Lerp(
                transparent,
                Color.white,
                t
            );

            yield return null;
        }

        elapsed = -infoShowTime;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (fadeDuration);

            infoLabel.color = Color.Lerp(
                Color.white,
                transparent,
                t
            );

            yield return null;
        }

        infoLabel.color = transparent;
        infoLabel.text = "";
        infoBar.SetActive(false);
        _infoCoroutine = null;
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
        if (!dialogMode)
        {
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
