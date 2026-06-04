using System;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewQuest", menuName = "Boncvatra/Quest")]
    public class QuestData : ScriptableObject
    {
        [Header("Basic Info")]
        public string questId;
        public string displayName;
        [TextArea(2, 4)]
        public string shortDescription;
        [TextArea(5, 10)]
        public string fullDescription;
        
        [Header("Classification")]
        public QuestType questType = QuestType.MainQuest;
        public int chapter;
        public int sequenceOrder;
        
        [Header("Requirements")]
        public List<string> prerequisiteQuestIds = new List<string>();
        public List<string> requiredMemoryIds = new List<string>();
        
        [Header("Objectives")]
        public List<QuestObjective> objectives = new List<QuestObjective>();
        
        [Header("Rewards")]
        public List<string> rewardMemoryIds = new List<string>();
        public int humanityReward;
        public int soulReward;
        public Dictionary<string, int> bondRewards = new Dictionary<string, int>();
        
        [Header("Flow")]
        public bool isOptional = false;
        public string nextQuestId;
        
        [Header("State")]
        [HideInInspector]
        public QuestState currentState = QuestState.Locked;
    }

    [Serializable]
    public class QuestObjective
    {
        public string objectiveId;
        public string displayText;
        public ObjectiveType objectiveType = ObjectiveType.Kill;
        public int targetCount;
        public int currentCount;
        public string targetTag;
        public string targetScene;
        public Vector3 targetPosition;
        public bool isComplete = false;
    }

    public enum QuestType
    {
        MainQuest,    // MQ
        SideQuest,    // SQ
        CharacterQuest // CQ
    }

    public enum ObjectiveType
    {
        Kill,
        Collect,
        Talk,
        Reach,
        Interact,
        Protect,
        Stealth
    }
}
