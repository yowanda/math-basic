using UnityEngine;

namespace Boncvatra.Art
{
    /// <summary>
    /// Placeholder prefab untuk Wanderer - karakter utama
    /// Gunakan CH001_Wanderer_Portraits.png sebagai reference
    /// </summary>
    public class PF_CH001_Wanderer_Concept : MonoBehaviour
    {
        [Header("Concept Reference")]
        public Sprite characterSprite;
        public RuntimeAnimatorController animatorController;
        
        [Header("Character Config")]
        public float moveSpeed = 5f;
        public float runSpeed = 8f;
        public float health = 100f;
        
        private void Awake()
        {
            Debug.Log("[Wanderer] Concept prefab initialized - awaiting final model");
        }
    }
    
    /// <summary>
    /// Placeholder prefab untuk Hearth - karakter NPC
    /// Gunakan CH002_Hearth.png sebagai reference
    /// </summary>
    public class PF_CH002_Hearth_Concept : MonoBehaviour
    {
        [Header("Concept Reference")]
        public Sprite characterSprite;
        public RuntimeAnimatorController animatorController;
        
        [Header("NPC Config")]
        public string npcName = "Hearth";
        public bool canTalk = true;
        
        private void Awake()
        {
            Debug.Log("[Hearth] Concept prefab initialized - NPC helper character");
        }
    }
    
    /// <summary>
    /// Placeholder prefab untuk Ash Crawler - musuh standar
    /// Gunakan EN001_AshCrawler.png sebagai reference
    /// </summary>
    public class PF_EN001_AshCrawler_Concept : MonoBehaviour
    {
        [Header("Concept Reference")]
        public Sprite enemySprite;
        public RuntimeAnimatorController animatorController;
        
        [Header("Enemy Config")]
        public float health = 50f;
        public float damage = 10f;
        public float moveSpeed = 3f;
        
        private void Awake()
        {
            Debug.Log("[AshCrawler] Concept prefab initialized - basic enemy");
        }
    }
    
    /// <summary>
    /// Placeholder prefab untuk Hollow Beast - boss prototype
    /// Gunakan BOSS001_HollowBeast.png sebagai reference
    /// </summary>
    public class PF_BOSS001_HollowBeast_Concept : MonoBehaviour
    {
        [Header("Concept Reference")]
        public Sprite bossSprite;
        public RuntimeAnimatorController animatorController;
        
        [Header("Boss Config")]
        public float health = 500f;
        public float damage = 30f;
        public float moveSpeed = 2f;
        public string bossName = "Hollow Beast";
        
        private void Awake()
        {
            Debug.Log("[HollowBeast] Concept prefab initialized - boss prototype");
        }
    }
    
    /// <summary>
    /// Placeholder prefab untuk Memory Journal UI
    /// Gunakan UI002_MemoryJournal.png sebagai reference
    /// </summary>
    public class PF_UI_MemoryJournal_Concept : MonoBehaviour
    {
        [Header("Concept Reference")]
        public Sprite uiBackground;
        public GameObject memorySlotPrefab;
        
        [Header("UI Config")]
        public int maxMemorySlots = 4;
        public Color themeColor = Color.white;
        
        private void Awake()
        {
            Debug.Log("[MemoryJournal] Concept prefab initialized - memory UI placeholder");
        }
    }
}
