using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Boncvatra.Core;
using Boncvatra.ScriptableObjects;
using Boncvatra.Combat;

namespace Boncvatra.Player
{
    /// <summary>
    /// Main player controller for Boncvatra - handles movement, combat, and abilities
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float runSpeed = 8f;
        public float rotationSpeed = 10f;
        public float groundCheckDistance = 0.2f;
        public LayerMask groundLayer = ~0;
        
        [Header("Combat")]
        public float lightAttackDamage = 25f;
        public float heavyAttackDamage = 50f;
        public float dodgeCost = 15f;
        public float dodgeInvulnerability = 0.3f;
        public float dodgeDistance = 3f;
        public float attackCooldown = 0.3f;
        
        [Header("Focus (Stamina)")]
        public float maxFocus = 50f;
        public float currentFocus;
        public float focusRegenRate = 10f;
        public float focusRegenDelay = 1f;
        
        [Header("Skills")]
        public SkillData[] equippedSkills = new SkillData[4];
        public int currentSkillIndex = 0;
        public float skillCooldown = 0f;
        
        [Header("References")]
        public Camera mainCamera;
        public Animator animator;
        public HealthComponent healthComponent;
        
        [Header("Targeting")]
        public float lockOnRange = 15f;
        public GameObject currentTarget;
        public bool isLockOnActive = false;
        
        // Components
        protected CharacterController characterController;
        protected Vector3 moveDirection;
        protected Vector3 lookDirection;
        
        // State
        protected bool isMoving = false;
        protected bool isRunning = false;
        protected bool isAttacking = false;
        protected bool isDodging = false;
        protected bool isCasting = false;
        protected bool canAct = true;
        
        // Timers
        protected float lastAttackTime = 0f;
        protected float lastFocusUseTime = 0f;
        protected float lastDodgeTime = 0f;
        
        // Events
        public event Action OnAttackPerformed;
        public event Action OnDodgePerformed;
        public event Action<SkillData> OnSkillCast;
        public event Action OnDeath;
        
        protected virtual void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponent<Animator>();
            if (healthComponent == null) healthComponent = GetComponent<HealthComponent>();
            
