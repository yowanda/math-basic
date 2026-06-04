using System;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewMemory", menuName = "Boncvatra/Memory")]
    public class MemoryData : ScriptableObject
    {
        [Header("Basic Info")]
        public string memoryId;
        public string displayName;
        [TextArea(2, 4)]
        public string shortDescription;
        
        [Header("Classification")]
        public MemoryCategory category;
        public MemoryTier tier;
        
        [Header("Narrative")]
        [TextArea(3, 6)]
        public string quote;
        [TextArea(5, 10)]
        public string narrativePurpose;
        public string associatedCharacterId;
        
        [Header("Ending Weights")]
        [Range(-2, 2)]
        public int homeWeight = 0;
        [Range(-2, 2)]
        public int continuanceWeight = 0;
        [Range(-2, 2)]
        public int echoWeight = 0;
        [Range(-2, 2)]
        public int ashWeight = 0;
        
        [Header("Effects")]
        public List<MemoryEffect> effects = new List<MemoryEffect>();
        
        [Header("Display")]
        public Sprite memoryImage;
        public Color memoryColor = Color.white;
    }

    [Serializable]
    public class MemoryEffect
    {
        public MemoryEffectType effectType;
        public float value;
        public string description;
    }

    public enum MemoryEffectType
    {
        MaxHPBonus,
        FocusBonus,
        HumanityGain,
        SoulGain,
        BondBonus,
        DamageBonus,
        DefenseBonus
    }
}
