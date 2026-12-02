using UnityEngine;

public class SavableObject : MonoBehaviour
{
    public IBaseInteractibleObject[] baseInteractibleObjects;

    void Awake()
    {
        baseInteractibleObjects = GetComponentsInChildren<IBaseInteractibleObject>();
    }

    void Start()
    {

    }

    public void Initialize()
    {
        for (int i = 0; i < baseInteractibleObjects.Length; i++)
        {
            baseInteractibleObjects[i].Initialize();
        }
    }

    void Update()
    {

    }
}
