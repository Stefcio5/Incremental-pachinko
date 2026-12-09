using System;
using System.Collections.Generic;
using BreakInfinity;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "Scriptable Objects/PowerUpConfig")]
public class PowerUpConfig : ScriptableObject
{
    public const float DefaultPickupLifetime = 30f;

    public enum IconType { Points, SpawnInterval }
    public IconType Icon;
    public string Name;
    public float Duration;

    [Tooltip("How long the pickup stays on the board before despawning, in seconds. Independent of Duration.")]
    [SerializeField] private float _pickupLifetime = DefaultPickupLifetime;

    public float PickupLifetime => _pickupLifetime > 0f ? _pickupLifetime : DefaultPickupLifetime;

    [Header("Effects")]
    [Tooltip("Each effect targets one stat with its own modifier type and value.")]
    public List<PowerUpEffect> Effects = new();
}

[Serializable]
public class PowerUpEffect
{
    [Tooltip("The stat this effect modifies.")]
    public BigDoubleSO Target;

    [Tooltip("Additive: flat bonus added before multiplication. Multiplicative: multiplier applied after additive bonuses.")]
    public ModifierType ModifierType;

    public BigDouble Value;
}
