using BreakInfinity;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameHeaderUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _pointsText;
    [SerializeField] private TextMeshProUGUI _prestigePointsText;
    [SerializeField] private TextMeshProUGUI _ballCountText;
    [SerializeField] private TextMeshProUGUI _pointsToPrestigeText;
    [SerializeField] private Button _prestigeButton;
    [SerializeField] private UpgradeConfig _prestigeUpgradeConfig;
    [SerializeField] private BallSpawnCounterSO _ballSpawnCounter;

    private void Start()
    {
        UpdateUI();
        DataController.Instance.OnDataChanged += UpdateUI;
        _prestigeButton.onClick.AddListener(OnPrestigeButtonClicked);

        // Subscribe to the prestige upgrade's primary stat so the header refreshes when the threshold changes.
        if (_prestigeUpgradeConfig.Effects is { Count: > 0 } && _prestigeUpgradeConfig.Effects[0].Target != null)
        {
            _prestigeUpgradeConfig.Effects[0].Target.onValueChanged += UpdateUI;
        }

        _ballSpawnCounter.OnCountChanged.AddListener(UpdateBallCountUI);
        UpdateBallCountUI(_ballSpawnCounter.CurrentCount);
    }

    private void OnPrestigeButtonClicked()
    {
        DataController.Instance.PrestigeGame();
    }

    private void UpdateUI()
    {
        _pointsText.text =
            $"<size=20><color=#9AA3AE>POINTS</color></size>\n<size=40><color=#FFCE76>{DataController.Instance.CurrentGameData.points.Notate()}</color></size>";
        _prestigePointsText.text =
            $"<size=18><color=#B0BEC1>PRESTIGE POINTS</color></size>\n<size=24>{DataController.Instance.CurrentGameData.prestigePoints.Notate()}</size> <size=20><color=#89E1CB>(+{DataController.Instance.CalculatePrestige().Notate()})</color></size>";
        _pointsToPrestigeText.text =
            $"<size=18><color=#B0BEC1>NEXT PRESTIGE POINT</color></size>  <size=18>{DataController.Instance.PointsToNextPrestige().Notate()}</size>";
        _prestigeButton.interactable = DataController.Instance.CalculatePrestige() >= 1;
    }

    private void UpdateBallCountUI(BigDouble currentCount)
    {
        _ballCountText.text =
            $"<color=#9AA3AE>BALLS</color>  <b>{currentCount.Notate()}</b> / {_ballSpawnCounter.MaxCount.DisplayValue.Notate()}";
    }
    private void OnDestroy()
    {
        DataController.Instance.OnDataChanged -= UpdateUI;
        _prestigeButton.onClick.RemoveListener(OnPrestigeButtonClicked);

        if (_prestigeUpgradeConfig.Effects is { Count: > 0 } && _prestigeUpgradeConfig.Effects[0].Target != null)
        {
            _prestigeUpgradeConfig.Effects[0].Target.onValueChanged -= UpdateUI;
        }

        _ballSpawnCounter.OnCountChanged.RemoveListener(UpdateBallCountUI);
    }

    public void OnPrestigeButtonPointerEnter()
    {
        if (!_prestigeButton.IsInteractable())
        {
            _prestigeButton.transform.DOScale(1f, 0.25f).SetEase(Ease.OutQuad);
            return;
        }
        _prestigeButton.transform.DOScale(1.1f, 0.25f).SetEase(Ease.OutQuad);
    }

    public void OnPrestigeButtonPointerExit()
    {
        if (!_prestigeButton.IsInteractable())
        {
            _prestigeButton.transform.DOScale(1f, 0.25f).SetEase(Ease.OutQuad);
            return;
        }
        _prestigeButton.transform.DOScale(1f, 0.25f).SetEase(Ease.OutQuad);
    }
}
