using System;
using System.Collections.Generic;
using Boncvatra.Core;

namespace Boncvatra.Data
{
    [Serializable]
    public class GameState
    {
        public HumanityStage humanityStage = HumanityStage.Skeleton;
        public SoulState soulState = SoulState.Uncertain;
        
        public List<string> activeMemoryIds = new List<string>();
        public List<string> releasedMemoryIds = new List<string>();
        
        public Dictionary<string, int> bondValues = new Dictionary<string, int>();
        public Dictionary<string, bool> questFlags = new Dictionary<string, bool>();
        public Dictionary<string, int> endingWeights = new Dictionary<string, int>();
        
        // Player stats
        public float currentHP;
        public float maxHP;
        public float focusPoints;
        public float maxFocusPoints;
        
        // Player position for saving
        public string currentScene = "VS_01_AwakeningRuins";
        
        // Initialize default values
        public void Initialize()
        {
            humanityStage = HumanityStage.Skeleton;
            soulState = SoulState.Uncertain;
            activeMemoryIds.Clear();
            releasedMemoryIds.Clear();
            bondValues.Clear();
            questFlags.Clear();
            endingWeights.Clear();
            
            maxHP = 100f;
            currentHP = maxHP;
            maxFocusPoints = 50f;
            focusPoints = maxFocusPoints;
            
            // Initialize ending weights
            endingWeights["home"] = 0;
            endingWeights["continuance"] = 0;
            endingWeights["echo"] = 0;
            endingWeights["ash"] = 0;
        }
    }
    
    [Serializable]
    public class Vector3Data
    {
        public float x, y, z;
        
        public Vector3Data() { }
        
        public Vector3Data(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        
        public UnityEngine.Vector3 ToVector3()
        {
            return new UnityEngine.Vector3(x, y, z);
        }
        
        public static Vector3Data FromVector3(UnityEngine.Vector3 v)
        {
            return new Vector3Data(v.x, v.y, v.z);
        }
    }
}
