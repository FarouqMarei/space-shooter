using UnityEngine;

namespace SpaceShooter.Camera
{
    /// <summary>
    /// Smooth camera follow system for player
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private bool autoFindPlayer = true;
        
        [Header("Follow Settings")]
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
        [SerializeField] private bool followX = true;
        [SerializeField] private bool followY = true;
        
        [Header("Boundaries")]
        [SerializeField] private bool useBoundaries = false;
        [SerializeField] private Vector2 minBoundary;
        [SerializeField] private Vector2 maxBoundary;
        
        [Header("Screen Shake")]
        [SerializeField] private float shakeDecay = 5f;
        private float _currentShakeMagnitude;
        private float _shakeTimeRemaining;

        private void Start()
        {
            if (autoFindPlayer && target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;
            
            Vector3 desiredPosition = target.position + offset;
            
            // Apply follow constraints
            if (!followX) desiredPosition.x = transform.position.x;
            if (!followY) desiredPosition.y = transform.position.y;
            
            // Apply boundaries
            if (useBoundaries)
            {
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBoundary.x, maxBoundary.x);
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBoundary.y, maxBoundary.y);
            }
            
            // Smooth follow
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            
            // Apply screen shake
            if (_shakeTimeRemaining > 0)
            {
                smoothedPosition += Random.insideUnitSphere * _currentShakeMagnitude;
                _shakeTimeRemaining -= Time.deltaTime;
                _currentShakeMagnitude = Mathf.Lerp(_currentShakeMagnitude, 0, shakeDecay * Time.deltaTime);
            }
            
            transform.position = smoothedPosition;
        }

        public void Shake(float magnitude, float duration)
        {
            _currentShakeMagnitude = magnitude;
            _shakeTimeRemaining = duration;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}

