using System;
using System.Collections.Generic;
using BreakInfinity;
using UnityEngine;

public class PowerUpController : PersistentSingleton<PowerUpController>
{
    private const float DefaultDropChance = 0.1f;

    [SerializeField] private List<PowerUpConfig> _powerUps = new();
    [SerializeField] private PowerUpPickup _powerUpPrefab;
    [SerializeField] private PowerUpSpawnPositionFinder _spawnPositionFinder;

    [Header("Stats")]
    [Tooltip("Absolute chance (0-1) that a Ball Despawn rolls a pickup.")]
    [SerializeField] private BigDoubleSO _dropChanceStat;

    [Tooltip("Multiplier applied to PowerUpConfig.Duration at activation.")]
    [SerializeField] private BigDoubleSO _durationMultiplierStat;

    [Tooltip("Multiplier applied to every PowerUpEffect.Value at activation.")]
    [SerializeField] private BigDoubleSO _strengthMultiplierStat;

    [Tooltip("Gate for stacking: a value above zero unlocks it. Off by default.")]
    [SerializeField] private BigDoubleSO _stackingStat;

    [Header("Limits")]
    [Tooltip("Safety cap on simultaneously existing pickups.")]
    [SerializeField, Min(0)] private int _maxActivePickups = 3;

    [Tooltip("Maximum number of Power-Up stacks when stacking is unlocked.")]
    [SerializeField, Min(1)] private int _maxStacks = 1;

    /// <summary>Active powerup state keyed by config. Each config can have multiple effects.</summary>
    private sealed class ActivePowerUp
    {
        public int Stacks = 1;
        public float EndTime;
        public readonly List<(BigDoubleSO target, StatModifier modifier)> Modifiers = new();
    }

    private readonly Dictionary<PowerUpConfig, ActivePowerUp> _activePowerUps = new();
    private readonly List<PowerUpConfig> _expiredPowerUps = new();
    private readonly HashSet<PowerUpPickup> _activePickups = new();

    private bool _warnedMissingDropChance;

    public event Action<PowerUpConfig> OnPowerUpActivated;
    public event Action<PowerUpConfig> OnPowerUpDeactivated;

    public IEnumerable<PowerUpConfig> ActiveConfigs => _activePowerUps.Keys;
    public int ActivePickupCount => _activePickups.Count;
    public int MaxActivePickups => _maxActivePickups;

    private void OnEnable()
    {
        var dataController = DataController.TryGetInstance();
        if (dataController != null)
        {
            dataController.OnGameReset += HandleGameReset;
        }
    }

    private void OnDisable()
    {
        var dataController = DataController.TryGetInstance();
        if (dataController != null)
        {
            dataController.OnGameReset -= HandleGameReset;
        }
    }

    private void Update()
    {
        if (_activePowerUps.Count == 0) return;

        float now = Time.time;
        _expiredPowerUps.Clear();

        foreach (var pair in _activePowerUps)
        {
            if (now >= pair.Value.EndTime)
            {
                _expiredPowerUps.Add(pair.Key);
            }
        }

        for (int i = 0; i < _expiredPowerUps.Count; i++)
        {
            RemovePowerUp(_expiredPowerUps[i]);
        }
    }

    /// <summary>
    /// Single entry point for the drop roll, called when a ball despawns.
    /// Returns true when a pickup was successfully instantiated.
    /// </summary>
    public bool OnBallDespawn()
    {
        if (_activePickups.Count >= _maxActivePickups) return false;
        if (UnityEngine.Random.value > GetDropChance()) return false;
        if (_powerUps.Count == 0 || _spawnPositionFinder is null || _powerUpPrefab is null) return false;

        int index = UnityEngine.Random.Range(0, _powerUps.Count);
        PowerUpConfig selectedPowerUp = _powerUps[index];
        Vector3 spawnPosition = _spawnPositionFinder.GetPowerUpSpawnPosition();
        var pickup = Instantiate(_powerUpPrefab, spawnPosition, Quaternion.Euler(0, 0, 90));
        pickup.Init(selectedPowerUp);
        RegisterPickup(pickup);

        return true;
    }

    private float GetDropChance()
    {
        if (_dropChanceStat is null)
        {
            if (!_warnedMissingDropChance)
            {
                Debug.LogWarning($"[{nameof(PowerUpController)}] {nameof(_dropChanceStat)} is not assigned; using {DefaultDropChance}.");
                _warnedMissingDropChance = true;
            }

            return DefaultDropChance;
        }

        return Mathf.Clamp01((float)_dropChanceStat.FinalValue.ToDouble());
    }

    private static float GetMultiplier(BigDoubleSO stat)
    {
        if (stat is null) return 1f;

        double value = stat.FinalValue.ToDouble();
        return value > 0d ? (float)value : 0f;
    }

