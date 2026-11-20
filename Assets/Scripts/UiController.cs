using UnityEngine;

public class UiController : MonoBehaviour
{

    public GameController gameController;

    public RectTransform uiLayersContainer;


    //public IUiLayer startupUiLayer = null;

    public IUiLayer mainMenuUiLayer = null;
    public IUiLayer inGameUiLayer = null;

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
                uiLayer.gameObject.SetActive(false);
            }
        }

        /*if (startupUiLayer != null)
        {
            ShowLayer(startupUiLayer);
        }*/
    }

    public void ShowLayer(IUiLayer uiLayer)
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
    }

    void Update()
    {

    }
}
