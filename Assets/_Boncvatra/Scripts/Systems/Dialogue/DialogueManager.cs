using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.Systems.Dialogue
{
    /// <summary>
    /// Manages dialogue conversations with characters
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }
        
        [Header("Current State")]
        public DialogueData currentDialogue;
        public int currentNodeIndex = 0;
        public bool isDialogueActive = false;
        public bool isChoiceActive = false;
        
        [Header("Events")]
        public event Action<DialogueData, DialogueNode> OnDialogueStarted;
        public event Action<DialogueData, DialogueNode> OnNodeChanged;
        public event Action<DialogueData> OnDialogueEnded;
        public event Action<DialogueNode, DialogueChoice> OnChoiceSelected;
        
        // UI Reference (would connect to DialogueUI)
        protected DialogueUI dialogueUI;
        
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
        /// Start a dialogue conversation
        /// </summary>
        public void StartDialogue(DialogueData dialogue)
        {
            if (dialogue == null || dialogue.nodes.Count == 0) return;
            
            currentDialogue = dialogue;
            currentNodeIndex = 0;
            isDialogueActive = true;
            isChoiceActive = false;
            
            // Show UI
            if (dialogueUI != null)
            {
                dialogueUI.Show();
            }
            
            OnDialogueStarted?.Invoke(dialogue, dialogue.nodes[0]);
            DisplayCurrentNode();
        }
        
        /// <summary>
        /// Advance to next dialogue node
        /// </summary>
        public void AdvanceDialogue()
        {
            if (!isDialogueActive || isChoiceActive) return;
            
            DialogueNode currentNode = GetCurrentNode();
            if (currentNode == null) return;
            
            // If node has choices, don't auto-advance
            if (currentNode.choices.Count > 0) return;
            
            // Check conditions
            if (!CheckNodeConditions(currentNode)) return;
            
            // Execute node actions
            ExecuteNodeActions(currentNode);
            
            // Check if this is the end
            if (currentNode.isEndNode || string.IsNullOrEmpty(currentNode.nextNodeId))
            {
                EndDialogue();
                return;
            }
            
            // Move to next node
            MoveToNode(currentNode.nextNodeId);
        }
        
        /// <summary>
        /// Select a dialogue choice
        /// </summary>
        public void SelectChoice(DialogueChoice choice)
        {
            if (!isDialogueActive || !isChoiceActive) return;
            
            // Execute choice actions
            foreach (NodeAction action in choice.actions)
            {
                ExecuteAction(action);
            }
            
            // Check if choice has next node
            if (string.IsNullOrEmpty(choice.nextNodeId))
            {
                EndDialogue();
                return;
            }
            
            // Hide choice UI
            isChoiceActive = false;
            if (dialogueUI != null)
            {
                dialogueUI.HideChoices();
            }
            
            OnChoiceSelected?.Invoke(GetCurrentNode(), choice);
            
            // Move to choice's next node
            MoveToNode(choice.nextNodeId);
        }
        
        /// <summary>
        /// End the dialogue
        /// </summary>
        public void EndDialogue()
        {
            if (currentDialogue != null)
            {
                OnDialogueEnded?.Invoke(currentDialogue);
            }
            
            isDialogueActive = false;
            isChoiceActive = false;
            currentDialogue = null;
            currentNodeIndex = -1;
            
            // Hide UI
            if (dialogueUI != null)
            {
                dialogueUI.Hide();
            }
        }
        
        protected virtual void DisplayCurrentNode()
        {
            DialogueNode node = GetCurrentNode();
            if (node == null) return;
            
            // Update UI
            if (dialogueUI != null)
            {
                dialogueUI.DisplayNode(node);
            }
            
            OnNodeChanged?.Invoke(currentDialogue, node);
            
            // Show choices if present
            if (node.choices.Count > 0)
            {
                isChoiceActive = true;
                if (dialogueUI != null)
                {
                    dialogueUI.DisplayChoices(node.choices);
                }
            }
        }
        
        protected virtual void MoveToNode(string nodeId)
        {
            for (int i = 0; i < currentDialogue.nodes.Count; i++)
            {
                if (currentDialogue.nodes[i].nodeId == nodeId)
                {
                    currentNodeIndex = i;
                    DisplayCurrentNode();
                    return;
                }
            }
            
            Debug.LogWarning($"Dialogue node '{nodeId}' not found");
            EndDialogue();
        }
        
        protected virtual DialogueNode GetCurrentNode()
        {
            if (currentDialogue == null) return null;
            if (currentNodeIndex < 0 || currentNodeIndex >= currentDialogue.nodes.Count) return null;
            
            return currentDialogue.nodes[currentNodeIndex];
        }
        
        protected virtual bool CheckNodeConditions(DialogueNode node)
        {
            if (node.conditions.Count == 0) return true;
            
            foreach (NodeCondition condition in node.conditions)
            {
                if (!EvaluateCondition(condition))
                {
                    return false;
                }
            }
            return true;
        }
        
        protected virtual bool EvaluateCondition(NodeCondition condition)
        {
            switch (condition.conditionType)
            {
                case ConditionType.BondLevel:
                    int bondVal = BondManager.Instance?.GetBondValue(condition.targetId) ?? 0;
                    return EvaluateComparison(bondVal, condition.op, condition.value);
                    
                case ConditionType.HasMemory:
                    return MemoryManager.Instance?.HasMemory(condition.targetId) ?? false;
                    
                case ConditionType.HumanityStage:
                    HumanityStage stage = HumanityManager.Instance?.currentStage ?? HumanityStage.Skeleton;
                    return EvaluateComparison((int)stage, condition.op, condition.value);
                    
                case ConditionType.SoulState:
                    SoulState state = SoulManager.Instance?.currentState ?? SoulState.Uncertain;
                    return EvaluateComparison((int)state, condition.op, condition.value);
                    
                case ConditionType.QuestState:
                    QuestData quest = QuestManager.Instance?.GetQuest(condition.targetId);
                    if (quest != null)
                    {
                        return EvaluateComparison((int)quest.currentState, condition.op, condition.value);
                    }
                    return false;
                    
                default:
                    return true;
            }
        }
        
        protected virtual bool EvaluateComparison(int value, ComparisonOperator op, int target)
        {
            return op switch
            {
                ComparisonOperator.Equal => value == target,
                ComparisonOperator.NotEqual => value != target,
                ComparisonOperator.Greater => value > target,
                ComparisonOperator.GreaterOrEqual => value >= target,
                ComparisonOperator.Less => value < target,
                ComparisonOperator.LessOrEqual => value <= target,
                _ => false
            };
        }
        
        protected virtual void ExecuteNodeActions(DialogueNode node)
        {
            foreach (NodeAction action in node.actions)
            {
                ExecuteAction(action);
            }
        }
        
        protected virtual void ExecuteAction(NodeAction action)
        {
            switch (action.actionType)
            {
                case ActionType.UpdateBond:
                    BondManager.Instance?.ModifyBond(action.targetId, action.value);
                    break;
                    
                case ActionType.AddMemory:
                    MemoryData memory = GetMemoryById(action.targetId);
                    if (memory != null)
                    {
                        MemoryManager.Instance?.AddMemory(memory);
                    }
                    break;
                    
                case ActionType.RemoveMemory:
                    MemoryData memoryToRemove = MemoryManager.Instance?.GetMemory(action.targetId);
                    if (memoryToRemove != null)
                    {
                        MemoryManager.Instance?.ReleaseMemory(memoryToRemove);
                    }
                    break;
                    
                case ActionType.UpdateQuest:
                    if (action.value == 1) // Complete
                    {
                        QuestManager.Instance?.CompleteQuest(action.targetId);
                    }
                    else if (action.value == 2) // Fail
                    {
                        QuestManager.Instance?.FailQuest(action.targetId);
                    }
                    else // Start
                    {
                        QuestManager.Instance?.StartQuest(action.targetId);
                    }
                    break;
                    
                case ActionType.UpdateHumanity:
                    if (action.value > 0)
                    {
                        HumanityManager.Instance?.AddHumanity(action.value);
                    }
                    else
                    {
                        HumanityManager.Instance?.RemoveHumanity(-action.value);
                    }
                    break;
                    
                case ActionType.UpdateSoul:
                    // Would update soul state
                    break;
                    
                case ActionType.UpdateEndingWeight:
                    // Would update ending weights
                    break;
            }
        }
        
        protected virtual MemoryData GetMemoryById(string memoryId)
        {
            MemoryData[] memories = Resources.LoadAll<MemoryData>("");
            foreach (MemoryData memory in memories)
            {
                if (memory.memoryId == memoryId) return memory;
            }
            return null;
        }
        
        /// <summary>
        /// Check if player can talk to a character
        /// </summary>
        public bool CanTalkTo(string characterId)
        {
            return isDialogueActive;
        }
    }
    
    /// <summary>
    /// Simple Dialogue UI interface (implement in UI scripts)
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        public virtual void Show() { gameObject.SetActive(true); }
        public virtual void Hide() { gameObject.SetActive(false); }
        public virtual void DisplayNode(DialogueNode node) { }
        public virtual void DisplayChoices(List<DialogueChoice> choices) { }
        public virtual void HideChoices() { }
    }
}
