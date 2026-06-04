using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Boncvatra.UI
{
    /// <summary>
    /// Virtual joystick for mobile movement control
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Configuration")]
        public float deadZone = 0.1f;
        public float maxDistance = 100f;
        public bool isLeftSide = true;
        
        [Header("Visual")]
        public Image backgroundImage;
        public Image handleImage;
        public float handleSize = 50f;
        public Color backgroundColor = new Color(1, 1, 1, 0.3f);
        public Color handleColor = new Color(1, 1, 1, 0.5f);
        
        [Header("Output")]
        public UnityEngine.Events.UnityEvent<Vector2> OnJoystickInput;
        
        // Internal
        protected RectTransform rectTransform;
        protected RectTransform backgroundRect;
        protected Vector2 inputDirection;
        protected bool isDragging = false;
        protected Vector2 startPosition;
        
        protected virtual void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            backgroundRect = backgroundImage.GetComponent<RectTransform>();
            
            SetupVisuals();
        }
        
        protected virtual void SetupVisuals()
        {
            // Set background size
            backgroundRect.sizeDelta = new Vector2(150f, 150f);
            
            // Set handle size
            RectTransform handleRect = handleImage.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(handleSize, handleSize);
            handleRect.anchoredPosition = Vector2.zero;
            
            // Colors
            backgroundImage.color = backgroundColor;
            handleImage.color = handleColor;
        }
        
        public virtual void OnPointerDown(PointerEventData eventData)
        {
            if (!IsValidTouch(eventData)) return;
            
            isDragging = true;
            startPosition = eventData.position;
            
            // Move background to touch position
            backgroundRect.position = eventData.position;
            handleImage.rectTransform.anchoredPosition = Vector2.zero;
        }
        
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;
            
            // Calculate direction
            Vector2 currentPosition = eventData.position;
            Vector2 direction = currentPosition - startPosition;
            
            // Clamp to max distance
            float distance = Vector2.Distance(currentPosition, startPosition);
            if (distance > maxDistance)
            {
                direction = direction.normalized * maxDistance;
            }
            
            // Update handle position
            handleImage.rectTransform.anchoredPosition = direction;
            
            // Calculate final input (normalized)
            inputDirection = direction / maxDistance;
            
            // Apply dead zone
            if (inputDirection.magnitude < deadZone)
            {
                inputDirection = Vector2.zero;
            }
            else
            {
                inputDirection = inputDirection.normalized * ((inputDirection.magnitude - deadZone) / (1f - deadZone));
            }
            
            OnJoystickInput?.Invoke(inputDirection);
        }
        
        public virtual void OnPointerUp(PointerEventData eventData)
        {
            isDragging = false;
            inputDirection = Vector2.zero;
            
            // Reset handle
            handleImage.rectTransform.anchoredPosition = Vector2.zero;
            
            OnJoystickInput?.Invoke(Vector2.zero);
        }
        
        protected virtual bool IsValidTouch(PointerEventData eventData)
        {
            // For left joystick, only handle touches on left side of screen
            if (isLeftSide)
            {
                return eventData.position.x < Screen.width / 2f;
            }
            else
            {
                return eventData.position.x >= Screen.width / 2f;
            }
        }
        
        /// <summary>
        /// Get current input direction
        /// </summary>
        public Vector2 GetInput()
        {
            return inputDirection;
        }
        
        /// <summary>
        /// Reset joystick state
        /// </summary>
        public void Reset()
        {
            inputDirection = Vector2.zero;
            isDragging = false;
            if (handleImage != null)
            {
                handleImage.rectTransform.anchoredPosition = Vector2.zero;
            }
        }
    }
    
    /// <summary>
    /// Camera orbit control for mobile (right side of screen)
    /// </summary>
    public class MobileCameraControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Configuration")]
        public float sensitivity = 0.3f;
        public float minVerticalAngle = -60f;
        public float maxVerticalAngle = 60f;
        
        [Header("Target")]
        public Transform target;
        public float distance = 5f;
        public float height = 2f;
        
        [Header("Current Rotation")]
        public float horizontalAngle = 0f;
        public float verticalAngle = 20f;
        
        // Internal
        protected bool isDragging = false;
        protected Vector2 lastPosition;
        protected Vector2 currentRotation;
        
        protected virtual void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }
        
        protected virtual void LateUpdate()
        {
            if (target == null) return;
            
            // Smooth rotation
            horizontalAngle = Mathf.Lerp(horizontalAngle, currentRotation.x, 0.1f);
            verticalAngle = Mathf.Clamp(
                Mathf.Lerp(verticalAngle, currentRotation.y, 0.1f),
                minVerticalAngle,
                maxVerticalAngle
            );
            
            // Calculate camera position
            Quaternion rotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0f);
            Vector3 position = target.position - rotation * Vector3.forward * distance;
            position.y = target.position.y + height;
            
            transform.position = position;
            transform.LookAt(target.position + Vector3.up * 1.5f);
        }
        
        public virtual void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.position.x < Screen.width / 2f) return; // Only right side
            isDragging = true;
            lastPosition = eventData.position;
        }
        
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;
            
            Vector2 delta = eventData.position - lastPosition;
            
            currentRotation.x += delta.x * sensitivity;
            currentRotation.y -= delta.y * sensitivity;
            currentRotation.y = Mathf.Clamp(currentRotation.y, minVerticalAngle, maxVerticalAngle);
            
            lastPosition = eventData.position;
        }
        
        public virtual void OnPointerUp(PointerEventData eventData)
        {
            isDragging = false;
        }
    }
    
    /// <summary>
    /// Action button component
    /// </summary>
    public class ActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Configuration")]
        public ButtonType buttonType = ButtonType.Attack;
        
        public UnityEngine.Events.UnityEvent OnPressed;
        public UnityEngine.Events.UnityEvent OnReleased;
        
        protected bool isPressed = false;
        
        public virtual void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            OnPressed?.Invoke();
        }
        
        public virtual void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            OnReleased?.Invoke();
        }
    }
    
    public enum ButtonType
    {
        Attack,
        HeavyAttack,
        Dodge,
        Skill,
        LockOn,
        Interact
    }
}
