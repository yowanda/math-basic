using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    /// <summary>
    /// First Voice - First memory acquired in the game
    /// The Wanderer hears a voice calling out in distress
    /// </summary>
    [CreateAssetMenu(fileName = "MEM_FirstVoice", menuName = "Boncvatra/Memories/First Voice")]
    public class MEM_FirstVoice : MemoryData
    {
        [Header("First Voice Memory")]
        public int memoryTypeVersion = 1;
        
        private void Awake()
        {
            memoryId = "FirstVoice";
            displayName = "Suara Pertama";
            shortDescription = "Suara yang memanggil...";
            category = MemoryCategory.Journey;
            tier = MemoryTier.Enduring;
            quote = "\"Tolong... ada yang bisa mendengar...\"";
            narrativePurpose = "This memory marks The Wanderer's first connection to the living world. " +
                            "The desperate plea 'Tolong' becomes a guiding thread throughout the game. " +
                            "It establishes that the Wanderer is not completely isolated and that their actions matter.";
            
            associatedCharacterId = "Hearth";
            
            // Ending weights
            homeWeight = 1;
            continuanceWeight = 0;
            echoWeight = 1;
            ashWeight = -1;
            
            // Effects
            effects = new List<MemoryEffect>
            {
                new MemoryEffect
                {
                    effectType = MemoryEffectType.HumanityGain,
                    value = 5f,
                    description = "Memori ini menambahkan sedikit rasa kemanusiaan"
                },
                new MemoryEffect
                {
                    effectType = MemoryEffectType.SoulGain,
                    value = 3f,
                    description = "Respons terhadap penderitaan orang lain memperkuat jiwa"
                }
            };
            
            memoryColor = new Color(0.8f, 0.6f, 0.4f);
        }
    }
    
    /// <summary>
    /// Rain Shelter - Memory of finding respite from the endless storm
    /// </summary>
    [CreateAssetMenu(fileName = "MEM_RainShelter", menuName = "Boncvatra/Memories/Rain Shelter")]
    public class MEM_RainShelter : MemoryData
    {
        private void Awake()
        {
            memoryId = "RainShelter";
            displayName = "Pelukan Hujan";
            shortDescription = "Tempat berlindung dari hujan";
            category = MemoryCategory.Personal;
            tier = MemoryTier.Fragile;
            quote = "Hujan tidak bisa menyentuhku di sini...";
            narrativePurpose = "A moment of temporary peace. The Wanderer finds shelter and remembers what it feels like " +
                            "to be protected from the harsh world. This memory can be released but tends to linger.";
            
            associatedCharacterId = "";
            
            // Ending weights
            homeWeight = 1;
            continuanceWeight = 0;
            echoWeight = 0;
            ashWeight = 0;
            
            effects = new List<MemoryEffect>
            {
                new MemoryEffect
                {
                    effectType = MemoryEffectType.MaxHPBonus,
                    value = 5f,
                    description = "Kenangan tentang keamanan membuat tubuh lebih kuat"
                }
            };
            
            memoryColor = new Color(0.4f, 0.6f, 0.8f);
        }
    }
    
    /// <summary>
    /// Empty Chair - Memory of finding someone's abandoned chair
    /// </summary>
    [CreateAssetMenu(fileName = "MEM_EmptyChair", menuName = "Boncvatra/Memories/Empty Chair")]
    public class MEM_EmptyChair : MemoryData
    {
        private void Awake()
        {
            memoryId = "EmptyChair";
            displayName = "Kursi Kosong";
            shortDescription = "Seseorang pernah duduk di sini";
            category = MemoryCategory.Identity;
            tier = MemoryTier.Defining;
            quote = "Kursi ini masih hangat...";
            narrativePurpose = "An empty chair suggests someone was here recently. Who sat here? Where did they go? " +
                            "This memory confronts The Wanderer with questions about their own identity and the life they may have lost.";
            
            associatedCharacterId = "";
            
            // Ending weights
            homeWeight = -1;
            continuanceWeight = 2;
            echoWeight = 1;
            ashWeight = 0;
            
            effects = new List<MemoryEffect>
            {
                new MemoryEffect
                {
                    effectType = MemoryEffectType.SoulGain,
                    value = 5f,
                    description = "Pertanyaan tentang identitas memperkuat jiwa"
                },
                new MemoryEffect
                {
                    effectType = MemoryEffectType.DamageBonus,
                    value = 5f,
                    description = "Memori yang menyakitkan bisa menjadi senjata"
                }
            };
            
            memoryColor = new Color(0.6f, 0.4f, 0.4f);
        }
    }
}
