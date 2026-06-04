using System.Collections;
using UnityEngine;
using Boncvatra.Core;
using Boncvatra.Combat;
using Boncvatra.ScriptableObjects;

namespace Boncvatra.Enemies
{
    /// <summary>
    /// AI controller for Ash Crawler enemy
    /// </summary>
    public class AshCrawlerAI : MonoBehaviour
    {
        [Header("Configuration")]
        public EnemyData enemyData;
        
        [Header("Patrol")]
        public bool canPatrol = true;
        public float patrolRadius = 10f;
        public float idleTime = 2f;
        public Vector3 patrolCenter;
        
        [Header("Combat")]
        public float chaseRange = 20f;
        public float attackRange = 2f;
        public float chaseSpeedMultiplier = 1.2f;
        
        [Header("Advanced")]
        public bool canDodge = false;
        public float dodgeChance = 0.1f;
        public float telegraphTime = 0.8f;
        
        [Header("References")]
        public Animator animator;
        
        // Components
        protected HealthComponent healthComponent;
        protected Hitbox attackHitbox;
        
        // State machine
        protected enum AIActionState
        {
            Idle,
            Patrol,
            Chase,
            Attack,
            Stagger,
            Death
        }
        
        protected AIActionState currentState = AIActionState.Idle;
        
        // Internal
        protected GameObject player;
        protected Vector3 targetPosition;
        protected Vector3 startPosition;
        protected bool isAggro = false;
        protected float stateTimer = 0f;
        protected float attackCooldown = 0f;
        protected bool isStaggered = false;
        protected bool isDead = false;
        
        protected virtual void Awake()
        {
            healthComponent = GetComponent<HealthComponent>();
            animator = GetComponent<Animator>();
            attackHitbox = GetComponentInChildren<Hitbox>();
            
            startPosition = transform.position;
            patrolCenter = startPosition;
            
            if (enemyData == null)
            {
                // Create default data if none assigned
                Debug.LogWarning("AshCrawlerAI has no EnemyData - using defaults");
            }
        }
        
        protected virtual void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            
            // Subscribe to events
            if (healthComponent != null)
            {
                healthComponent.OnDeath += HandleDeath;
            }
            
            // Start AI
            currentState = AIActionState.Idle;
            StartCoroutine(AILoop());
        }
        
        protected virtual IEnumerator AILoop()
        {
            while (!isDead)
            {
                switch (currentState)
                {
                    case AIActionState.Idle:
                        yield return StartCoroutine(IdleState());
                        break;
                        
                    case AIActionState.Patrol:
                        yield return StartCoroutine(PatrolState());
                        break;
                        
                    case AIActionState.Chase:
                        yield return StartCoroutine(ChaseState());
                        break;
                        
                    case AIActionState.Attack:
                        yield return StartCoroutine(AttackState());
                        break;
                        
                    case AIActionState.Stagger:
                        yield return StartCoroutine(StaggerState());
                        break;
                        
                    case AIActionState.Death:
                        yield break;
                }
                
                yield return null;
            }
        }
        
        protected virtual IEnumerator IdleState()
        {
            stateTimer = Random.Range(1f, 3f);
            
            while (stateTimer > 0)
            {
                // Check for player
                if (CanDetectPlayer())
                {
                    SetState(AIActionState.Chase);
                    yield break;
                }
                
                stateTimer -= Time.deltaTime;
                yield return null;
            }
            
            // Transition to patrol or idle
            if (canPatrol)
            {
                SetState(AIActionState.Patrol);
            }
            else
            {
                SetState(AIActionState.Idle);
            }
        }
        
        protected virtual IEnumerator PatrolState()
        {
            if (!canPatrol) 
            {
                SetState(AIActionState.Idle);
                yield break;
            }
            
            // Move to random point within patrol radius
            Vector3 patrolPoint = GetRandomPatrolPoint();
            targetPosition = patrolPoint;
            
            while (Vector3.Distance(transform.position, targetPosition) > 0.5f)
            {
                // Check for player
                if (CanDetectPlayer())
                {
                    SetState(AIActionState.Chase);
                    yield break;
                }
                
                // Move towards patrol point
                MoveTowards(targetPosition, enemyData?.moveSpeed ?? 2f);
                
                yield return null;
            }
            
            // Reached destination, idle
            SetState(AIActionState.Idle);
        }
        
