using UnityEngine;
using UnityEngine.UI;

public class MainSceneLayout : MonoBehaviour
{
    public enum LayoutMode { Wide, Standard, Compact, Mobile }

    [SerializeField] private LayoutElement _shopWidth;
    [SerializeField] private RectTransform _boardArea;
    [SerializeField] private GridLayoutGroup _powerUpCards;
    [SerializeField] private Transform _boardFrame;
    [SerializeField] private Camera _camera;

    private const float BoardPadding = 1.06f;
    private const float StandardShopPixels = 500f;
    private const float CompactShopPixels = 336f;
    private const float ShopShareLimit = 0.45f;
    private readonly Vector3[] _corners = new Vector3[4];
    private Bounds _boardBounds;
    private Canvas _canvas;
    private RectTransform _root;
    private Vector2 _lastSize;
    private float _lastScale;

    private void Awake()
    {
        _root = (RectTransform)transform;
        _canvas = GetComponentInParent<Canvas>().rootCanvas;
        var parts = _boardFrame.GetComponentsInChildren<Renderer>();
        _boardBounds = parts[0].bounds;
        foreach (var part in parts) _boardBounds.Encapsulate(part.bounds);
    }

    private static LayoutMode DesktopMode(float width, float height)
    {
        // Match the measured legacy rail threshold and reserve 55% for the board.
        float wideWidth = Mathf.Max(1856.632f * height / 1080f, (336f + 264f) / ShopShareLimit);
        if (width >= Mathf.Ceil(wideWidth)) return LayoutMode.Wide;
        return width >= Mathf.Ceil(StandardShopPixels / ShopShareLimit) ? LayoutMode.Standard : LayoutMode.Compact;
    }

    private void LateUpdate()
    {
        Vector2 size = _root.rect.size;
        float scale = _canvas.scaleFactor;
        if (size == _lastSize && scale == _lastScale) return;
        _lastSize = size;
        _lastScale = scale;
        var mode = DesktopMode(size.x * scale, size.y * scale);
        float shopPixels = mode == LayoutMode.Compact ? CompactShopPixels : StandardShopPixels;
        float width = Mathf.Min(shopPixels / scale, size.x * ShopShareLimit);
        _shopWidth.minWidth = _shopWidth.preferredWidth = width;
        LayoutRebuilder.ForceRebuildLayoutImmediate(_root);
        float innerWidth = ((RectTransform)_powerUpCards.transform).rect.width - _powerUpCards.padding.horizontal;
        _powerUpCards.cellSize = new Vector2(Mathf.Max(0f, innerWidth), _powerUpCards.cellSize.y);
        FitCamera();
    }

    private void FitCamera()
    {
        _boardArea.GetWorldCorners(_corners);
        Vector2 available = _corners[2] - _corners[0];
        if (available.x <= 0f || available.y <= 0f) return;
        float unitsPerPixel = Mathf.Max(_boardBounds.size.z / available.x, _boardBounds.size.y / available.y);
        _camera.orthographicSize = unitsPerPixel * _camera.pixelHeight * 0.5f * BoardPadding;
        Vector3 target = (_corners[0] + _corners[2]) * 0.5f;
        target.z = _camera.WorldToScreenPoint(_boardBounds.center).z;
        _camera.transform.position += _boardBounds.center - _camera.ScreenToWorldPoint(target);
    }
}
