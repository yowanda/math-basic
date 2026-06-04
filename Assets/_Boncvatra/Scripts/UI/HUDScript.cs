using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Boncvatra.Systems.Memory;

namespace Boncvatra.UI
{
    /// <summary>
    /// Main HUD display showing player status
    /// </summary>
    public class HUDScript : MonoBehaviour
    {
        [Header("Player Stats")]
        public Image healthBar;
        public Image focusBar;
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI focusText;
        
        [Header("Progression")]
        public Image humanityBar;
        public TextMeshProUGUI humanityStageText;
        public TextMeshProUGUI soulStateText;
        
        [Header("Memory")]
        public Image memorySlot1;
        public Image memorySlot2;
        public Image memorySlot3;
        public Image memorySlot4;
        public TextMeshProUGUI memoryCountText;
        
        [Header("Quest")]
        public TextMeshProUGUI questTitleText;
        public TextMeshProUGUI questObjectiveText;
        
        [Header("References")]
        public Player.PlayerController player;
        
        protected List<Image> memorySlots = new List<Image>();
        
        protected virtual void Start()
        {
            SetupMemorySlots();
            SubscribeToEvents();
        }
        
        protected virtual void SetupMemorySlots()
        {
            memorySlots.Add(memorySlot1);
            memorySlots.Add(memorySlot2);
            memorySlots.Add(memorySlot3);
            memorySlots.Add(memorySlot4);
        }
        
        protected virtual void SubscribeToEvents()
        {
            if (MemoryManager.Instance != null)
            {
                MemoryManager.Instance.OnMemoryAdded += UpdateMemoryDisplay;
            }
        }
        
        protected virtual void Update()
        {
            UpdateHealthBar();
            UpdateFocusBar();
            UpdateProgressionBars();
            UpdateQuestDisplay();
        }
        
        protected virtual void UpdateHealthBar()
        {
            if (player == null) return;
            
            float healthPercent = player.GetHealthPercent();
            healthBar.fillAmount = Mathf.Lerp(healthBar.fillAmount, healthPercent, 0.1f);
            
            if (healthText != null)
            {
                healthText.text = $"{(int)(healthPercent * 100)}%";
            }
        }
        
        protected virtual void UpdateFocusBar()
        {
            if (player == null) return;
            
            float focusPercent = player.GetFocusPercent();
            focusBar.fillAmount = Mathf.Lerp(focusBar.fillAmount, focusPercent, 0.1f);
            
            if (focusText != null)
            {
                focusText.text = $"{(int)(focusPercent * 100)}%";
            }
        }
        
        protected virtual void UpdateProgressionBars()
        {
            // Humanity bar
            if (Systems.Humanity.HumanityManager.Instance != null)
            {
                float humanityPercent = Systems.Humanity.HumanityManager.Instance.GetHumanityPercent();
                humanityBar.fillAmount = humanityPercent;
                
                if (humanityStageText != null)
                {
                    humanityStageText.text = Systems.Humanity.HumanityManager.Instance.GetStageDisplayName();
                }
            }
            
            // Soul state
            if (Systems.Soul.SoulManager.Instance != null && soulStateText != null)
            {
                soulStateText.text = Systems.Soul.SoulManager.Instance.GetStateDisplayName();
            }
        }
        
        protected virtual void UpdateMemoryDisplay(MemoryData memory)
        {
            // Update memory icon slots
            if (MemoryManager.Instance != null)
            {
                int count = MemoryManager.Instance.GetCapacityUsed();
                int capacity = MemoryManager.Instance.GetCapacity();
                
                if (memoryCountText != null)
                {
                    memoryCountText.text = $"{count}/{capacity}";
                }
            }
        }
        
        protected virtual void UpdateQuestDisplay()
        {
            if (Systems.Quest.QuestManager.Instance != null)
            {
                var quest = Systems.Quest.QuestManager.Instance.currentActiveQuest;
                if (quest != null)
                {
                    if (questTitleText != null)
                    {
                        questTitleText.text = quest.displayName;
                    }
                    
                    if (questObjectiveText != null)
                    {
                        var objectives = Systems.Quest.QuestManager.Instance.GetActiveObjectiveTexts();
                        if (objectives.Count > 0)
                        {
                            questObjectiveText.text = objectives[0];
                        }
                    }
                }
            }
        }
        