        protected virtual IEnumerator ChaseState()
        {
            isAggro = true;
            
            while (currentState == AIActionState.Chase)
            {
                // Check if player is out of range
                if (!CanDetectPlayer() || !IsPlayerInRange(chaseRange))
                {
                    isAggro = false;
                    SetState(AIActionState.Idle);
                    yield break;
                }
                
                // Check if in attack range
                if (IsPlayerInRange(attackRange))
                {
                    SetState(AIActionState.Attack);
                    yield break;
                }
                
                // Chase player
                float speed = (enemyData?.moveSpeed ?? 2f) * chaseSpeedMultiplier;
                MoveTowards(player.transform.position, speed);
                
                yield return null;
            }
        }
        
        protected virtual IEnumerator AttackState()
        {
            // Stop moving
            StopMovement();
            
            // Telegraph attack
            if (animator != null)
            {
                animator.SetTrigger("Telegraph");
            }
            
            stateTimer = telegraphTime;
            while (stateTimer > 0)
            {
                stateTimer -= Time.deltaTime;
                yield return null;
            }
            
            // Attack animation
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
            
            // Wait for hit frame
            yield return new WaitForSeconds(0.3f);
            
            // Activate hitbox and apply damage
            if (attackHitbox != null)
            {
                attackHitbox.Activate();
                attackHitbox.SetDamage(enemyData?.damage ?? 15f, DamageType.Physical);
            }
            
            // Wait for recovery
            yield return new WaitForSeconds(0.4f);
            
            if (attackHitbox != null)
            {
                attackHitbox.Deactivate();
            }
            
            // Cooldown
            attackCooldown = enemyData?.attackCooldown ?? 1.5f;
            while (attackCooldown > 0)
            {
                attackCooldown -= Time.deltaTime;
                yield return null;
            }
            
            // Continue to chase or attack
            if (IsPlayerInRange(attackRange))
            {
                SetState(AIActionState.Attack);
            }
            else if (IsPlayerInRange(chaseRange))
            {
                SetState(AIActionState.Chase);
            }
            else
            {
                SetState(AIActionState.Idle);
            }
        }
        
        protected virtual IEnumerator StaggerState()
        {
            isStaggered = true;
            stateTimer = 1f;
            
            StopMovement();
            
            if (animator != null)
            {
                animator.SetTrigger("Stagger");
            }
            
            while (stateTimer > 0)
            {
                stateTimer -= Time.deltaTime;
                yield return null;
            }
            
            isStaggered = false;
            
            // Return to chase if player still visible
            if (CanDetectPlayer())
            {
                SetState(AIActionState.Chase);
            }
            else
            {
                SetState(AIActionState.Idle);
            }
        }
        
        protected virtual void SetState(AIActionState newState)
        {
            currentState = newState;
            
            if (animator != null)
            {
                animator.SetInteger("State", (int)newState);
            }
        }
        
        protected virtual bool CanDetectPlayer()
        {
            if (player == null) return false;
            
            float distance = Vector3.Distance(transform.position, player.transform.position);
            float detectionRange = enemyData?.detectionRange ?? 15f;
            
            return distance <= detectionRange;
        }
        
        protected virtual bool IsPlayerInRange(float range)
        {
            if (player == null) return false;
            
            float distance = Vector3.Distance(transform.position, player.transform.position);
            return distance <= range;
        }
        
        protected virtual Vector3 GetRandomPatrolPoint()
        {
            Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
            Vector3 offset = new Vector3(randomCircle.x, 0, randomCircle.y);
            
            // Clamp to valid area
            Vector3 point = patrolCenter + offset;
            point.y = transform.position.y;
            
            return point;
        }
        
        protected virtual void MoveTowards(Vector3 target, float speed)
        {
            Vector3 direction = (target - transform.position).normalized;
            direction.y = 0;
            
            transform.position += direction * speed * Time.deltaTime;
            
            // Rotate to face direction
            if (direction.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 0.1f);
            }
            
            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", speed);
            }
        }
        
        protected virtual void StopMovement()
        {
            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", 0f);
            }
        }
        
        protected virtual void HandleDeath()
        {
            isDead = true;
            SetState(AIActionState.Death);
            
            if (animator != null)
            {
                animator.SetTrigger("Death");
            }
            
            // Death effects
            if (enemyData?.deathVFX != null)
            {
                // Would instantiate death VFX
            }
        }
        
        protected virtual void OnStaggerTrigger(float staggerAmount)
        {
            if (isStaggered || isDead) return;
            
            // Simple stagger check - can be expanded
            SetState(AIActionState.Stagger);
        }
    }
}
