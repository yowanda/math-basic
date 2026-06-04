using System;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewEnemy", menuName = "Boncvatra/Enemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Basic Info")]
        public string enemyId;
        public string displayName;
        [TextArea(2, 4)]
        public string description;
        
        [Header("Stats")]
        public float maxHP;
        public float damage;
        public float moveSpeed;
        public float attackRange;
        public float detectionRange;
        public float attackCooldown = 1.5f;
        
        [Header("Behavior")]
        public EnemyType enemyType = EnemyType.Standard;
        public bool canRangedAttack = false;
        public bool canDodge = false;
        
        [Header("Visuals")]
        public GameObject modelPrefab;
        public GameObject hitVFX;
        public AudioClip attackSound;
        public AudioClip deathSound;
        
        [Header("Death")]
        public GameObject deathVFX;
        
        [Header("Rewards")]
        public int expReward;
        public List<string> possibleMemoryDrops = new List<string>();
    }

    public enum EnemyType
    {
        Standard,
        Elite,
        Boss,
        MiniBoss
    }
}
