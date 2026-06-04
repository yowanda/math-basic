using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    /// <summary>
    /// MQ-01: Awakening - The Wanderer awakens in ruins
    /// </summary>
    [CreateAssetMenu(fileName = "QUEST_MQ01", menuName = "Boncvatra/Quests/MQ-01 Awakening")]
    public class QUEST_MQ01 : QuestData
    {
        private void Awake()
        {
            questId = "MQ-01";
            displayName = "Bangkit dari abu";
            shortDescription = "Bangun dari kuburan tulang...";
            fullDescription = "Kamu adalah tulang yang berjalan, tulang yang tertidur di reruntuhan. " +
                            "Sekarang kamu harus bangun dan bergerak. Ke mana? Kamu belum tahu. " +
                            "Tapi ada sesuatu yang menarik perhatianmu - suara di kejauhan.";
            
            questType = QuestType.MainQuest;
            chapter = 0;
            sequenceOrder = 1;
            
            isOptional = false;
            nextQuestId = "MQ-02";
            
            // Objectives
            objectives = new List<QuestObjective>
            {
                new QuestObjective
                {
                    objectiveId = "MQ-01_Obj1",
                    displayText = "Bangun dari posisi berbaring",
                    objectiveType = ObjectiveType.Interact,
                    targetCount = 1
                },
                new QuestObjective
                {
                    objectiveId = "MQ-01_Obj2", 
                    displayText = "Keluarlah dari reruntuhan",
                    objectiveType = ObjectiveType.Reach,
                    targetCount = 1
                }
            };
            
            // Rewards
            humanityReward = 2;
            soulReward = 1;
        }
    }
    
    /// <summary>
    /// MQ-02: First Contact - Encounter first enemy
    /// </summary>
    [CreateAssetMenu(fileName = "QUEST_MQ02", menuName = "Boncvatra/Quests/MQ-02 First Contact")]
    public class QUEST_MQ02 : QuestData
    {
        private void Awake()
        {
            questId = "MQ-02";
            displayName = "Kontak Pertama";
            shortDescription = "Makhluk abu menyerang...";
            fullDescription = "Sesuatu bergerak di kegelapan - makhluk yang terbuat dari abu dan tulang. " +
                            "Mereka bukan hidup, tapi juga bukan mati. Mereka adalah bayangan dari entropy itu sendiri. " +
                            "Lari... atau melawan.";
            
            questType = QuestType.MainQuest;
            chapter = 1;
            sequenceOrder = 2;
            
            prerequisiteQuestIds = new List<string> { "MQ-01" };
            isOptional = false;
            nextQuestId = "MQ-03";
            
            objectives = new List<QuestObjective>
            {
                new QuestObjective
                {
                    objectiveId = "MQ-02_Obj1",
                    displayText = "Bertahan hidup saat Ash Crawler menyerang",
                    objectiveType = ObjectiveType.Kill,
                    targetCount = 1,
                    targetTag = "Enemy"
                }
            };
            
            // Rewards
            rewardMemoryIds = new List<string> { "FirstVoice" };
            humanityReward = 5;
            soulReward = 2;
        }
    }
    
    /// <summary>
    /// MQ-03: First Voice - Hear the first voice
    /// </summary>
    [CreateAssetMenu(fileName = "QUEST_MQ03", menuName = "Boncvatra/Quests/MQ-03 First Voice")]
    public class QUEST_MQ03 : QuestData
    {
        private void Awake()
        {
            questId = "MQ-03";
            displayName = "Suara Pertama";
            shortDescription = "\"Tolong...\"";
            fullDescription = "\"Tolong... ada yang bisa mendengar...\" - suara itu meminta bantuan. " +
                            "Seseorang di luar sana butuh kamu. Apakah kamu akan menjawab? " +
                            "Apakah kamu bisa menjawab? Kamu hanya tulang...";
            
            questType = QuestType.MainQuest;
            chapter = 1;
            sequenceOrder = 3;
            
            prerequisiteQuestIds = new List<string> { "MQ-02" };
            isOptional = false;
            nextQuestId = "MQ-04";
            
            objectives = new List<QuestObjective>
            {
                new QuestObjective
                {
                    objectiveId = "MQ-03_Obj1",
                    displayText = "Ikuti suara itu",
                    objectiveType = ObjectiveType.Reach,
                    targetCount = 1
                },
                new QuestObjective
                {
                    objectiveId = "MQ-03_Obj2",
                    displayText = "Bantu orang yang membutuhkan",
                    objectiveType = ObjectiveType.Protect,
                    targetCount = 1
                },
                new QuestObjective
                {
                    objectiveId = "MQ-03_Obj3",
                    displayText = "Dengarkan dengan seksama",
                    objectiveType = ObjectiveType.Talk,
                    targetCount = 1
                }
            };
            
            // Unlocks First Voice memory
            rewardMemoryIds = new List<string> { "FirstVoice" };
            humanityReward = 8;
            soulReward = 3;
            
            bondRewards = new Dictionary<string, int>
            {
                { "Hearth", 10 }
            };
        }
    }
}
