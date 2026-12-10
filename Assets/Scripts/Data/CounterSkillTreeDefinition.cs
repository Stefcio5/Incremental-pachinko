using System;
using UnityEngine;

/// <summary>Definition shared by the purchase model and the UI Toolkit map.</summary>
public sealed class CounterSkillTreeDefinition : ScriptableObject
{
    [Serializable]
    public sealed class Skill
    {
        public Hash128 id;
        public string displayName;
        public string description;
        public Vector2 position;
        public int firstRankCost;
        public int costIncreasePerRank;
        public int maxRank;
        public Hash128[] prerequisites;
    }

    public Skill[] skills;
}
