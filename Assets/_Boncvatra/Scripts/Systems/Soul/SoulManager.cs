using System;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.Systems.Soul
{
    /// <summary>
    /// Manages The Wanderer's spiritual/emotional progression
    /// </summary>
    public class SoulManager : MonoBehaviour
    {
        public static SoulManager Instance { get; private set; }
        
        [Header("Current State")]
        public SoulState currentState = SoulState.Uncertain;
        
        [Header("Progression")]
        public float soulProgress = 0f;
        public float maxSoulProgress = 100f;
        
        [Header("State Thresholds")]
        public float[] stateThresholds = new float[4] { 0f, 25f, 60f, 100f };
        
        [Header("Events")]
        public event Action<SoulState, SoulState> OnStateChanged;
        public event Action<float> OnSoulProgressChanged;
        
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
        /// Add soul progress
        /// </summary>
        public void AddProgress(float amount)
        {
            if (currentState == SoulState.Acceptance) return;
            
            float oldProgress = soulProgress;
            soulProgress = Mathf.Min(maxSoulProgress, soulProgress + amount);
            
            OnSoulProgressChanged?.Invoke(soulProgress);
            
            CheckStateChange();
        }
        
        /// <summary>
        /// Remove soul progress
        /// </summary>
        public void RemoveProgress(float amount)
        {
            float oldProgress = soulProgress;
            soulProgress = Mathf.Max(0f, soulProgress - amount);
            
            OnSoulProgressChanged?.Invoke(soulProgress);
            
            CheckStateChange();
        }
        
        protected virtual void CheckStateChange()
        {
            SoulState newState = GetStateFromProgress(soulProgress);
            
            if (newState != currentState)
            {
                SoulState oldState = currentState;
                currentState = newState;
                OnStateChanged?.Invoke(oldState, newState);
            }
        }
        
        protected virtual SoulState GetStateFromProgress(float progress)
        {
            float percent = progress / maxSoulProgress * 100f;
            
            if (percent >= stateThresholds[3]) return SoulState.Acceptance;
            if (percent >= stateThresholds[2]) return SoulState.Understanding;
            if (percent >= stateThresholds[1]) return SoulState.Searching;
            return SoulState.Uncertain;
        }
        
        /// <summary>
        /// Get progress as percentage (0-1)
        /// </summary>
        public float GetProgressPercent()
        {
            return maxSoulProgress > 0 ? soulProgress / maxSoulProgress : 0f;
        }
        
        /// <summary>
        /// Get display name for current state
        /// </summary>
        public string GetStateDisplayName()
        {
            return currentState switch
            {
                SoulState.Uncertain => "Tidak Pasti",
                SoulState.Searching => "Mencari",
                SoulState.Understanding => "Memahami",
                SoulState.Acceptance => "Penerimaan",
                _ => "Unknown"
            };
        }
        
        /// <summary>
        /// Get state description
        /// </summary>
        public string GetStateDescription()
        {
            return currentState switch
            {
                SoulState.Uncertain => "Ke mana harus pergi?",
                SoulState.Searching => "Sedang mencari jawaban...",
                SoulState.Understanding => "Mulai memahami tujuan...",
                SoulState.Acceptance => "终于接受了",
                _ => ""
            };
        }
    }
}
