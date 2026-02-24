using UnityEngine;
using Zenject;

public class CarView : MonoBehaviour, ICarView
{
    [Inject] private GameConfigSO _gameConfig;
    [Inject] private ICarSpawner _carSpawner;

    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private float _direction = 1f;
    private IRoad _currentRoad;
    private float _currentSpeed;
    private float _leftBound;
    private float _rightBound;

    private void Awake()
    {
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        if (_collider == null) _collider = GetComponent<Collider2D>();
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(IRoad road, bool moveRight)
    {
        _currentRoad = road;
        _direction = moveRight ? 1f : -1f;
        _carSpawner.RegisterCar(this);

        SetBounds(road);
        RigidbodySettings();


        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = _direction < 0;
        }
    }

    private void RigidbodySettings()
    {
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.gravityScale = 0;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void SetBounds(IRoad road)
    {
        RoadView roadView = road as RoadView;
        if (roadView != null)
        {
            if (roadView.RoadCollider != null)
            {
                Bounds bounds = roadView.RoadCollider.bounds;
                _leftBound = bounds.min.x + 0.5f;
                _rightBound = bounds.max.x - 0.5f;
            }

            if (roadView.CarSpawnPoint != null)
            {
                transform.position = roadView.CarSpawnPoint.position;
            }
        }
    }

    public void Move()
    {
        if (_currentRoad == null) return;

        Vector3 newPos = transform.position + Vector3.right * _direction * _currentSpeed * Time.deltaTime;
        transform.position = newPos;

        bool directionChanged = false;

        if (transform.position.x <= _leftBound)
        {
            _direction = 1f;
            directionChanged = true;
        }
        else if (transform.position.x >= _rightBound)
        {
            _direction = -1f;
            directionChanged = true;
        }

        if (directionChanged && _spriteRenderer != null)
        {
            _spriteRenderer.flipX = _direction < 0;
        }
    }

    public void OnSpawn()
    {
        gameObject.SetActive(true);
        if (_collider != null) _collider.enabled = true;
        if (_rb != null) _rb.simulated = true;
    }

    public void OnDespawn()
    {
        _carSpawner.UnregisterCar(this);
        gameObject.SetActive(false);
        if (_collider != null) _collider.enabled = false;
        if (_rb != null) _rb.simulated = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            EventBus.Raise(new PlayerCollisionEvent { Car = this });
        }
    }

    public void SetDirection(float direction)
    {
        _direction = direction;
        if (_spriteRenderer != null)
            _spriteRenderer.flipX = _direction < 0;
    }

    public void SetSpeed(float speed) => _currentSpeed = speed;
    public IRoad GetCurrentRoad() => _currentRoad;
}