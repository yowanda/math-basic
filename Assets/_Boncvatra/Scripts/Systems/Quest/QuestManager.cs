using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.Systems.Quest
{
    /// <summary>
    /// Manages all quests and their progression
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }
        
        [Header("Quest Database")]
        public List<QuestData> allQuests = new List<QuestData>();
        
        [Header("Current State")]
        public QuestData currentActiveQuest;
        public List<QuestData> activeQuests = new List<QuestData>();
        public List<QuestData> completedQuests = new List<QuestData>();
        public Dictionary<string, QuestData> questLookup = new Dictionary<string, QuestData>();
        
        [Header("Events")]
        public event Action<QuestData> OnQuestActivated;
        public event Action<QuestData, QuestObjective> OnObjectiveUpdated;
        public event Action<QuestData> OnQuestCompleted;
        public event Action<QuestData> OnQuestFailed;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            BuildQuestLookup();
        }
        
        /// <summary>
        /// Build quick lookup for quests by ID
        /// </summary>
        protected virtual void BuildQuestLookup()
        {
            questLookup.Clear();
            foreach (QuestData quest in allQuests)
            {
                if (!string.IsNullOrEmpty(quest.questId))
                {
                    questLookup[quest.questId] = quest;
                }
            }
        }
        
        /// <summary>
        /// Get a quest by ID
        /// </summary>
        public QuestData GetQuest(string questId)
        {
            if (questLookup.ContainsKey(questId))
            {
                return questLookup[questId];
            }
            return null;
        }
        
        /// <summary>
        /// Start a quest
        /// </summary>
        public bool StartQuest(string questId)
        {
            QuestData quest = GetQuest(questId);
            if (quest == null) return false;
            
            return StartQuest(quest);
        }
        
        /// <summary>
        /// Start a quest with quest data
        /// </summary>
        public bool StartQuest(QuestData quest)
        {
            if (quest == null) return false;
            if (activeQuests.Contains(quest)) return false; // Already active
            if (completedQuests.Contains(quest)) return false; // Already completed
            
            // Check prerequisites
            if (!CheckPrerequisites(quest))
            {
                Debug.Log($"Quest {quest.displayName} prerequisites not met");
                return false;
            }
            
            // Activate quest
            quest.currentState = QuestState.Active;
            activeQuests.Add(quest);
            currentActiveQuest = quest;
            
            // Initialize objectives
            foreach (QuestObjective objective in quest.objectives)
            {
                objective.currentCount = 0;
                objective.isComplete = false;
            }
            
            OnQuestActivated?.Invoke(quest);
            
            return true;
        }
        
        /// <summary>
        /// Check if quest prerequisites are met
        /// </summary>
        protected virtual bool CheckPrerequisites(QuestData quest)
        {
           if (quest.prerequisiteQuestIds.Count == 0) return true;
            
            foreach (string prereqId in quest.prerequisiteQuestIds)
            {
                QuestData prereqQuest = GetQuest(prereqId);
                if (prereqQuest == null || prereqQuest.currentState != QuestState.Completed)
                {
                    return false;
                }
            }
            return true;
        }
        
        /// <summary>
        /// Update objective progress
        /// </summary>
        public void UpdateObjective(string questId, string objectiveId, int progress = 1)
        {
            QuestData quest = GetQuest(questId);
            if (quest == null) return;
            
            UpdateObjective(quest, objectiveId, progress);
        }
        
        /// <summary>
        /// Update objective progress with quest data
        /// </summary>
        public void UpdateObjective(QuestData quest, string objectiveId, int progress = 1)
        {
            if (quest.currentState != QuestState.Active) return;
            
            foreach (QuestObjective objective in quest.objectives)
            {
                if (objective.objectiveId == objectiveId)
                {
                    objective.currentCount = Mathf.Min(objective.targetCount, objective.currentCount + progress);
                    
                    if (objective.currentCount >= objective.targetCount)
                    {
                        objective.isComplete = true;
                    }
                    
                    OnObjectiveUpdated?.Invoke(quest, objective);
                    
                    // Check if all objectives complete
                    CheckQuestCompletion(quest);
                    break;
                }
            }
        }
        
        /// <summary>
        /// Complete an objective by ID
        /// </summary>
        public void CompleteObjective(string questId, string objectiveId)
        {
            UpdateObjective(questId, objectiveId, int.MaxValue);
        }
        
        /// <summary>
        /// Check if all objectives are complete
        /// </summary>
        protected virtual void CheckQuestCompletion(QuestData quest)
        {
            bool allComplete = true;
            
            foreach (QuestObjective objective in quest.objectives)
            {
                if (!objective.isComplete)
                {
                    allComplete = false;
                    break;
                }
            }
            
            if (allComplete)
            {
                CompleteQuest(quest);
            }
        }
        
        /// <summary>
        /// Complete a quest
        /// </summary>
        public void CompleteQuest(string questId)
        {
            QuestData quest = GetQuest(questId);
            if (quest != null)
            {
                CompleteQuest(quest);
            }
        }
        
        /// <summary>
        /// Complete a quest with quest data
        /// </summary>
        public void CompleteQuest(QuestData quest)
        {
            if (quest == null) return;
            
            quest.currentState = QuestState.Completed;
            activeQuests.Remove(quest);
            completedQuests.Add(quest);
            
            // Grant rewards
            GrantQuestRewards(quest);
            
            // Start next quest if exists
            if (!string.IsNullOrEmpty(quest.nextQuestId))
            {
                StartQuest(quest.nextQuestId);
            }
            
            OnQuestCompleted?.Invoke(quest);
        }
        
        /// <summary>
        /// Fail a quest
        /// </summary>
        public void FailQuest(string questId)
        {
            QuestData quest = GetQuest(questId);
            if (quest != null)
            {
                quest.currentState = QuestState.Failed;
                activeQuests.Remove(quest);
                OnQuestFailed?.Invoke(quest);
            }
        }
        
        /// <summary>
        /// Grant rewards from completed quest
        /// </summary>
        protected virtual void GrantQuestRewards(QuestData quest)
        {
            // Memory rewards
            foreach (string memoryId in quest.rewardMemoryIds)
            {
                MemoryData memory = GetMemoryById(memoryId);
                if (memory != null)
                {
                    MemoryManager.Instance?.AddMemory(memory);
                }
            }
            
            // Humanity reward
            if (quest.humanityReward > 0)
            {
                HumanityManager.Instance?.AddHumanity(quest.humanityReward);
            }
            
            // Bond rewards
            if (quest.bondRewards.Count > 0)
            {
                foreach (var bond in quest.bondRewards)
                {
                    BondManager.Instance?.ModifyBond(bond.Key, bond.Value);
                }
            }
        }
        
        /// <summary>
        /// Helper to get memory by ID (would connect to MemoryDatabase)
        /// </summary>
        protected virtual MemoryData GetMemoryById(string memoryId)
        {
            // Simplified - would load from Resources or asset database
            MemoryData[] memories = Resources.LoadAll<MemoryData>("");
            foreach (MemoryData memory in memories)
            {
                if (memory.memoryId == memoryId) return memory;
            }
            return null;
        }
        
        /// <summary>
        /// Get active objective text for display
        /// </summary>
        public List<string> GetActiveObjectiveTexts()
        {
            List<string> texts = new List<string>();
            
            if (currentActiveQuest != null)
            {
                foreach (QuestObjective obj in currentActiveQuest.objectives)
                {
                    if (!obj.isComplete)
                    {
                        texts.Add($"{obj.displayText} ({obj.currentCount}/{obj.targetCount})");
                    }
                }
            }
            
            return texts;
        }
        
        /// <summary>
        /// Check if a quest is complete
        /// </summary>
        public bool IsQuestComplete(string questId)
        {
            QuestData quest = GetQuest(questId);
            return quest != null && quest.currentState == QuestState.Completed;
        }
        
        /// <summary>
        /// Clear all quest progress (for new game)
        /// </summary>
        public void ResetAllQuests()
        {
            activeQuests.Clear();
            completedQuests.Clear();
            currentActiveQuest = null;
            
            foreach (QuestData quest in allQuests)
            {
                quest.currentState = QuestState.Locked;
                foreach (QuestObjective obj in quest.objectives)
                {
                    obj.currentCount = 0;
                    obj.isComplete = false;
                }
            }
            
            // Re-activate MQ-01
            QuestData mq01 = GetQuest("MQ-01");
            if (mq01 != null)
            {
                mq01.currentState = QuestState.Active;
                activeQuests.Add(mq01);
                currentActiveQuest = mq01;
            }
        }
    }
}
