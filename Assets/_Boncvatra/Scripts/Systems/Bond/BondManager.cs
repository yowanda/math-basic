using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.Systems.Bond
{
    /// <summary>
    /// Manages character relationships and bonds
    /// </summary>
    public class BondManager : MonoBehaviour
    {
        public static BondManager Instance { get; private set; }
        
        [Header("Bond Configuration")]
        public int[] bondThresholds = new int[5] { 0, 20, 50, 80, 120 };
        public Dictionary<string, int> characterBonds = new Dictionary<string, int>();
        
        [Header("Events")]
        public event Action<string, BondState, BondState> OnBondStateChanged;
        public event Action<string, int, int> OnBondValueChanged; // characterId, oldValue, newValue
        public event Action<string> OnBondMaxed;
        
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
        /// Set initial bond value
        /// </summary>
        public void SetBond(string characterId, int value)
        {
            int oldValue = GetBondValue(characterId);
            characterBonds[characterId] = value;
            
            OnBondValueChanged?.Invoke(characterId, oldValue, value);
            CheckBondStateChange(characterId, oldValue, value);
        }
        
        /// <summary>
        /// Modify bond value by amount (can be negative)
        /// </summary>
        public void ModifyBond(string characterId, int amount)
        {
            int oldValue = GetBondValue(characterId);
            int newValue = Mathf.Max(0, oldValue + amount);
            
            characterBonds[characterId] = newValue;
            
            OnBondValueChanged?.Invoke(characterId, oldValue, newValue);
            CheckBondStateChange(characterId, oldValue, newValue);
        }
        
        /// <summary>
        /// Get current bond value
        /// </summary>
        public int GetBondValue(string characterId)
        {
            if (characterBonds.ContainsKey(characterId))
            {
                return characterBonds[characterId];
            }
            return 0;
        }
        
        /// <summary>
        /// Get bond state for a character
        /// </summary>
        public BondState GetBondState(string characterId)
        {
            int value = GetBondValue(characterId);
            return GetBondStateFromValue(value);
        }
        
        /// <summary>
        /// Get bond state from value
        /// </summary>
        protected virtual BondState GetBondStateFromValue(int value)
        {
            if (value >= bondThresholds[4]) return BondState.Irreplaceable;
            if (value >= bondThresholds[3]) return BondState.Precious;
            if (value >= bondThresholds[2]) return BondState.Trusted;
            if (value >= bondThresholds[1]) return BondState.Familiar;
            return BondState.Stranger;
        }
        
        /// <summary>
        /// Get time/bond points needed until next state
        /// </summary>
        public int GetPointsToNextState(string characterId)
        {
            int value = GetBondValue(characterId);
            BondState state = GetBondState(characterId);
            int stateIndex = (int)state;
            
            if (stateIndex >= 4) return -1; // Already at max
            
            int nextThreshold = bondThresholds[stateIndex + 1];
            return nextThreshold - value;
        }
        
        /// <summary>
        /// Get bond progress as percentage (0-1)
        /// </summary>
        public float GetBondProgress(string characterId)
        {
            int value = GetBondValue(characterId);
            BondState state = GetBondState(characterId);
            int stateIndex = (int)state;
            
            if (stateIndex >= 4) return 1f;
            
            int currentThreshold = bondThresholds[stateIndex];
            int nextThreshold = bondThresholds[stateIndex + 1];
            int range = nextThreshold - currentThreshold;
            int progress = value - currentThreshold;
            
            return range > 0 ? (float)progress / range : 0f;
        }
        
        /// <summary>
        /// Get display name for bond state
        /// </summary>
        public string GetBondStateName(BondState state)
        {
            return state switch
            {
                BondState.Stranger => "Orang Asing",
                BondState.Familiar => "Kenal",
                BondState.Trusted => "Dipercaya",
                BondState.Precious => "Berharga",
                BondState.Irreplaceable => "Tak Terukur",
                _ => "Unknown"
            };
        }
        
        /// <summary>
        /// Get display name for current bond state of character
        /// </summary>
        public string GetBondStateName(string characterId)
        {
            return GetBondStateName(GetBondState(characterId));
        }
        
        protected virtual void CheckBondStateChange(string characterId, int oldValue, int newValue)
        {
            BondState oldState = GetBondStateFromValue(oldValue);
            BondState newState = GetBondStateFromValue(newValue);
            
            if (oldState != newState)
            {
                OnBondStateChanged?.Invoke(characterId, oldState, newState);
                
                if (newState == BondState.Irreplaceable)
                {
                    OnBondMaxed?.Invoke(characterId);
                }
            }
        }
        
        /// <summary>
        /// Reset all bonds (for new game)
        /// </summary>
        public void ResetAllBonds()
        {
            characterBonds.Clear();
        }
    }
}