        protected virtual void OnDestroy()
        {
            if (MemoryManager.Instance != null)
            {
                MemoryManager.Instance.OnMemoryAdded -= UpdateMemoryDisplay;
            }
        }
    }
    
    /// <summary>
    /// Memory replacement UI when at capacity
    /// </summary>
    public class MemoryReplacementUI : MonoBehaviour
    {
        public GameObject panel;
        public Image newMemoryImage;
        public TextMeshProUGUI newMemoryName;
        public TextMeshProUGUI newMemoryQuote;
        public TextMeshProUGUI newMemoryDescription;
        
        public Transform oldMemoriesContainer;
        public GameObject memoryButtonPrefab;
        
        [Header("Config")]
        public bool isReplaceable = true;
        
        protected MemoryData newMemory;
        protected List<MemoryData> currentMemories = new List<MemoryData>();
        
        protected virtual void Start()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
        
        /// <summary>
        /// Show replacement screen
        /// </summary>
        public virtual void ShowReplacementScreen(MemoryData incomingMemory, List<MemoryData> availableToReplace)
        {
            newMemory = incomingMemory;
            currentMemories = availableToReplace;
            
            // Update UI
            if (newMemoryImage != null && incomingMemory.memoryImage != null)
            {
                newMemoryImage.sprite = incomingMemory.memoryImage;
            }
            
            if (newMemoryName != null)
            {
                newMemoryName.text = incomingMemory.displayName;
            }
            
            if (newMemoryQuote != null)
            {
                newMemoryQuote.text = incomingMemory.quote;
            }
            
            if (newMemoryDescription != null)
            {
                newMemoryDescription.text = incomingMemory.shortDescription;
            }
            
            // Populate old memories
            ClearOldMemoryButtons();
            foreach (MemoryData memory in availableToReplace)
            {
                CreateMemoryButton(memory);
            }
            
            // Show panel
            if (panel != null)
            {
                panel.SetActive(true);
                Time.timeScale = 0f; // Pause game
            }
            
            // Subscribe
            if (MemoryManager.Instance != null)
            {
                MemoryManager.Instance.OnReplacementRequired += HandleReplacement;
            }
        }
        
        protected virtual void ClearOldMemoryButtons()
        {
            if (oldMemoriesContainer != null)
            {
                foreach (Transform child in oldMemoriesContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        protected virtual void CreateMemoryButton(MemoryData memory)
        {
            if (oldMemoriesContainer == null || memoryButtonPrefab == null) return;
            
            GameObject button = Instantiate(memoryButtonPrefab, oldMemoriesContainer);
            
            // Setup button content
            Image img = button.GetComponentInChildren<Image>();
            if (img != null && memory.memoryImage != null)
            {
                img.sprite = memory.memoryImage;
            }
            
            TextMeshProUGUI[] texts = button.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0) texts[0].text = memory.displayName;
            if (texts.Length > 1) texts[1].text = memory.quote;
            
            // Add click handler
            Button btn = button.GetComponent<Button>();
            if (btn != null)
            {
                MemoryData capturedMemory = memory;
                btn.onClick.AddListener(() => SelectMemoryToReplace(capturedMemory));
            }
        }
        
        protected virtual void SelectMemoryToReplace(MemoryData oldMemory)
        {
            if (MemoryManager.Instance != null && newMemory != null)
            {
                MemoryManager.Instance.ReplaceMemory(newMemory, oldMemory);
            }
            
            CloseScreen();
        }
        
        protected virtual void CloseScreen()
        {
            if (panel != null)
            {
                panel.SetActive(false);
                Time.timeScale = 1f; // Resume game
            }
            
            if (MemoryManager.Instance != null)
            {
                MemoryManager.Instance.OnReplacementRequired -= HandleReplacement;
            }
        }
        
        protected virtual void HandleReplacement(MemoryData memory, MemoryData placeholder)
        {
            // Already handled or dismissed
        }
        
        /// <summary>
        /// Cancel replacement (keep current memories)
        /// </summary>
        public virtual void CancelReplacement()
        {
            CloseScreen();
        }
    }
}
