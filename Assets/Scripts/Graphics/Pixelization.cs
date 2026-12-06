using UnityEngine;

public class Pixelization : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RenderTexture renderTexture;

    [Header("Graphics Settings")]
    [Range(1, 50)]
    [SerializeField] private int _pixelizationFactor = 1;

    public int pixelizationFactor
    {
        get => _pixelizationFactor;
        set
        {
            int clampedValue = Mathf.Clamp(value, 1, 50);
            if (_pixelizationFactor == clampedValue) return;

            _pixelizationFactor = clampedValue;
            ApplyPixelization(); 
        }
    }

    [SerializeField] private bool _pixelizationEnabled = true;
    public bool pixelizationEnabled
    {
        get => _pixelizationEnabled;
        set
        {
            if (_pixelizationEnabled == value) return;
            _pixelizationEnabled = value;
            ApplyPixelization();
        }
    }

    [SerializeField] private FilterMode _filterMode = FilterMode.Point;
    public FilterMode filterMode
    {
        get => _filterMode;
        set
        {
            if (_filterMode == value) return;
            _filterMode = value;
            RenderGraphics();
        }
    }

    private int referenceWidth = 1920;
    private int referenceHeight = 1080;

    private int currentScreenWidth;
    private int currentScreenHeight;

    private int renderWidth;
    private int renderHeight;

    private void Start()
    {
        currentScreenWidth = Screen.width;
        currentScreenHeight = Screen.height;

        ApplyPixelization();
    }

    private void Update()
    {
        if (currentScreenWidth != Screen.width || currentScreenHeight != Screen.height)
        {
            currentScreenWidth = Screen.width;
            currentScreenHeight = Screen.height;

            ApplyPixelization();
        }
    }

    private void OnValidate()
    {
        _pixelizationFactor = Mathf.Clamp(_pixelizationFactor, 1, 50);

        if (Application.isPlaying)
        {
            ApplyPixelization();
        }
    }

    private void ApplyPixelization()
    {
        if (renderTexture == null)
            return;

        if (_pixelizationEnabled)
        {
            float aspect = (float)referenceWidth / referenceHeight;
            float screenAspect = (float)Screen.width / Screen.height;

            int basePixelWidth = Mathf.Max(1, referenceWidth / _pixelizationFactor);
            int basePixelHeight = Mathf.Max(1, referenceHeight / _pixelizationFactor);

            float scaleFactor = (float)Screen.height / referenceHeight;

            renderWidth = Mathf.Max(1, Mathf.RoundToInt(basePixelWidth * scaleFactor));
            renderHeight = Mathf.Max(1, Mathf.RoundToInt(basePixelHeight * scaleFactor));

            if (Mathf.Abs(screenAspect - aspect) > 0.01f)
            {
                if (screenAspect > aspect)
                {
                    renderWidth = Mathf.Max(1, Mathf.RoundToInt(renderHeight * screenAspect));
                }
                else
                {
                    renderHeight = Mathf.Max(1, Mathf.RoundToInt(renderWidth / screenAspect));
                }
            }
        }
        else
        {
            renderWidth = Screen.width;
            renderHeight = Screen.height;
        }

        RenderGraphics();
    }

    private void RenderGraphics()
    {
        if (renderTexture.width == renderWidth &&
            renderTexture.height == renderHeight &&
            renderTexture.filterMode == _filterMode)
        {
            return;
        }

        if (renderTexture.IsCreated())
        {
            renderTexture.Release();
        }

        renderTexture.width = renderWidth;
        renderTexture.height = renderHeight;

        renderTexture.filterMode = _filterMode;
        renderTexture.wrapMode = TextureWrapMode.Clamp;

        renderTexture.Create();
    }

    public void SetPixelization(bool enabled) => pixelizationEnabled = enabled;
    public void SetPixelizationFactor(int factor) => pixelizationFactor = factor;
    public void SetFilterMode(FilterMode mode) => filterMode = mode;
}