using System;
using System.Collections.Generic;
using UnityEngine;

namespace Boncvatra.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewDialogue", menuName = "Boncvatra/Dialogue")]
    public class DialogueData : ScriptableObject
    {
        [Header("Basic Info")]
        public string dialogueId;
        public string dialogueName;
        
        [Header("Participants")]
        public List<string> participantIds = new List<string>();
        
        [Header("Dialogue Nodes")]
        public List<DialogueNode> nodes = new List<DialogueNode>();
        
        [Header("Metadata")]
        public string triggerQuestId;
        public bool isRepeatable = false;
        public bool unlockMemoryOnComplete = false;
        public string memoryToUnlock;
    }

    [Serializable]
    public class DialogueNode
    {
        public string nodeId;
        public string speakerId; // "" means narration/narator
        
        [TextArea(2, 6)]
        public string dialogueText;
        
        public List<DialogueChoice> choices = new List<DialogueChoice>();
        
        // If no choices, this leads to the next node
        public string nextNodeId;
        
        [Header("Node Actions")]
        public List<NodeAction> actions = new List<NodeAction>();
        
        [Header("Conditions")]
        public List<NodeCondition> conditions = new List<NodeCondition>();
        
        public bool isEndNode = false;
    }

    [Serializable]
    public class DialogueChoice
    {
        public string choiceId;
        public string choiceText;
        
        [TextArea(2, 4)]
        public string choiceDescription; // Shown to player
        
        public string nextNodeId;
        
        // Branch conditions
        public List<NodeCondition> conditions = new List<NodeCondition>();
        
        // Effects of choosing
        public List<NodeAction> actions = new List<NodeAction>();
    }

    [Serializable]
    public class NodeCondition
    {
        public ConditionType conditionType = ConditionType.BondLevel;
        public string targetId;
        public ComparisonOperator op = ComparisonOperator.GreaterOrEqual;
        public int value;
    }

    [Serializable]
    public class NodeAction
    {
        public ActionType actionType = ActionType.None;
        public string targetId;
        public int value;
        public string stringValue;
    }

    public enum ConditionType
    {
        None,
        BondLevel,
        HasMemory,
        HumanityStage,
        SoulState,
        QuestState,
        HasItem
    }

    public enum ComparisonOperator
    {
        Equal,
        NotEqual,
        Greater,
        GreaterOrEqual,
        Less,
        LessOrEqual
    }

    public enum ActionType
    {
        None,
        UpdateBond,
        AddMemory,
        RemoveMemory,
        UpdateQuest,
        UpdateHumanity,
        UpdateSoul,
        UpdateEndingWeight,
        GiveItem,
        PlayCutscene
    }
}
