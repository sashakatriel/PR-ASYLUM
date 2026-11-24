
using UnityEngine;

public class WaterAnimation : MonoBehaviour
{
    public Renderer targetRenderer;

    [Header("Main Texture")]
    public Vector2 textureSpeed = new Vector2(0.02f, 0.02f);

    [Header("Normal Map")]
    public Vector2 normalSpeed = new Vector2(-0.01f, 0.03f);

    private Material _material;

    private Vector2 _textureOffset;
    private Vector2 _normalOffset;

    void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        _material = targetRenderer.material;
    }

    void Update()
    {
        _textureOffset += textureSpeed * Time.deltaTime;
        _normalOffset += normalSpeed * Time.deltaTime;

        _material.SetTextureOffset("_MainTex", _textureOffset);
        _material.SetTextureOffset("_BumpMap", _normalOffset);
    }
}