            currentFocus = maxFocus;
            
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            
            // Subscribe to death
            healthComponent.OnDeath += HandleDeath;
        }
        
        protected virtual void Update()
        {
            if (!canAct) return;
            
            HandleFocusRegeneration();
            UpdateTimers();
            HandleLockOn();
        }
        
        /// <summary>
        /// Move in direction relative to camera
        /// </summary>
        public void Move(Vector2 input)
        {
            if (!canAct || isDodging || isCasting) return;
            
            Vector3 forward = mainCamera.transform.forward;
            Vector3 right = mainCamera.transform.right;
            
            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();
            
            moveDirection = (forward * input.y + right * input.x).normalized;
            
            // Update animator
            bool isMovingInput = input.magnitude > 0.1f;
            animator.SetBool("IsMoving", isMovingInput);
            animator.SetFloat("MoveSpeed", input.magnitude);
            
            // Move
            isMoving = isMovingInput;
            characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
            
            // Rotate towards movement
            if (isMovingInput)
            {
                lookDirection = moveDirection;
                RotateTowards(lookDirection);
            }
        }
        
        /// <summary>
        /// Start running
        /// </summary>
        public void StartRun()
        {
            if (!isMoving) return;
            isRunning = true;
        }
        
        /// <summary>
        /// Stop running
        /// </summary>
        public void StopRun()
        {
            isRunning = false;
        }
        
        /// <summary>
        /// Perform light attack
        /// </summary>
        public void LightAttack()
        {
            if (!canAct || isAttacking || isDodging || Time.time - lastAttackTime < attackCooldown) return;
            
            StartCoroutine(AttackCoroutine("LightAttack", lightAttackDamage));
        }
        
        /// <summary>
        /// Perform heavy attack
        /// </summary>
        public void HeavyAttack()
        {
            if (!canAct || isAttacking || isDodging || Time.time - lastAttackTime < attackCooldown) return;
            
            StartCoroutine(AttackCoroutine("HeavyAttack", heavyAttackDamage));
        }
        
        protected virtual IEnumerator AttackCoroutine(string animationTrigger, float damage)
        {
            isAttacking = true;
            canAct = false;
            lastAttackTime = Time.time;
            
            // Play animation
            animator.SetTrigger(animationTrigger);
            
            // Wait for hit frame
            yield return new WaitForSeconds(0.3f);
            
            // Apply damage at hit frame (simplified - would use hitbox)
            ApplyAttackDamage(damage);
            
            // Wait for recovery
            yield return new WaitForSeconds(0.2f);
            
            isAttacking = false;
            canAct = true;
            
            OnAttackPerformed?.Invoke();
        }
        
        protected virtual void ApplyAttackDamage(float damage)
        {
            if (currentTarget != null && isLockOnActive)
            {
                HealthComponent targetHealth = currentTarget.GetComponent<HealthComponent>();
                if (targetHealth != null)
                {
                    DamageInfo damageInfo = new DamageInfo(gameObject, damage, DamageType.Physical, 10f);
                    targetHealth.TakeDamage(damageInfo);
                }
            }
        }
        
        /// <summary>
        /// Perform dodge/roll
        /// </summary>
        public void Dodge(Vector2 input)
        {
            if (!canAct || isAttacking || isDodging) return;
            if (currentFocus < dodgeCost) return;
            
            StartCoroutine(DodgeCoroutine(input));
        }
        
        protected virtual IEnumerator DodgeCoroutine(Vector2 input)
        {
            isDodging = true;
            lastDodgeTime = Time.time;
            ConsumeFocus(dodgeCost);
            
            // Calculate dodge direction
            Vector3 dodgeDir = transform.forward;
            if (input.magnitude > 0.1f)
            {
                Vector3 forward = mainCamera.transform.forward;
                Vector3 right = mainCamera.transform.right;
                forward.y = 0;
                right.y = 0;
                dodgeDir = (forward * input.y + right * input.x).normalized;
            }
            
            // Play animation
            animator.SetTrigger("Dodge");
            
            // Make invulnerable
            healthComponent.isInvulnerable = true;
            
            // Move in dodge direction
            float elapsed = 0f;
            while (elapsed < dodgeInvulnerability)
            {
                characterController.Move(dodgeDir * dodgeDistance / dodgeInvulnerability * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            healthComponent.isInvulnerable = false;
            isDodging = false;
            
            OnDodgePerformed?.Invoke();
        }
        
        /// <summary>
        /// Use current equipped skill
        /// </summary>
        public void UseSkill()
        {
            if (!canAct || isCasting) return;
            if (currentSkillIndex >= equippedSkills.Length) return;
            
            SkillData skill = equippedSkills[currentSkillIndex];
            if (skill == null) return;
            if (skillCooldown > 0) return;
            if (currentFocus < skill.focusCost) return;
            
            StartCoroutine(CastSkillCoroutine(skill));
        }
        
        /// <summary>
        /// Select a skill by index
        /// </summary>
        public void SelectSkill(int index)
        {
            if (index >= 0 && index < equippedSkills.Length)
            {
                currentSkillIndex = index;
            }
        }
        
        protected virtual IEnumerator CastSkillCoroutine(SkillData skill)
        {
            isCasting = true;
            canAct = false;
            
            ConsumeFocus(skill.focusCost);
            skillCooldown = skill.cooldown;
            
            // Play animation
            animator.SetTrigger(skill.animationTrigger);
            
            yield return new WaitForSeconds(skill.castTime);
            
            // Execute skill effect
            ExecuteSkill(skill);
            
            yield return new WaitForSeconds(0.2f);
            
            isCasting = false;
            canAct = true;
            
            OnSkillCast?.Invoke(skill);
        }
        
        protected virtual void ExecuteSkill(SkillData skill)
        {
            switch (skill.skillType)
            {
                case SkillType.RangedAttack:
                    // Spawn projectile
                    if (skill.projectilePrefab != null)
                    {
                        Vector3 spawnPos = transform.position + transform.forward + Vector3.up;
                        GameObject proj = Instantiate(skill.projectilePrefab, spawnPos, Quaternion.LookRotation(transform.forward));
                        
                        Projectile projComp = proj.GetComponent<Projectile>();
                        if (projComp != null)
                        {
                            projComp.Initialize(skill.baseDamage, skill.projectileSpeed, skill.projectileLifetime, gameObject);
                        }
                    }
                    break;
                    
                case SkillType.SelfBuff:
                    // Apply buff effect
                    break;
                    
                case SkillType.AoE:
                    // Area of effect damage
                    break;
            }
        }
        
        /// <summary>
        /// Toggle lock-on targeting
        /// </summary>
        public void ToggleLockOn()
        {
            if (isLockOnActive)
            {
                DisableLockOn();
            }
            else
            {
                TryLockOn();
            }
        }
        
        protected virtual void TryLockOn()
        {
            // Find nearest enemy in range
            GameObject nearest = null;
            float nearestDist = lockOnRange;
            
            // Simple detection - would use tags/layers
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                float dist = Vector3.Distance(transform.position, enemy.transform.position);
                if (dist < nearestDist)
                {
                    HealthComponent health = enemy.GetComponent<HealthComponent>();
                    if (health != null && health.IsAlive())
                    {
                        nearest = enemy;
                        nearestDist = dist;
                    }
                }
            }
            
            if (nearest != null)
            {
                currentTarget = nearest;
                isLockOnActive = true;
            }
        }
        
        protected virtual void DisableLockOn()
        {
            currentTarget = null;
            isLockOnActive = false;
        }
        
        protected virtual void HandleLockOn()
        {
            if (!isLockOnActive || currentTarget == null) return;
            
            // Check if target still valid
            HealthComponent health = currentTarget.GetComponent<HealthComponent>();
            if (health == null || !health.IsAlive())
            {
                DisableLockOn();
                return;
            }
            
            // Rotate to face target
            Vector3 dirToTarget = currentTarget.transform.position - transform.position;
            dirToTarget.y = 0;
            if (dirToTarget.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToTarget), rotationSpeed * Time.deltaTime);
            }
        }
        
        protected virtual void RotateTowards(Vector3 direction)
        {
            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        
        protected virtual void HandleFocusRegeneration()
        {
            if (Time.time - lastFocusUseTime >= focusRegenDelay)
            {
                currentFocus = Mathf.Min(maxFocus, currentFocus + focusRegenRate * Time.deltaTime);
            }
        }
        
        protected virtual void ConsumeFocus(float amount)
        {
            currentFocus = Mathf.Max(0, currentFocus - amount);
            lastFocusUseTime = Time.time;
        }
        
        protected virtual void UpdateTimers()
        {
            if (skillCooldown > 0)
            {
                skillCooldown -= Time.deltaTime;
            }
        }
        
        protected virtual void HandleDeath()
        {
            canAct = false;
            animator.SetTrigger("Death");
            OnDeath?.Invoke();
        }
        
        public float GetFocusPercent()
        {
            return maxFocus > 0 ? currentFocus / maxFocus : 0f;
        }
        
        public float GetHealthPercent()
        {
            if (healthComponent != null)
            {
                return healthComponent.GetHealthPercent();
            }
            return 0f;
        }
    }
}
