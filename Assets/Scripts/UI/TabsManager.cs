using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TabsManager : MonoBehaviour
{
    [SerializeField] private GameObject[] _tabs;
    [SerializeField] private Image[] _tabButtons;
    [SerializeField] private Sprite _inactiveTabBG, _activeTabBG;
    [SerializeField] private Vector2 _inactiveTabSize, _activeTabSize;

    [Header("States")]
    [SerializeField] private Color _activeTabColor = new Color(0.306f, 0.329f, 0.361f, 1f);
    [SerializeField] private Color _inactiveTabColor = new Color(0.231f, 0.243f, 0.263f, 1f);
    [SerializeField] private Color _activeTextColor = Color.white;
    [SerializeField] private Color _inactiveTextColor = new Color(0.722f, 0.745f, 0.780f, 1f);
    [SerializeField] private Color _indicatorColor = new Color(0.961f, 0.725f, 0.259f, 1f);
    [SerializeField] private int _defaultTab;

    private GameObject[] _indicators;
    private TMP_Text[] _labels;

    private void Awake()
    {
        int count = _tabButtons.Length;
        _indicators = new GameObject[count];
        _labels = new TMP_Text[count];

        for (int i = 0; i < count; i++)
        {
            if (_tabButtons[i] == null) continue;

            _labels[i] = _tabButtons[i].GetComponentInChildren<TMP_Text>(true);

            var indicator = _tabButtons[i].transform.Find("Active Indicator");
            if (indicator == null)
            {
                var indicatorObject = new GameObject("Active Indicator", typeof(RectTransform), typeof(Image));
                indicatorObject.transform.SetParent(_tabButtons[i].transform, false);
                indicator = indicatorObject.transform;
            }

            _indicators[i] = indicator.gameObject;
            if (indicator is RectTransform rect)
            {
                rect.anchorMin = new Vector2(0f, 0f);
                rect.anchorMax = new Vector2(1f, 0f);
                rect.pivot = new Vector2(0.5f, 0f);
                rect.offsetMin = new Vector2(12f, 0f);
                rect.offsetMax = new Vector2(-12f, 3f);
            }

            var indicatorImage = indicator.GetComponent<Image>();
            if (indicatorImage == null)
            {
                indicatorImage = indicator.gameObject.AddComponent<Image>();
            }

            // A plain horizontal bar, not a stretched icon sprite.
            indicatorImage.sprite = null;
            indicatorImage.type = Image.Type.Simple;
            indicatorImage.preserveAspect = false;
            indicatorImage.color = _indicatorColor;
            indicatorImage.raycastTarget = false;
        }
    }

    private void Start()
    {
        SwitchToTab(_defaultTab);
    }

    public void SwitchToTab(int tabID)
    {
        for (int i = 0; i < _tabs.Length; i++)
        {
            bool isActive = i == tabID;

            _tabs[i].SetActive(isActive);
            _tabButtons[i].sprite = isActive ? _activeTabBG : _inactiveTabBG;
            _tabButtons[i].color = isActive ? _activeTabColor : _inactiveTabColor;

            if (_labels != null && _labels[i] != null)
            {
                _labels[i].color = isActive ? _activeTextColor : _inactiveTextColor;
            }

            if (_indicators != null && _indicators[i] != null)
            {
                _indicators[i].SetActive(isActive);
            }
        }
    }
}
