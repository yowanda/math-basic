using System.Collections;
using UnityEngine;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.ScriptableObjects
{
    /// <summary>
    /// Bone Spear - Primary ranged skill
    /// Throws a bone projectile that damages enemies
    /// </summary>
    [CreateAssetMenu(fileName = "SKL_BoneSpear", menuName = "Boncvatra/Skills/Bone Spear")]
    public class SKL_BoneSpear : SkillData
    {
        private void Awake()
        {
            skillId = "BoneSpear";
            displayName = "Lemparan Tulang";
            description = "Melempar tombak tulang ke musuh";
            
            skillPath = SkillPath.Bone;
            
            baseDamage = 30f;
            focusCost = 10f;
            cooldown = 1.5f;
            range = 15f;
            
            skillType = SkillType.RangedAttack;
            animationTrigger = "Cast";
            castTime = 0.4f;
        }
    }
    
    /// <summary>
    /// Bone Shield - Defensive skill
    /// Creates a temporary shield of bones
    /// </summary>
    [CreateAssetMenu(fileName = "SKL_BoneShield", menuName = "Boncvatra/Skills/Bone Shield")]
    public class SKL_BoneShield : SkillData
    {
        private void Awake()
        {
            skillId = "BoneShield";
            displayName = "Perisai Tulang";
            description = "Membuat perisai tulang sementara";
            
            skillPath = SkillPath.Bone;
            
            baseDamage = 0f;
            focusCost = 15f;
            cooldown = 8f;
            range = 0f;
            
            skillType = SkillType.SelfBuff;
            animationTrigger = "Cast";
            castTime = 0.5f;
        }
    }
    
    /// <summary>
    /// Bone Storm - AoE skill
    /// Creates a storm of bone fragments in an area
    /// </summary>
    [CreateAssetMenu(fileName = "SKL_BoneStorm", menuName = "Boncvatra/Skills/Bone Storm")]
    public class SKL_BoneStorm : SkillData
    {
        private void Awake()
        {
            skillId = "BoneStorm";
            displayName = "Badai Tulang";
            description = "Membuat badai tulang di area target";
            
            skillPath = SkillPath.Bone;
            
            baseDamage = 15f;
            focusCost = 25f;
            cooldown = 12f;
            range = 10f;
            
            skillType = SkillType.AoE;
            animationTrigger = "Cast";
            castTime = 0.8f;
        }
    }
}
