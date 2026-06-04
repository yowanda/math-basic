using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;
using Boncvatra.Data;

namespace Boncvatra.Save
{
    /// <summary>
    /// Handles game saving and loading
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }
        
        [Header("Save Configuration")]
        public int maxSaveSlots = 3;
        public string saveFileName = "boncvatra_save";
        
        [Header("Events")]
        public event Action<int> OnSaveLoaded;
        public event Action<int> OnSaveCompleted;
        public event Action OnSaveFailed;
        
        // Save data
        [HideInInspector]
        public SaveData[] saveSlots = new SaveData[4]; // 3 manual + 1 autosave
        
        protected int currentSaveIndex = -1;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            // Initialize save slots
            for (int i = 0; i < saveSlots.Length; i++)
            {
                saveSlots[i] = new SaveData();
            }
        }
        
        /// <summary>
        /// Save game to specific slot
        /// </summary>
        public bool SaveGame(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= saveSlots.Length) return false;
            
            try
            {
                SaveData data = new SaveData();
                CollectCurrentState(data);
                
                saveSlots[slotIndex] = data;
                
                // Save to disk
                string filePath = GetSaveFilePath(slotIndex);
                string json = JsonUtility.ToJson(data);
                System.IO.File.WriteAllText(filePath, json);
                
                currentSaveIndex = slotIndex;
                OnSaveCompleted?.Invoke(slotIndex);
                
                Debug.Log($"Game saved to slot {slotIndex}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save game: {e.Message}");
                OnSaveFailed?.Invoke();
                return false;
            }
        }
        
        /// <summary>
        /// Load game from specific slot
        /// </summary>
        public bool LoadGame(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= saveSlots.Length) return false;
            
            try
            {
                string filePath = GetSaveFilePath(slotIndex);
                if (!System.IO.File.Exists(filePath)) return false;
                
                string json = System.IO.File.ReadAllText(filePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                
                saveSlots[slotIndex] = data;
                ApplyLoadedState(data);
                
                currentSaveIndex = slotIndex;
                OnSaveLoaded?.Invoke(slotIndex);
                
                Debug.Log($"Game loaded from slot {slotIndex}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load game: {e.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Auto-save (slot 3)
        /// </summary>
        public void AutoSave()
        {
            SaveGame(3);
        }
        
        /// <summary>
        /// Load from autosave
        /// </summary>
        public bool LoadAutoSave()
        {
            return LoadGame(3);
        }
        
        /// <summary>
        /// Delete save in slot
        /// </summary>
        public void DeleteSave(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= saveSlots.Length) return;
            if (slotIndex == 3) return; // Don't delete autosave
            
            SaveData data = new SaveData();
            data.isEmpty = true;
            saveSlots[slotIndex] = data;
            
            string filePath = GetSaveFilePath(slotIndex);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
        
        /// <summary>
        /// Check if slot has save
        /// </summary>
        public bool HasSave(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= saveSlots.Length) return false;
            
            string filePath = GetSaveFilePath(slotIndex);
            return System.IO.File.Exists(filePath);
        }
        
        /// <summary>
        /// Get save file path
        /// </summary>
        protected virtual string GetSaveFilePath(int slotIndex)
        {
            string folderPath = Application.persistentDataPath + "/Saves";
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }
            
            return $"{folderPath}/{saveFileName}_slot{slotIndex}.json";
        }
        
        /// <summary>
        /// Collect current game state for saving
        /// </summary>
        protected virtual void CollectCurrentState(SaveData data)
        {
            data.isEmpty = false;
            data.saveVersion = "1.0.0";
            
            // Position (simplified)
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                data.playerPosition = Vector3Data.FromVector3(player.transform.position);
            }
            
            // Scene
            data.currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            
            // Humanity
            if (HumanityManager.Instance != null)
            {
                data.humanityStage = HumanityManager.Instance.currentStage;
                data.humanityValue = HumanityManager.Instance.currentHumanity;
            }
            
            // Soul
            if (SoulManager.Instance != null)
            {
                data.soulState = SoulManager.Instance.currentState;
                data.soulProgress = SoulManager.Instance.soulProgress;
            }
            
            // Memories
            if (MemoryManager.Instance != null)
            {
                data.activeMemoryIds = new List<string>();
                foreach (var memory in MemoryManager.Instance.activeMemories)
                {
                    data.activeMemoryIds.Add(memory.memoryId);
                }
                
                data.releasedMemoryIds = new List<string>();
                foreach (var memory in MemoryManager.Instance.releasedMemories)
                {
                    data.releasedMemoryIds.Add(memory.memoryId);
                }
                
                data.memoryCapacity = MemoryManager.Instance.memoryCapacity;
            }
            
            // Bonds
            if (BondManager.Instance != null)
            {
                data.bondValues = new Dictionary<string, int>(BondManager.Instance.characterBonds);
            }
            
            // Quests - save flags
            if (QuestManager.Instance != null)
            {
                data.questStates = new Dictionary<string, QuestState>();
                // Would iterate through quest manager and save states
            }
        }
        
        /// <summary>
        /// Apply loaded state to game systems
        /// </summary>
        protected virtual void ApplyLoadedState(SaveData data)
        {
            // Apply humanity
            if (HumanityManager.Instance != null)
            {
                HumanityManager.Instance.currentStage = data.humanityStage;
                HumanityManager.Instance.currentHumanity = data.humanityValue;
            }
            
            // Apply soul
            if (SoulManager.Instance != null)
            {
                SoulManager.Instance.currentState = data.soulState;
                SoulManager.Instance.soulProgress = data.soulProgress;
            }
            
            // Memory reload would restore memories from IDs
            
            // Bond reload
            if (BondManager.Instance != null)
            {
                BondManager.Instance.characterBonds = new Dictionary<string, int>(data.bondValues);
            }
            
            // This would trigger scene loading eventually
            if (!string.IsNullOrEmpty(data.currentScene))
            {
                // Load scene logic here
            }
        }
        
        /// <summary>
        /// Start new game
        /// </summary>
        public void StartNewGame()
        {
            // Reset all systems
            if (HumanityManager.Instance != null)
            {
                HumanityManager.Instance.currentStage = HumanityStage.Skeleton;
                HumanityManager.Instance.currentHumanity = 0f;
            }
            
            if (SoulManager.Instance != null)
            {
                SoulManager.Instance.currentState = SoulState.Uncertain;
                SoulManager.Instance.soulProgress = 0f;
            }
            
            if (MemoryManager.Instance != null)
            {
                MemoryManager.Instance.ClearAllMemories();
            }
            
            if (BondManager.Instance != null)
            {
                BondManager.Instance.ResetAllBonds();
            }
            
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ResetAllQuests();
            }
            
            // Reset ending weights
            for (int i = 0; i < saveSlots.Length; i++)
            {
                saveSlots[i] = new SaveData();
            }
            
            Debug.Log("New game started");
        }
    }
    
    [Serializable]
    public class SaveData
    {
        public bool isEmpty = true;
        public string saveVersion = "1.0.0";
        public string saveTimestamp;
        
        // Player
        public string currentScene;
        public Vector3Data playerPosition;
        
        // Stats
        public HumanityStage humanityStage;
        public float humanityValue;
        public SoulState soulState;
        public float soulProgress;
        
        // Memories
        public List<string> activeMemoryIds = new List<string>();
        public List<string> releasedMemoryIds = new List<string>();
        public int memoryCapacity = 4;
        
        // Bonds
        public Dictionary<string, int> bondValues = new Dictionary<string, int>();
        
        // Quests
        public Dictionary<string, QuestState> questStates = new Dictionary<string, QuestState>();
        
        // Ending weights
        public Dictionary<string, int> endingWeights = new Dictionary<string, int>();
        
        public SaveData()
        {
            saveTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            humanityStage = HumanityStage.Skeleton;
            soulState = SoulState.Uncertain;
            endingWeights["home"] = 0;
            endingWeights["continuance"] = 0;
            endingWeights["echo"] = 0;
            endingWeights["ash"] = 0;
        }
    }
}
