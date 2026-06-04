using System;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewSkill", menuName = "Boncvatra/Skill")]
    public class SkillData : ScriptableObject
    {
        [Header("Basic Info")]
        public string skillId;
        public string displayName;
        public SkillPath skillPath;
        [TextArea(2, 4)]
        public string description;
        
        [Header("Combat Stats")]
        public float baseDamage;
        public float focusCost;
        public float cooldown;
        public float range;
        
        [Header("Behavior")]
        public SkillType skillType = SkillType.MeleeAttack;
        public GameObject vfxPrefab;
        public AudioClip castSound;
        
        [Header("Projectile (if applicable)")]
        public GameObject projectilePrefab;
        public float projectileSpeed = 10f;
        public float projectileLifetime = 3f;
        
        [Header("Animation")]
        public string animationTrigger = "Cast";
        public float castTime = 0.5f;
    }

    public enum SkillType
    {
        MeleeAttack,
        RangedAttack,
        SelfBuff,
        AoE,
        Summon
    }
}
