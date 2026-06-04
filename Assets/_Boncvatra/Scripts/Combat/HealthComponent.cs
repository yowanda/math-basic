using System;
using System.Collections;
using UnityEngine;
using Boncvatra.Core;

namespace Boncvatra.Combat
{
    /// <summary>
    /// Damage information passed between attacker and defender
    /// </summary>
    [Serializable]
    public class DamageInfo
    {
        public GameObject source; // Who dealt the damage
        public float amount;
        public DamageType damageType;
        public float staggerValue;
        public string memoryInteraction; // Optional memory ID this damage is tied to
        
        public DamageInfo()
        {
            source = null;
            amount = 0f;
            damageType = DamageType.Physical;
            staggerValue = 0f;
            memoryInteraction = "";
        }
        
        public DamageInfo(float amount, DamageType damageType = DamageType.Physical)
        {
            this.source = null;
            this.amount = amount;
            this.damageType = damageType;
            this.staggerValue = 0f;
            this.memoryInteraction = "";
        }
        
        public DamageInfo(GameObject source, float amount, DamageType damageType = DamageType.Physical, float staggerValue = 0f)
        {
            this.source = source;
            this.amount = amount;
            this.damageType = damageType;
            this.staggerValue = staggerValue;
            this.memoryInteraction = "";
        }
    }
    
    public enum DamageType
    {
        Physical,
        Bone,     // From skeleton abilities
        Blood,    // From blood abilities
        Soul,     // From soul abilities
        True      // Ignores defense
    }
    
    /// <summary>
    /// Component that manages HP and damage reception
    /// </summary>
    public class HealthComponent : MonoBehaviour
    {
        [Header("Stats")]
        public float maxHP = 100f;
        public float currentHP;
        
        [Header("Stagger")]
        public float maxStagger = 100f;
        public float currentStagger;
        
        [Header("Invulnerability")]
        public float invulnerabilityDuration = 0.5f;
        public bool isInvulnerable = false;
        
        [Header("Death")]
        public GameObject deathVFX;
        public bool destroyOnDeath = false;
        public float destroyDelay = 2f;
        
        // Events
        public event Action<float, float> OnHealthChanged; // current, max
        public event Action OnDeath;
        public event Action<DamageInfo> OnDamageReceived;
        public event Action<float> OnStaggerAdded;
        
        // References
        protected Animator animator;
        protected bool isDead = false;
        
        protected virtual void Awake()
        {
            currentHP = maxHP;
            currentStagger = 0f;
            animator = GetComponent<Animator>();
        }
        
        public virtual void TakeDamage(DamageInfo damageInfo)
        {
            if (isDead || isInvulnerable) return;
            
            // Calculate actual damage (simplified - can add defense calculations here)
            float actualDamage = CalculateDamage(damageInfo);
            
            currentHP = Mathf.Max(0, currentHP - actualDamage);
            
            // Add stagger
            currentStagger = Mathf.Min(maxStagger, currentStagger + damageInfo.staggerValue);
            
            // Check for stagger
            if (currentStagger >= maxStagger)
            {
                TriggerStagger();
            }
            
            // Trigger invulnerability
            StartCoroutine(InvulnerabilityCoroutine());
            
            // Update HUD
            OnHealthChanged?.Invoke(currentHP, maxHP);
            OnDamageReceived?.Invoke(damageInfo);
            
            // Check for death
            if (currentHP <= 0)
            {
                Die();
            }
        }
        
        protected virtual float CalculateDamage(DamageInfo damageInfo)
        {
            // Add defense calculations here if needed
            return damageInfo.amount;
        }
        
        public virtual void Heal(float amount)
        {
            if (isDead) return;
            
            float oldHP = currentHP;
            currentHP = Mathf.Min(maxHP, currentHP + amount);
            
            OnHealthChanged?.Invoke(currentHP, maxHP);
        }
        
        public virtual void AddStagger(float value)
        {
            if (isDead) return;
            
            currentStagger = Mathf.Min(maxStagger, currentStagger + value);
            OnStaggerAdded?.Invoke(currentStagger);
            
            if (currentStagger >= maxStagger)
            {
                TriggerStagger();
            }
        }
        
        protected virtual void TriggerStagger()
        {
            // Play stagger animation, interrupt attacks, etc.
            if (animator != null)
            {
                animator.SetTrigger("Stagger");
            }
            currentStagger = 0f;
        }
        
        protected virtual void Die()
        {
            if (isDead) return;
            
            isDead = true;
            
            if (animator != null)
            {
                animator.SetTrigger("Death");
            }
            
            OnDeath?.Invoke();
            
            if (deathVFX != null)
            {
                Instantiate(deathVFX, transform.position, Quaternion.identity);
            }
            
            if (destroyOnDeath)
            {
                Destroy(gameObject, destroyDelay);
            }
        }
        
        protected virtual IEnumerator InvulnerabilityCoroutine()
        {
            isInvulnerable = true;
            yield return new WaitForSeconds(invulnerabilityDuration);
            isInvulnerable = false;
        }
        
        public bool IsAlive()
        {
            return !isDead;
        }
        
        public float GetHealthPercent()
        {
            return maxHP > 0 ? currentHP / maxHP : 0f;
        }
    }
}
