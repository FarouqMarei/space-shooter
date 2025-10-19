using UnityEngine;
using UnityEngine.InputSystem;

namespace SpaceShooter.Player
{
    /// <summary>
    /// Main controller for player ship movement and input handling
    /// Supports keyboard, touch, and gamepad controls
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float rotationSpeed = 200f;
        [SerializeField] private float boostMultiplier = 2f;
        [SerializeField] private float boundaryPadding = 1f;
        
        [Header("Energy Settings")]
        [SerializeField] private float maxEnergy = 100f;
        [SerializeField] private float energyRegenRate = 5f;
        [SerializeField] private float boostEnergyDrain = 20f;
        
        private Vector2 _moveInput;
        private bool _isBoosting;
        private float _currentEnergy;
        private Camera _mainCamera;
        private Rigidbody2D _rb;
        private Vector2 _screenBounds;
        
        public float CurrentEnergy => _currentEnergy;
        public float MaxEnergy => maxEnergy;
        public bool IsBoosting => _isBoosting;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _mainCamera = Camera.main;
            _currentEnergy = maxEnergy;
            CalculateScreenBounds();
        }

        private void Update()
        {
            HandleEnergyRegeneration();
        }

        private void FixedUpdate()
        {
            HandleMovement();
            ClampPosition();
        }

        private void HandleMovement()
        {
            float currentSpeed = moveSpeed;
            
            // Apply boost if active and has energy
            if (_isBoosting && _currentEnergy > 0)
            {
                currentSpeed *= boostMultiplier;
                _currentEnergy -= boostEnergyDrain * Time.fixedDeltaTime;
                _currentEnergy = Mathf.Max(0, _currentEnergy);
            }
            
            // Apply movement
            Vector2 movement = _moveInput.normalized * currentSpeed;
            _rb.velocity = movement;
            
            // Rotate ship to face movement direction
            if (movement.magnitude > 0.1f)
            {
                float targetAngle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;
                float currentAngle = _rb.rotation;
                float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, rotationSpeed * Time.fixedDeltaTime);
                _rb.MoveRotation(newAngle);
            }
        }

        private void HandleEnergyRegeneration()
        {
            if (!_isBoosting && _currentEnergy < maxEnergy)
            {
                _currentEnergy += energyRegenRate * Time.deltaTime;
                _currentEnergy = Mathf.Min(_currentEnergy, maxEnergy);
            }
        }

        private void ClampPosition()
        {
            Vector2 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -_screenBounds.x + boundaryPadding, _screenBounds.x - boundaryPadding);
            pos.y = Mathf.Clamp(pos.y, -_screenBounds.y + boundaryPadding, _screenBounds.y - boundaryPadding);
            transform.position = pos;
        }

        private void CalculateScreenBounds()
        {
            _screenBounds = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _mainCamera.transform.position.z));
        }

        #region Input Callbacks
        
        public void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
        }

        public void OnBoost(InputValue value)
        {
            _isBoosting = value.isPressed;
        }

        // For direct input (alternative to Input System)
        public void SetMoveInput(Vector2 input)
        {
            _moveInput = input;
        }

        public void SetBoost(bool boosting)
        {
            _isBoosting = boosting;
        }
        
        #endregion
    }
}

