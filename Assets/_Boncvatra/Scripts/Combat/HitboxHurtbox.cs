using System;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Combat;

namespace Boncvatra.Combat
{
    /// <summary>
    /// Hitbox component - triggers damage to hurtboxes it overlaps
    /// </summary>
    public class Hitbox : MonoBehaviour
    {
        [Header("Configuration")]
        public GameObject owner;
        public DamageInfo damageInfo;
        public bool isActive = true;
        
        [Header("Hit Detection")]
        public LayerMask hitLayers = ~0; // All layers by default
        public float hitCooldown = 0.1f; // Prevent rapid hits to same target
        public int maxHitsPerActivation = 1;
        
        // Events
        public event Action<GameObject, DamageInfo> OnHit;
        
        // Internal
        private HashSet<GameObject> recentlyHitTargets = new HashSet<GameObject>();
        private int currentHitCount = 0;
        
        protected virtual void Start()
        {
            // If no owner set, use parent
            if (owner == null && transform.parent != null)
            {
                owner = transform.parent.gameObject;
            }
        }
        
        protected virtual void OnEnable()
        {
            currentHitCount = 0;
            recentlyHitTargets.Clear();
        }
        
        protected virtual void Update()
        {
            // Cleanup old entries from recently hit list
            if (recentlyHitTargets.Count > 0)
            {
                recentlyHitTargets.Clear(); // Simplified, could add timer per target
            }
        }
        
        protected virtual void OnTriggerEnter(Collider other)
        {
            if (!isActive) return;
            if (currentHitCount >= maxHitsPerActivation) return;
            
            // Check if target has hurtbox
            Hurtbox hurtbox = other.GetComponent<Hurtbox>();
            if (hurtbox == null) return;
            
            // Check if already hit this target recently
            if (recentlyHitTargets.Contains(other.gameObject)) return;
            
            // Check if target is valid (not owner, correct layer, etc.)
            if (!IsValidTarget(other.gameObject)) return;
            
            // Apply damage
            ApplyDamageToHurtbox(hurtbox);
        }
        
        protected virtual bool IsValidTarget(GameObject target)
        {
            // Don't hit ourselves or our owner
            if (target == owner) return false;
            
            // Check layer mask
            if ((hitLayers.value & (1 << target.layer)) == 0) return false;
            
            // Check if owner is valid (ignore friendly fire in simple version)
            return true;
        }
        
        protected virtual void ApplyDamageToHurtbox(Hurtbox hurtbox)
        {
            if (hurtbox.CanBeHitBy(owner))
            {
                // Update damage info source
                DamageInfo info = damageInfo;
                info.source = owner;
                
                // Apply damage
                hurtbox.TakeDamage(info);
                
                // Track hit
                recentlyHitTargets.Add(hurtbox.gameObject);
                currentHitCount++;
                
                // Trigger event
                OnHit?.Invoke(hurtbox.gameObject, info);
                
                // Deactivate if max hits reached
                if (currentHitCount >= maxHitsPerActivation)
                {
                    Deactivate();
                }
            }
        }
        
        public void Activate()
        {
            isActive = true;
            currentHitCount = 0;
        }
        
        public void Deactivate()
        {
            isActive = false;
        }
        
        public void SetDamage(float damage, DamageType type = DamageType.Physical)
        {
            damageInfo = new DamageInfo(owner, damage, type);
        }
    }
    
    /// <summary>
    /// Hurtbox component - receives damage from hitboxes
    /// </summary>
    public class Hurtbox : MonoBehaviour
    {
        [Header("Configuration")]
        public GameObject owner;
        public HealthComponent healthComponent;
        public List<string> ignoreSourceTags = new List<string>();
        
        // Internal
        protected HashSet<GameObject> recentlyHitBy = new HashSet<GameObject>();
        
        protected virtual void Start()
        {
            // If no owner set, use parent
            if (owner == null && transform.parent != null)
            {
                owner = transform.parent.gameObject;
            }
            
            // Get health component from owner if not assigned
            if (healthComponent == null && owner != null)
            {
                healthComponent = owner.GetComponent<HealthComponent>();
            }
        }
        
        public virtual bool CanBeHitBy(GameObject source)
        {
            if (source == null) return false;
            if (source == owner) return false;
            if (recentlyHitBy.Contains(source)) return false;
            
            // Check ignore tags
            if (ignoreSourceTags.Count > 0)
            {
                foreach (string tag in ignoreSourceTags)
                {
                    if (source.CompareTag(tag)) return false;
                }
            }
            
            return true;
        }
        
        public virtual void TakeDamage(DamageInfo damageInfo)
        {
            if (healthComponent != null)
            {
                healthComponent.TakeDamage(damageInfo);
                
                // Add to recently hit list temporarily
                StartCoroutine(ClearHitTracking(damageInfo.source));
            }
        }
        
        protected virtual System.Collections.IEnumerator ClearHitTracking(GameObject source)
        {
            if (source != null)
            {
                recentlyHitBy.Add(source);
                yield return new WaitForSeconds(0.5f);
                recentlyHitBy.Remove(source);
            }
        }
        
        public void AddIgnoreTag(string tag)
        {
            if (!ignoreSourceTags.Contains(tag))
            {
                ignoreSourceTags.Add(tag);
            }
        }
        
        public void RemoveIgnoreTag(string tag)
        {
            ignoreSourceTags.Remove(tag);
        }
    }
}
