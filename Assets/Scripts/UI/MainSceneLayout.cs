using UnityEngine;
using UnityEngine.UI;

public class MainSceneLayout : MonoBehaviour
{
    [SerializeField] private HorizontalLayoutGroup _columns;
    [SerializeField] private CanvasScaler _scaler;
    [SerializeField] private RectTransform _shop;
    [SerializeField] private RectTransform _playPanel;
    [SerializeField] private RectTransform _boardArea;
    [SerializeField] private RectTransform _upgradeList;
    [SerializeField] private Transform _boardFrame;
    [SerializeField] private Camera _camera;

    private const float ShopHeightFraction = 0.58f;
    private static readonly Vector2 PortraitReference = new Vector2(600f, 1320f);

    private Vector2 _landscapeReference;
    private float _listHeight;
    private float _defaultZoom;
    private Bounds _boardBounds;
    private Vector2Int _screen;
    private Vector2 _canvasSize;
    private RectTransform _root;
    private readonly Vector3[] _corners = new Vector3[4];

    private void Awake()
    {
        _root = (RectTransform)transform;
        _landscapeReference = _scaler.referenceResolution;
        _listHeight = _upgradeList.rect.height;
        _defaultZoom = _camera.orthographicSize;

        var renderers = _boardFrame.GetComponentsInChildren<Renderer>();
        _boardBounds = renderers[0].bounds;
        foreach (var part in renderers)
            _boardBounds.Encapsulate(part.bounds);
    }

    private void LateUpdate()
    {
        var screen = new Vector2Int(Screen.width, Screen.height);
        var canvasSize = _root.rect.size;
        if (screen == _screen && canvasSize == _canvasSize) return;
        _screen = screen;
        _canvasSize = canvasSize;

        bool stacked = screen.x <= screen.y;
        _scaler.referenceResolution = stacked ? PortraitReference : _landscapeReference;
        _scaler.screenMatchMode = stacked ? CanvasScaler.ScreenMatchMode.Expand
            : CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        _columns.enabled = !stacked;
        if (stacked)
        {
            Stretch(_shop, 0f, ShopHeightFraction);
            Stretch(_playPanel, ShopHeightFraction, 1f);
        }

        // Keep the header, tabs and purchase controls at their authored sizes.
        float listHeight = stacked
            ? Mathf.Max(0f, _listHeight + canvasSize.y * ShopHeightFraction - _landscapeReference.y)
            : _listHeight;
        _upgradeList.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, listHeight);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_root);
        FitCamera();
    }

    private static void Stretch(RectTransform panel, float bottom, float top)
    {
        panel.anchorMin = new Vector2(0f, bottom);
        panel.anchorMax = new Vector2(1f, top);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
    }

    private void FitCamera()
    {
        // This scene uses an overlay canvas and an orthographic camera looking along X.
        _boardArea.GetWorldCorners(_corners);
        Vector2 available = _corners[2] - _corners[0];
        if (available.x <= 0f || available.y <= 0f) return;

        const float padding = 1.06f;
        float unitsPerPixel = Mathf.Max(_boardBounds.size.z / available.x, _boardBounds.size.y / available.y);
        _camera.orthographicSize = Mathf.Max(_defaultZoom, unitsPerPixel * _camera.pixelHeight * 0.5f * padding);

        Vector3 target = (_corners[0] + _corners[2]) * 0.5f;
        target.z = _camera.WorldToScreenPoint(_boardBounds.center).z;
        _camera.transform.position += _boardBounds.center - _camera.ScreenToWorldPoint(target);
    }
}
