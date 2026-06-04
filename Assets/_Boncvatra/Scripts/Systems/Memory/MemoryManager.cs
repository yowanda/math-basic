using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.Systems.Memory
{
    /// <summary>
    /// Manages all memory-related functionality including storage and replacement
    /// </summary>
    public class MemoryManager : MonoBehaviour
    {
        public static MemoryManager Instance { get; private set; }
        
        [Header("Configuration")]
        public int memoryCapacity = 4; // Base memory slots
        public int maxCapacity = 8; // Maximum possible slots
        
        [Header("Current State")]
        public List<MemoryData> activeMemories = new List<MemoryData>();
        public List<MemoryData> releasedMemories = new List<MemoryData>();
        
        [Header("Events")]
        public event Action<MemoryData> OnMemoryAdded;
        public event Action<MemoryData, MemoryData> OnMemoryReplaced; // new, removed
        public event Action OnMemoryCapacityFull;
        public event Action<MemoryData> OnMemoryReleased;
        
        // Events for UI
        public event Action<MemoryData, MemoryData> OnReplacementRequired; // new memory, options
        
        // Internal
        private bool isPausedForReplacement = false;
        private MemoryData pendingMemory = null;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        /// <summary>
        /// Attempt to add a memory. If at capacity, triggers replacement flow.
        /// </summary>
        public bool AddMemory(MemoryData memory)
        {
            if (memory == null) return false;
            if (activeMemories.Contains(memory)) return false; // Already have this memory
            
            // Check capacity
            if (activeMemories.Count >= memoryCapacity)
            {
                // Check if this is an optional memory
                bool hasRequiredMemories = CheckRequiredMemoriesAvailable();
                
                // Trigger UI for required memories only
                if (!hasRequiredMemories || IsMemoryRequired(memory))
                {
                    pendingMemory = memory;
                    OnReplacementRequired?.Invoke(memory, null); // null means any can be replaced
                    OnMemoryCapacityFull?.Invoke();
                    return false;
                }
                else
                {
                    // Optional memory when full - auto-release oldest
                    ReleaseOldestOptionalMemory();
                }
            }
            
            // Add memory
            activeMemories.Add(memory);
            
            // Calculate and apply memory effects
            ApplyMemoryEffects(memory);
            
            OnMemoryAdded?.Invoke(memory);
            return true;
        }
        
        /// <summary>
        /// Replace an existing memory with a new one
        /// </summary>
        public bool ReplaceMemory(MemoryData newMemory, MemoryData oldMemory)
        {
            if (newMemory == null || oldMemory == null) return false;
            if (!activeMemories.Contains(oldMemory)) return false;
            
            // Release old memory
            activeMemories.Remove(oldMemory);
            releasedMemories.Add(oldMemory);
            
            // Add new memory
            activeMemories.Add(newMemory);
            
            // Apply effects
            ApplyMemoryEffects(newMemory);
            
            OnMemoryReplaced?.Invoke(newMemory, oldMemory);
            OnMemoryReleased?.Invoke(oldMemory);
            
            return true;
        }
        
        /// <summary>
        /// Release a memory voluntarily (not replacing with new one)
        /// </summary>
        public void ReleaseMemory(MemoryData memory)
        {
            if (memory == null || !activeMemories.Contains(memory)) return;
            
            activeMemories.Remove(memory);
            releasedMemories.Add(memory);
            
            OnMemoryReleased?.Invoke(memory);
        }
        
        /// <summary>
        /// Check if a specific memory is currently active
        /// </summary>
        public bool HasMemory(string memoryId)
        {
            return activeMemories.Exists(m => m.memoryId == memoryId);
        }
        
        /// <summary>
        /// Get a specific memory by ID
        /// </summary>
        public MemoryData GetMemory(string memoryId)
        {
            return activeMemories.Find(m => m.memoryId == memoryId);
        }
        
        /// <summary>
        /// Get all memories by category
        /// </summary>
        public List<MemoryData> GetMemoriesByCategory(Core.MemoryCategory category)
        {
            return activeMemories.FindAll(m => m.category == category);
        }
        
        /// <summary>
        /// Get current capacity utilization
        /// </summary>
        public int GetCapacityUsed()
        {
            return activeMemories.Count;
        }
        
        public int GetCapacity()
        {
            return memoryCapacity;
        }
        
        /// <summary>
        /// Upgrade memory capacity
        /// </summary>
        public void UpgradeCapacity(int amount)
        {
            memoryCapacity = Mathf.Min(memoryCapacity + amount, maxCapacity);
        }
        
        protected virtual void ApplyMemoryEffects(MemoryData memory)
        {
            foreach (MemoryEffect effect in memory.effects)
            {
                ApplyEffect(effect);
            }
        }
        
        protected virtual void ApplyEffect(MemoryEffect effect)
        {
            switch (effect.effectType)
            {
                case MemoryEffectType.MaxHPBonus:
                    // Apply to player stats
                    break;
                case MemoryEffectType.FocusBonus:
                    // Apply to focus points
                    break;
                case MemoryEffectType.HumanityGain:
                    HumanityManager.Instance?.AddHumanity(effect.value);
                    break;
                case MemoryEffectType.SoulGain:
                    // Apply to soul state
                    break;
                case MemoryEffectType.BondBonus:
                    if (memory.associatedCharacterId != null)
                    {
                        BondManager.Instance?.ModifyBond(memory.associatedCharacterId, (int)effect.value);
                    }
                    break;
                case MemoryEffectType.DamageBonus:
                    // Apply to damage calculations
                    break;
                case MemoryEffectType.DefenseBonus:
                    // Apply to defense calculations
                    break;
            }
        }
        
        protected virtual bool CheckRequiredMemoriesAvailable()
        {
            // Check if player has any non-required memories they could release
            foreach (MemoryData memory in activeMemories)
            {
                if (!IsMemoryRequired(memory))
                {
                    return true;
                }
            }
            return false;
        }
        
        protected virtual bool IsMemoryRequired(MemoryData memory)
        {
            // Memory is required if it's in an active quest or tied to active bonds
            // Simplified implementation - expand as needed
            return memory.tier == Core.MemoryTier.Scar;
        }
        
        protected virtual void ReleaseOldestOptionalMemory()
        {
            // Find oldest non-required memory and release it
            MemoryData toRelease = null;
            foreach (MemoryData memory in activeMemories)
            {
                if (!IsMemoryRequired(memory))
                {
                    toRelease = memory;
                    break;
                }
            }
            
            if (toRelease != null)
            {
                ReleaseMemory(toRelease);
            }
        }
        
        public void ClearAllMemories()
        {
            activeMemories.Clear();
            releasedMemories.Clear();
        }
    }
}
