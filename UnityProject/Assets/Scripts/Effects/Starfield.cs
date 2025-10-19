using UnityEngine;

namespace SpaceShooter.Effects
{
    /// <summary>
    /// Creates animated starfield background with parallax effect
    /// </summary>
    public class Starfield : MonoBehaviour
    {
        [Header("Star Settings")]
        [SerializeField] private GameObject starPrefab;
        [SerializeField] private int starCount = 100;
        [SerializeField] private float starFieldWidth = 50f;
        [SerializeField] private float starFieldHeight = 50f;
        
        [Header("Parallax Layers")]
        [SerializeField] private int layerCount = 3;
        [SerializeField] private float[] layerSpeeds = { 0.1f, 0.3f, 0.5f };
        [SerializeField] private float[] layerScales = { 0.5f, 0.75f, 1f };
        [SerializeField] private Color[] layerColors = { Color.gray, Color.white, Color.yellow };
        
        [Header("Movement")]
        [SerializeField] private Vector2 scrollDirection = new Vector2(0, -1);
        [SerializeField] private bool followCamera = true;
        
        private Transform _cameraTransform;
        private StarLayer[] _starLayers;

        private void Start()
        {
            _cameraTransform = Camera.main.transform;
            CreateStarfield();
        }

        private void Update()
        {
            UpdateStarfield();
        }

        private void CreateStarfield()
        {
            _starLayers = new StarLayer[layerCount];
            
            for (int layer = 0; layer < layerCount; layer++)
            {
                GameObject layerObject = new GameObject($"StarLayer_{layer}");
                layerObject.transform.SetParent(transform);
                
                _starLayers[layer] = new StarLayer
                {
                    transform = layerObject.transform,
                    stars = new Transform[starCount / layerCount],
                    speed = layer < layerSpeeds.Length ? layerSpeeds[layer] : 0.5f,
                    scale = layer < layerScales.Length ? layerScales[layer] : 1f,
                    color = layer < layerColors.Length ? layerColors[layer] : Color.white
                };
                
                // Create stars for this layer
                for (int i = 0; i < _starLayers[layer].stars.Length; i++)
                {
                    Vector3 position = new Vector3(
                        Random.Range(-starFieldWidth / 2, starFieldWidth / 2),
                        Random.Range(-starFieldHeight / 2, starFieldHeight / 2),
                        layer * 2f  // Depth separation
                    );
                    
                    GameObject star = CreateStar(position, _starLayers[layer].scale, _starLayers[layer].color);
                    star.transform.SetParent(layerObject.transform);
                    _starLayers[layer].stars[i] = star.transform;
                }
            }
        }

        private GameObject CreateStar(Vector3 position, float scale, Color color)
        {
            GameObject star;
            
            if (starPrefab != null)
            {
                star = Instantiate(starPrefab, position, Quaternion.identity);
            }
            else
            {
                // Create simple star sprite
                star = new GameObject("Star");
                star.transform.position = position;
                
                SpriteRenderer renderer = star.AddComponent<SpriteRenderer>();
                renderer.sprite = CreateStarSprite();
                renderer.color = color;
                renderer.sortingOrder = -10;
            }
            
            star.transform.localScale = Vector3.one * scale;
            
            // Add random twinkle effect
            var twinkling = star.AddComponent<StarTwinkle>();
            twinkling.twinkleSpeed = Random.Range(0.5f, 2f);
            
            return star;
        }

        private Sprite CreateStarSprite()
        {
            // Create a simple circular texture for stars
            int size = 8;
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;
            
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(1f - (distance / radius));
                    pixels[y * size + x] = new Color(1, 1, 1, alpha);
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private void UpdateStarfield()
        {
            for (int i = 0; i < _starLayers.Length; i++)
            {
                StarLayer layer = _starLayers[i];
                
                // Move layer
                Vector3 movement = (Vector3)scrollDirection * layer.speed * Time.deltaTime;
                layer.transform.position += movement;
                
                // Follow camera with parallax
                if (followCamera && _cameraTransform != null)
                {
                    Vector3 cameraOffset = _cameraTransform.position * (1f - layer.speed);
                    layer.transform.position = new Vector3(
                        cameraOffset.x,
                        cameraOffset.y + layer.transform.position.y,
                        layer.transform.position.z
                    );
                }
                
                // Wrap stars around
                foreach (Transform star in layer.stars)
                {
                    if (star == null) continue;
                    
                    Vector3 localPos = star.localPosition;
                    
                    // Wrap horizontally
                    if (localPos.x < -starFieldWidth / 2)
                        localPos.x += starFieldWidth;
                    else if (localPos.x > starFieldWidth / 2)
                        localPos.x -= starFieldWidth;
                    
                    // Wrap vertically
                    if (localPos.y < -starFieldHeight / 2)
                        localPos.y += starFieldHeight;
                    else if (localPos.y > starFieldHeight / 2)
                        localPos.y -= starFieldHeight;
                    
                    star.localPosition = localPos;
                }
            }
        }

        private class StarLayer
        {
            public Transform transform;
            public Transform[] stars;
            public float speed;
            public float scale;
            public Color color;
        }
    }

    /// <summary>
    /// Makes stars twinkle
    /// </summary>
    public class StarTwinkle : MonoBehaviour
    {
        public float twinkleSpeed = 1f;
        
        private SpriteRenderer _renderer;
        private float _baseAlpha;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer != null)
            {
                _baseAlpha = _renderer.color.a;
            }
        }

        private void Update()
        {
            if (_renderer != null)
            {
                float alpha = _baseAlpha * (0.5f + 0.5f * Mathf.Sin(Time.time * twinkleSpeed));
                Color color = _renderer.color;
                color.a = alpha;
                _renderer.color = color;
            }
        }
    }
}

