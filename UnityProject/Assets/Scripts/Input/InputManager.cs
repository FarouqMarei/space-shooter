using UnityEngine;

namespace SpaceShooter.Input
{
    /// <summary>
    /// Handles input for keyboard, touch, and gamepad
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Player.PlayerController playerController;
        [SerializeField] private Player.PlayerWeaponSystem playerWeaponSystem;
        
        [Header("Touch Settings")]
        [SerializeField] private bool enableTouchControls = true;
        [SerializeField] private float touchDragSensitivity = 0.1f;
        
        [Header("Keyboard Settings")]
        [SerializeField] private KeyCode fireKey = KeyCode.Space;
        [SerializeField] private KeyCode missileKey = KeyCode.Q;
        [SerializeField] private KeyCode specialWeaponKey = KeyCode.E;
        [SerializeField] private KeyCode boostKey = KeyCode.LeftShift;
        
        private Vector2 _touchStartPosition;
        private bool _isTouching;

        private void Start()
        {
            if (playerController == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerController = player.GetComponent<Player.PlayerController>();
                    playerWeaponSystem = player.GetComponent<Player.PlayerWeaponSystem>();
                }
            }
        }

        private void Update()
        {
            HandleKeyboardInput();
            HandleTouchInput();
            HandleGamepadInput();
        }

        private void HandleKeyboardInput()
        {
            if (playerController == null) return;
            
            // Movement with WASD or Arrow Keys
            Vector2 moveInput = new Vector2(
                UnityEngine.Input.GetAxisRaw("Horizontal"),
                UnityEngine.Input.GetAxisRaw("Vertical")
            );
            playerController.SetMoveInput(moveInput);
            
            // Boost
            bool isBoosting = UnityEngine.Input.GetKey(boostKey);
            playerController.SetBoost(isBoosting);
            
            // Weapons
            if (playerWeaponSystem != null)
            {
                if (UnityEngine.Input.GetKey(fireKey))
                {
                    playerWeaponSystem.FireLaser();
                }
                
                if (UnityEngine.Input.GetKeyDown(missileKey))
                {
                    playerWeaponSystem.FireMissile();
                }
                
                if (UnityEngine.Input.GetKeyDown(specialWeaponKey))
                {
                    playerWeaponSystem.FireSpecialWeapon();
                }
            }
        }

        private void HandleTouchInput()
        {
            if (!enableTouchControls || UnityEngine.Input.touchCount == 0) return;
            
            Touch touch = UnityEngine.Input.GetTouch(0);
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    _touchStartPosition = touch.position;
                    _isTouching = true;
                    
                    // Fire weapon on tap
                    if (playerWeaponSystem != null)
                    {
                        playerWeaponSystem.FireLaser();
                    }
                    break;
                    
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (_isTouching && playerController != null)
                    {
                        // Convert touch position to world position for movement
                        Vector2 touchDelta = touch.position - _touchStartPosition;
                        Vector2 moveDirection = touchDelta.normalized * touchDragSensitivity;
                        playerController.SetMoveInput(moveDirection);
                    }
                    break;
                    
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    _isTouching = false;
                    if (playerController != null)
                    {
                        playerController.SetMoveInput(Vector2.zero);
                    }
                    break;
            }
            
            // Second touch for special actions
            if (UnityEngine.Input.touchCount >= 2 && playerWeaponSystem != null)
            {
                Touch secondTouch = UnityEngine.Input.GetTouch(1);
                if (secondTouch.phase == TouchPhase.Began)
                {
                    playerWeaponSystem.FireMissile();
                }
            }
        }

        private void HandleGamepadInput()
        {
            if (playerController == null) return;
            
            // Gamepad movement (left stick)
            Vector2 gamepadMove = new Vector2(
                UnityEngine.Input.GetAxisRaw("Horizontal"),
                UnityEngine.Input.GetAxisRaw("Vertical")
            );
            
            if (gamepadMove.magnitude > 0.1f)
            {
                playerController.SetMoveInput(gamepadMove);
            }
            
            // Gamepad boost (left trigger or button)
            bool gamepadBoost = UnityEngine.Input.GetButton("Fire2");
            playerController.SetBoost(gamepadBoost);
            
            // Gamepad weapons
            if (playerWeaponSystem != null)
            {
                if (UnityEngine.Input.GetButton("Fire1"))
                {
                    playerWeaponSystem.FireLaser();
                }
                
                if (UnityEngine.Input.GetButtonDown("Fire3"))
                {
                    playerWeaponSystem.FireMissile();
                }
            }
        }
    }
}

