using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class UpgradeSystemUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _upgradeListContainer;
    [SerializeField] private GameObject _upgradeUIPrefab;
    [SerializeField] private UpgradeType _upgradeType;

    private List<UpgradeUI> _upgradeUIs = new();
    private bool _initialized;
    private TextMeshProUGUI _emptyState;

    private void Awake()
    {
        StartCoroutine(InitializeWhenReady());
    }

    private IEnumerator InitializeWhenReady()
    {
        // Wait until both systems have actually finished loading their data.
        // Checking only for Instance != null runs before UpgradeManager fills its upgrade list.
        yield return new WaitUntil(() =>
            UpgradeManager.Instance != null &&
            UpgradeManager.Instance.IsInitialized &&
            DataController.Instance != null &&
            DataController.Instance.IsInitialized);

        _initialized = true;
        UpdateUI();
        Debug.Log($"UpgradeSystemUI initialized for type: {_upgradeType}");
    }

    private void UpdateUI()
    {
        if (!_initialized)
        {
            Debug.LogWarning("Trying to update UI before initialization");
            return;
        }

        // Get the upgrades once and cache the count.
        var upgrades = UpgradeManager.Instance.GetUpgrades(_upgradeType).ToList();
        int upgradeCount = upgrades.Count;

        Debug.Log($"Updating UI for {_upgradeType}, found {upgradeCount} upgrades");

        EnsureEmptyState();
        _emptyState.gameObject.SetActive(upgradeCount == 0);

        // Ensure we have exactly as many UpgradeUI objects as upgrades.
        // If there are fewer UI elements than upgrades, instantiate the missing ones.
        for (int i = 0; i < upgradeCount; i++)
        {
            UpgradeUI ui;

            if (i < _upgradeUIs.Count)
            {
                ui = _upgradeUIs[i];
            }
            else
            {
                // Instantiate a new UI element and add it to the list.
                var uiObject = Instantiate(_upgradeUIPrefab, _upgradeListContainer);
                ui = uiObject.GetComponent<UpgradeUI>();
                if (ui == null)
                {
                    Debug.LogError("UpgradeUI component not found on prefab");
                    continue;
                }
                _upgradeUIs.Add(ui);
            }
            // Activate and update the UI.
            if (ui != null)
            {
                ui.gameObject.SetActive(true);
                ui.SetUpgrade(upgrades[i]);
            }
        }

        // Deactivate any extra UpgradeUIs not needed.
        for (int i = upgradeCount; i < _upgradeUIs.Count; i++)
        {
            if (_upgradeUIs[i] != null)
            {
                _upgradeUIs[i].gameObject.SetActive(false);
            }
        }
    }

    private void EnsureEmptyState()
    {
        if (_emptyState != null) return;

        var emptyStateObject = new GameObject("Empty State", typeof(RectTransform), typeof(TextMeshProUGUI));
        emptyStateObject.transform.SetParent(_upgradeListContainer, false);

        _emptyState = emptyStateObject.GetComponent<TextMeshProUGUI>();
        var templateText = _upgradeUIPrefab != null ? _upgradeUIPrefab.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        if (templateText != null)
        {
            _emptyState.font = templateText.font;
        }

        _emptyState.text = "No upgrades available yet";
        _emptyState.fontSize = 20f;
        _emptyState.alignment = TextAlignmentOptions.Center;
        _emptyState.color = new Color(0.64f, 0.67f, 0.71f, 1f);
        _emptyState.raycastTarget = false;

        var layoutElement = emptyStateObject.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 80f;

        emptyStateObject.SetActive(false);
    }
}
