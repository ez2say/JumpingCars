using UnityEngine;
using Zenject;

public class PlayerView : MonoBehaviour, IPoolable, IPlayerView
{
    [Inject] private GameConfigSO _gameConfig;

    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private LayerMask _roadLayer;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private AudioSource _jumpAudioSource;

    private float _direction = 1f;
    private bool _isGrounded;
    private bool _isJumping;
    private IRoad _currentRoad;
    private Camera _mainCamera;
    private float _currentSpeed;
    private bool _isTapJump;
    private bool _isHoldJump;
    private float _jumpHoldTime;
    private const float HOLD_THRESHOLD = 0.15f;

    public bool IsGrounded => _isGrounded;

    private void Start()
    {
        _mainCamera = Camera.main;
        _spriteRenderer = GetComponent<SpriteRenderer>();

    }

    public void Initialize(IRoad startRoad)
    {
        _currentRoad = startRoad;
        _direction = 1f;
        _isJumping = false;
        _spriteRenderer.flipX = true;
        _currentSpeed = _gameConfig.PlayerSpeed;

        SetPosition(startRoad);
        PhysicsSettings();
    }

    private void PhysicsSettings()
    {
        _rb.gravityScale = _gameConfig.GravityScale;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        _collider.isTrigger = false;
    }

    private void SetPosition(IRoad startRoad)
    {
        var pos = transform.position;
        pos.y = startRoad.RoadHeight;
        pos.x = 0;
        transform.position = pos;
    }

    public void Move()
    {
        Vector2 velocity = _rb.linearVelocity;
        velocity.x = _direction * _currentSpeed;
        _rb.linearVelocity = velocity;
        CheckScreenBounds();
    }

    private void CheckScreenBounds()
    {
        if (_mainCamera == null) return;

        Vector3 screenPos = _mainCamera.WorldToViewportPoint(transform.position);
        bool directionChanged = false;

        if (screenPos.x <= 0.05f)
        {
            _direction = 1f;
            directionChanged = true;
        }
        else if (screenPos.x >= 0.95f)
        {
            _direction = -1f;
            directionChanged = true;
        }

        if (directionChanged && _spriteRenderer != null)
        {
            _spriteRenderer.flipX = -_direction < 0;
            Debug.Log($"Player flipped. Direction: {_direction}, FlipX: {_spriteRenderer.flipX}");
        }
    }

    public void HandleJump(bool isPressed, bool isHeld)
    {
        if (!_isGrounded || _isJumping) return;

        if (isPressed)
        {
            _jumpHoldTime = 0f;
            _isTapJump = true;
            _isHoldJump = false;
        }

        if (isHeld && _isTapJump)
        {
            _jumpHoldTime += Time.deltaTime;

            if (_jumpHoldTime >= HOLD_THRESHOLD && !_isHoldJump)
            {
                _isHoldJump = true;
                _isTapJump = false;
                Debug.Log("Long jump ready");
            }
        }

        if (!isHeld && (_isTapJump || _isHoldJump))
        {
            ExecuteJump();
        }
    }

    private void ExecuteJump()
    {
        _isJumping = true;
        _isGrounded = false;
        _collider.isTrigger = true;

        if (_jumpAudioSource != null)
        {
            _jumpAudioSource.Play();
        }

        float jumpForce = _isHoldJump ? _gameConfig.HoldJumpForce : _gameConfig.TapJumpForce;

        Vector2 velocity = _rb.linearVelocity;
        velocity.y = jumpForce;
        _rb.linearVelocity = velocity;

        Debug.Log($"Jump executed. Type: {(_isHoldJump ? "HOLD" : "TAP")}, Force: {jumpForce}");

        _isTapJump = false;
        _isHoldJump = false;
        _jumpHoldTime = 0f;
    }

    public void Jump() { }

    public void SetDirection(float direction)
    {
        _direction = direction;
        if (_spriteRenderer != null)
            _spriteRenderer.flipX = _direction < 0;
    }

    public void SetSpeed(float speed) => _currentSpeed = speed;

    public void CheckGround()
    {
        if (_isJumping)
        {
            if (_rb.linearVelocity.y <= 0)
            {
                _collider.isTrigger = false;
                _isJumping = false;
            }
            return;
        }

        _isGrounded = false;
        ContactPoint2D[] contacts = new ContactPoint2D[10];
        int contactCount = _collider.GetContacts(contacts);

        for (int i = 0; i < contactCount; i++)
        {
            if (contacts[i].normal.y > 0.5f)
            {
                GameObject otherObj = contacts[i].collider.gameObject;
                if (otherObj.CompareTag("Ground") || ((1 << otherObj.layer) & _roadLayer) != 0)
                {
                    _isGrounded = true;
                    _currentRoad = otherObj.GetComponent<IRoad>();
                    break;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Car"))
        {
            EventBus.Raise(new PlayerCollisionEvent { Car = other.GetComponent<CarView>() });
        }

        if (_isJumping && _rb.linearVelocity.y <= 0)
        {

            if (other.CompareTag("Ground") || ((1 << other.gameObject.layer) & _roadLayer) != 0)
            {
                _collider.isTrigger = false;
                _isJumping = false;
                _isGrounded = true;
                _currentRoad = other.GetComponent<IRoad>();

                float roadHeight = other.bounds.center.y + other.bounds.extents.y;
                transform.position = new Vector3(transform.position.x, roadHeight, transform.position.z);
            }
        }
    }


    public void OnSpawn()
    {
        gameObject.SetActive(true);
        _collider.enabled = true;
        _collider.isTrigger = false;
        _rb.simulated = true;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        _isJumping = false;
        _spriteRenderer.flipX = false;
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
        _collider.enabled = false;
        _rb.simulated = false;
    }
    public IRoad GetCurrentRoad() => _currentRoad;
}