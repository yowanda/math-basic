using System;
using System.Collections;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.Systems.Humanity
{
    /// <summary>
    /// Manages The Wanderer's physical transformation through humanity stages
    /// </summary>
    public class HumanityManager : MonoBehaviour
    {
        public static HumanityManager Instance { get; private set; }
        
        [Header("Current State")]
        public HumanityStage currentStage = HumanityStage.Skeleton;
        
        [Header("Stage Configuration")]
        public float[] stageThresholds = new float[4] { 0f, 25f, 60f, 100f };
        public float[] stageRequirements = new float[4] { 0f, 10f, 30f, 50f };
        public float currentHumanity = 0f;
        public float maxHumanity = 100f;
        
        [Header("Transformation Effects")]
        public GameObject[] stagePrefabs; // Visual prefabs for each stage
        public AudioClip stageUpSound;
        public AudioClip StageDownSound;
        
        [Header("Progression Bonuses")]
        public float[] hpBonusesPerStage = new float[4] { 0f, 25f, 50f, 100f };
        public float[] damageBonusesPerStage = new float[4] { -0.2f, 0f, 0.15f, 0.3f };
        public float[] defenseBonusesPerStage = new float[4] { -0.1f, 0f, 0.1f, 0.25f };
        public int[] memorySlotBonuses = new int[4] { 0, 1, 2, 2 };
        
        [Header("Events")]
        public event Action<HumanityStage, HumanityStage> OnStageChanged;
        public event Action<float> OnHumanityChanged;
        public event Action OnTransformationReady;
        
        // Internal
        private int currentStageIndex = 0;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        
        private void Start()
        {
            UpdateStageIndex();
        }
        
        /// <summary>
        /// Add humanity points, may trigger stage upgrade
        /// </summary>
        public void AddHumanity(float amount)
        {
            if (currentStage == HumanityStage.Human) return; // Already at max
            
            float oldHumanity = currentHumanity;
            currentHumanity = Mathf.Min(maxHumanity, currentHumanity + amount);
            
            OnHumanityChanged?.Invoke(currentHumanity);
            
            // Check for stage upgrade
            CheckStageUpgrade();
        }
        
        /// <summary>
        /// Remove humanity points, may trigger stage downgrade
        /// </summary>
        public void RemoveHumanity(float amount)
        {
            float oldHumanity = currentHumanity;
            currentHumanity = Mathf.Max(0f, currentHumanity - amount);
            
            OnHumanityChanged?.Invoke(currentHumanity);
            
            // Check for stage downgrade
            CheckStageDowngrade();
        }
        
        /// <summary>
        /// Set humanity to specific value
        /// </summary>
        public void SetHumanity(float value)
        {
            currentHumanity = Mathf.Clamp(value, 0f, maxHumanity);
            CheckStageUpgrade();
            CheckStageDowngrade();
            OnHumanityChanged?.Invoke(currentHumanity);
        }
        
        /// <summary>
        /// Get current humanity as percentage (0-1)
        /// </summary>
        public float GetHumanityPercent()
        {
            return maxHumanity > 0 ? currentHumanity / maxHumanity : 0f;
        }
        
        /// <summary>
        /// Get time needed until next stage (approximate)
        /// </summary>
        public float GetTimeToNextStage()
        {
            int stageIndex = (int)currentStage;
            if (stageIndex >= 3) return -1f; // Already at max
            
            float nextThreshold = stageThresholds[stageIndex + 1] / 100f * maxHumanity;
            float needed = nextThreshold - currentHumanity;
            
            // Assume 1 humanity per minute of gameplay - can be balanced
            return needed > 0 ? needed : 0f;
        }
        
        /// <summary>
        /// Check if current humanity qualifies for next stage
        /// </summary>
        public bool CanAdvanceStage()
        {
            return currentStageIndex < 3 && currentHumanity >= stageThresholds[currentStageIndex + 1];
        }
        
        /// <summary>
        /// Force advance to next stage (for story events)
        /// </summary>
        public void ForceAdvanceStage()
        {
            if (currentStage == HumanityStage.Human) return;
            
            currentStageIndex++;
            currentStage = (HumanityStage)currentStageIndex;
            
            // Visual transformation
            TriggerVisualTransformation();
            
            // Apply stage bonuses
            ApplyStageBonuses();
            
            OnStageChanged?.Invoke((HumanityStage)(currentStageIndex - 1), currentStage);
        }
        
        protected virtual void CheckStageUpgrade()
        {
            int newStageIndex = GetStageFromHumanity(currentHumanity);
            
            if (newStageIndex > currentStageIndex)
            {
                HumanityStage oldStage = currentStage;
                currentStageIndex = newStageIndex;
                currentStage = (HumanityStage)currentStageIndex;
                
                // Visual transformation
                TriggerVisualTransformation();
                
                // Apply stage bonuses
                ApplyStageBonuses();
                
                OnStageChanged?.Invoke(oldStage, currentStage);
                OnTransformationReady?.Invoke();
            }
        }
        
        protected virtual void CheckStageDowngrade()
        {
            int newStageIndex = GetStageFromHumanity(currentHumanity);
            
            if (newStageIndex < currentStageIndex)
            {
                HumanityStage oldStage = currentStage;
                currentStageIndex = newStageIndex;
                currentStage = (HumanityStage)currentStageIndex;
                
                // Visual transformation
                TriggerVisualTransformation();
                
                // Apply stage bonuses
                ApplyStageBonuses();
                
                OnStageChanged?.Invoke(oldStage, currentStage);
            }
        }
        
        protected virtual int GetStageFromHumanity(float humanity)
        {
            float percent = humanity / maxHumanity * 100f;
            
            if (percent >= stageThresholds[3]) return 3;
            if (percent >= stageThresholds[2]) return 2;
            if (percent >= stageThresholds[1]) return 1;
            return 0;
        }
        
        protected virtual void UpdateStageIndex()
        {
            currentStageIndex = (int)currentStage;
        }
        
        protected virtual void TriggerVisualTransformation()
        {
            // Play transformation VFX, sound, and swap prefab
            if (stageUpSound != null)
            {
                AudioSource.PlayClipAtPoint(stageUpSound, Camera.main.transform.position);
            }
            
            // Trigger transformation animation on player
            // The actual model swap would be handled by a visual manager
        }
        
        protected virtual void ApplyStageBonuses()
        {
            // Apply HP bonus
            // Apply damage bonus  
            // Apply defense bonus
            // Apply memory slot bonus
            
            if (currentStageIndex > 0)
            {
                MemoryManager.Instance?.UpgradeCapacity(memorySlotBonuses[currentStageIndex]);
            }
        }
        
        /// <summary>
        /// Get humanity stage name for display
        /// </summary>
        public string GetStageDisplayName()
        {
            return currentStage switch
            {
                HumanityStage.Skeleton => "Tulang",
                HumanityStage.Flesh => "Daging",
                HumanityStage.Blood => "Darah",
                HumanityStage.Human => "Manusia",
                _ => "Unknown"
            };
        }
        
        /// <summary>
        /// Get stage description for UI
        /// </summary>
        public string GetStageDescription()
        {
            return currentStage switch
            {
                HumanityStage.Skeleton => "Hanya tulang dan tulang",
                HumanityStage.Flesh => "Daging mulai menutupi tulang",
                HumanityStage.Blood => "Darah mengalir di balik kulit",
                HumanityStage.Human => "Manusia seutuhnya",
                _ => ""
            };
        }
    }
}