    /// <summary>Duration of one activation, after the Power-Up Duration multiplier.</summary>
    public float GetEffectiveDuration(PowerUpConfig config)
    {
        if (config is null) return 0f;
        return Mathf.Max(0f, config.Duration * GetMultiplier(_durationMultiplierStat));
    }

    /// <summary>Value of one effect after Strength and the current stack count.</summary>
    public BigDouble GetEffectValue(PowerUpConfig config, PowerUpEffect effect)
    {
        int stacks = config is not null && _activePowerUps.TryGetValue(config, out var active)
            ? active.Stacks
            : 1;

        return effect.Value * GetMultiplier(_strengthMultiplierStat) * stacks;
    }

    private bool IsStackingEnabled()
    {
        if (_stackingStat is null) return false;
        return _stackingStat.FinalValue.ToDouble() > 0d;
    }

    /// <summary>Controller-owned remaining time, so the UI never runs a second clock.</summary>
    public bool TryGetRemainingDuration(PowerUpConfig config, out float remaining)
    {
        if (config is not null && _activePowerUps.TryGetValue(config, out var active))
        {
            remaining = Mathf.Max(0f, active.EndTime - Time.time);
            return true;
        }

        remaining = 0f;
        return false;
    }

    private void RegisterPickup(PowerUpPickup pickup)
    {
        if (pickup is null) return;

        _activePickups.Add(pickup);
        pickup.Despawned += HandlePickupDespawned;
    }

    private void HandlePickupDespawned(PowerUpPickup pickup)
    {
        if (pickup is null) return;

        pickup.Despawned -= HandlePickupDespawned;
        _activePickups.Remove(pickup);
    }

    /// <summary>
    /// Activate a PowerUp, registering all its stat modifiers.
    /// If already active, the duration is refreshed.
    /// </summary>
    public void ActivatePowerUp(PowerUpConfig config)
    {
        if (config is null) return;

        if (!_activePowerUps.TryGetValue(config, out var active))
        {
            active = new ActivePowerUp();
            _activePowerUps[config] = active;
            RegisterModifiers(config, active);
            Debug.Log($"[PowerUpController] Activated: {config.Name}");
        }
        else if (TryAddStack(active))
        {
            RegisterModifiers(config, active);
            Debug.Log($"[PowerUpController] Stacked: {config.Name} x{active.Stacks}");
        }

        active.EndTime = Time.time + GetEffectiveDuration(config);
        OnPowerUpActivated?.Invoke(config);
    }

    private bool TryAddStack(ActivePowerUp active)
    {
        if (!IsStackingEnabled() || active.Stacks >= _maxStacks) return false;

        active.Stacks++;
        return true;
    }

    private void RegisterModifiers(PowerUpConfig config, ActivePowerUp active)
    {
        ClearModifiers(active);

        foreach (var effect in config.Effects)
        {
            if (effect.Target is null) continue;

            var modifier = new StatModifier(
                effect.ModifierType,
                ModifierSource.PowerUp,
                config.Name,
                GetEffectValue(config, effect));

            effect.Target.AddModifier(modifier);
            active.Modifiers.Add((effect.Target, modifier));
        }
    }

    private static void ClearModifiers(ActivePowerUp active)
    {
        foreach (var (target, modifier) in active.Modifiers)
        {
            target.RemoveModifier(modifier);
        }

        active.Modifiers.Clear();
    }

    /// <summary>Deactivate a PowerUp and unregister all its stat modifiers.</summary>
    private void RemovePowerUp(PowerUpConfig config)
    {
        if (config is null || !_activePowerUps.TryGetValue(config, out var active)) return;

        ClearModifiers(active);
        _activePowerUps.Remove(config);
        Debug.Log($"[PowerUpController] Deactivated: {config.Name}");
        OnPowerUpDeactivated?.Invoke(config);
    }

    private void HandleGameReset()
    {
        ClearActivePowerUps();
        ClearAllPickups();
    }

    private void ClearActivePowerUps()
    {
        _expiredPowerUps.Clear();
        _expiredPowerUps.AddRange(_activePowerUps.Keys);

        for (int i = 0; i < _expiredPowerUps.Count; i++)
        {
            RemovePowerUp(_expiredPowerUps[i]);
        }
    }

    private void ClearAllPickups()
    {
        var pickups = FindObjectsByType<PowerUpPickup>();
        foreach (var pickup in pickups)
        {
            if (pickup is null) continue;

            pickup.Despawned -= HandlePickupDespawned;
            Destroy(pickup.gameObject);
        }

        _activePickups.Clear();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        foreach (var active in _activePowerUps.Values)
        {
            ClearModifiers(active);
        }

        _activePowerUps.Clear();
        _activePickups.Clear();
    }
}
