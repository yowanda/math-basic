using System.Collections;
using UnityEngine;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.Combat
{
    /// <summary>
    /// Projectile component for ranged skills
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Header("Configuration")]
        public float speed = 15f;
        public float lifetime = 3f;
        public float damage = 25f;
        public bool pierceThrough = false;
        public int maxPierceTargets = 3;
        
        [Header("Effects")]
        public GameObject hitVFX;
        public AudioClip hitSound;
        public float vfxLifetime = 2f;
        
        // Internal
        protected GameObject owner;
        protected float spawnTime;
        protected int currentPierceCount = 0;
        protected Vector3 direction;
        
        protected virtual void Update()
        {
            // Move forward
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
            
            // Lifetime check
            if (Time.time - spawnTime >= lifetime)
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Initialize projectile with parameters
        /// </summary>
        public virtual void Initialize(float damage, float speed, float lifetime, GameObject owner)
        {
            this.damage = damage;
            this.speed = speed;
            this.lifetime = lifetime;
            this.owner = owner;
            this.direction = transform.forward;
            this.spawnTime = Time.time;
        }
        
        /// <summary>
        /// Set projectile direction
        /// </summary>
        public void SetDirection(Vector3 dir)
        {
            direction = dir.normalized;
            transform.rotation = Quaternion.LookRotation(direction);
        }
        
        protected virtual void OnTriggerEnter(Collider other)
        {
            // Don't hit owner
            if (other.gameObject == owner) return;
            
            // Apply damage
            HealthComponent health = other.GetComponent<HealthComponent>();
            if (health != null && health.IsAlive())
            {
                DamageInfo damageInfo = new DamageInfo(owner, damage, DamageType.Bone, 10f);
                health.TakeDamage(damageInfo);
                
                // Spawn hit effect
                SpawnHitEffect(other.transform.position);
                
                if (!pierceThrough)
                {
                    Destroy(gameObject);
                }
                else
                {
                    currentPierceCount++;
                    if (currentPierceCount >= maxPierceTargets)
                    {
                        Destroy(gameObject);
                    }
                }
            }
        }
        
        protected virtual void SpawnHitEffect(Vector3 position)
        {
            if (hitVFX != null)
            {
                GameObject vfx = Instantiate(hitVFX, position, Quaternion.identity);
                Destroy(vfx, vfxLifetime);
            }
            
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, position);
            }
        }
    }
    
    /// <summary>
    /// Ground targeted projectile that moves toward a target point
    /// </summary>
    public class GroundTargetProjectile : Projectile
    {
        [Header("Ground Target")]
        public Vector3 targetPosition;
        public float arcHeight = 2f;
        
        protected Vector3 startPosition;
        protected float progress = 0f;
        
        public override void Initialize(float damage, float speed, float lifetime, GameObject owner)
        {
            base.Initialize(damage, speed, lifetime, owner);
            startPosition = transform.position;
            progress = 0f;
        }
        
        public void SetTargetPosition(Vector3 target)
        {
            targetPosition = target;
            direction = (target - transform.position).normalized;
        }
        
        protected override void Update()
        {
            progress += speed * Time.deltaTime / Vector3.Distance(startPosition, targetPosition);
            progress = Mathf.Clamp01(progress);
            
            // Calculate arc position
            Vector3 newPos = Vector3.Lerp(startPosition, targetPosition, progress);
            float arc = Mathf.Sin(progress * Mathf.PI) * arcHeight;
            newPos.y += arc;
            
            transform.position = newPos;
            
            // Lifetime check
            if (Time.time - spawnTime >= lifetime || progress >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
