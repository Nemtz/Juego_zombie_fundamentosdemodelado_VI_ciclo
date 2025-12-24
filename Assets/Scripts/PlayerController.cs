using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class Player : MonoBehaviour
{
    // --- Variables de Movimiento y Componentes ---
    private CharacterController _player;
    private float _moveSpeed;
    private Vector3 _moveAxis;
    private Vector3 _camForward, _camRight, _moveDir;
    private Camera _camera;
    private Animator _animator;

    [SerializeField] private float _gravity;
    [SerializeField] private float _fallVelocity;
    [SerializeField] private float _jumpForce;

    private bool _isEmoting = false; 

    // --- VARIABLES DE SALUD Y RESPAWN ---
    [Header("Health & Respawn")]
    public int maxHealth = 5; 
    public int currentHealth; 
    public bool isDead = false; 
    private Vector3 startPosition; 

    // --- VARIABLES DE UI ---
    [Header("UI")]
    public Image healthBarFill;

    // --- 🔊 REFERENCIA AL CONTROLADOR DE AUDIO ---
    [Header("Audio Controller")]
    [Tooltip("Arrastra el script PlayerSoundController de este objeto aquí.")]
    public PlayerSoundController playerSoundController; 

    void Awake()
    {
        _player = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        
        // Intentar obtener el controlador de sonido si no se asignó en el Inspector
        if (playerSoundController == null)
        {
            playerSoundController = GetComponent<PlayerSoundController>();
        }

        _moveSpeed = 10f;
        _camera = Camera.main;
        _gravity = 60f;
        _jumpForce = 15f;
        
        startPosition = transform.position;
        InitializeHealth();
    }
    
    private void InitializeHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        
        _fallVelocity = 0f;
        
        if (!_player.enabled)
        {
            _player.enabled = true;
        }

        _isEmoting = false;
        if (_animator != null)
        {
            _animator.SetBool("IsEmoting", false);
        }

        UpdateHealthUI();
    }

    private void Update()
    {
        if (isDead) return;
        
        HandleEmoteInput();

        if (Time.timeScale == 0f) return; 

        // --- LÓGICA DE MOVIMIENTO ---
        _moveAxis = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        
        if (_isEmoting && _moveAxis.magnitude > 0.1f) 
        {
            CancelEmote();
        }

        // 🔊 MANEJO DE SONIDO DE CORRER (LOOP)
        bool isMoving = _moveAxis.magnitude > 0.1f;
        
        if (playerSoundController != null)
        {
            // El sonido solo se activa si nos movemos, estamos en el suelo y no estamos en un emote
            if (isMoving && _player.isGrounded && !_isEmoting)
            {
                playerSoundController.StartRunning(); // Inicia el loop
            }
            else
            {
                playerSoundController.StopRunning();  // Detiene el loop
            }
        }
        // --------------------------------------

        if (_animator != null)
        {
            if (!_isEmoting)
            {
                _animator.SetFloat("PosX", _moveAxis.x);
                _animator.SetFloat("PosZ", _moveAxis.z);
            }
            else
            {
                _animator.SetFloat("PosX", 0);
                _animator.SetFloat("PosZ", 0);
            }
        }
        
        if (!_isEmoting)
        {
            if(_moveAxis.magnitude > 1 ) _moveAxis = _moveAxis.normalized * _moveSpeed;
            else _moveAxis = _moveAxis * _moveSpeed;

            cameraDirection();
            _moveDir = _moveAxis.x * _camRight + _moveAxis.z * _camForward;

            if (_moveDir.magnitude > 0.1f)
            {
                transform.LookAt(transform.position + new Vector3(_moveDir.x, 0, _moveDir.z));
            }
        }
        else 
        {
            _moveDir = Vector3.zero;
        }

        setGravity();
        setJump();
        
        _player.Move(_moveDir * Time.deltaTime);
    }
    
    private void HandleEmoteInput()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Time.timeScale == 0f) return;
            
            _isEmoting = !_isEmoting;

            if (_animator != null)
            {
                _animator.SetBool("IsEmoting", _isEmoting);
            }

            if (_isEmoting)
            {
                // Detenemos el sonido de correr al iniciar el emote
                if (playerSoundController != null) playerSoundController.StopRunning();
                _moveDir = Vector3.zero;
            }
        }
    }
    
    private void CancelEmote()
    {
        if (_isEmoting)
        {
            _isEmoting = false;
            if (_animator != null)
            {
                _animator.SetBool("IsEmoting", false);
            }
        }
    }
    
    private void setJump()
    {
        if(_player.isGrounded && Input.GetKey(KeyCode.Space))
        {
            if (_isEmoting)
            {
                CancelEmote();
            }

            if (!_isEmoting)
            {
                // 🔊 LLAMADA AL SONIDO DE SALTO
                if (playerSoundController != null)
                {
                    playerSoundController.PlaySalto();
                }

                _fallVelocity = _jumpForce;
                _moveDir.y = _fallVelocity;
            }
        }
    }
    
    private void cameraDirection()
    {
        _camForward = _camera.transform.forward.normalized;
        _camRight = _camera.transform.right.normalized;
        _camForward.y = 0;
        _camRight.y = 0;
    }

    private void setGravity()
    {
        if(_player.isGrounded)
        {
            if (_animator != null)
            {
                _animator.SetFloat("Jump", 0);
            }
            // Importante: También detenemos el sonido de correr si caemos muy rápido
            if (_fallVelocity < -1f)
            {
                // Esto es para forzar que el sonido de correr no se active al caer de una altura pequeña.
                if (playerSoundController != null) playerSoundController.StopRunning();
                _fallVelocity = -2f;
            }
        }
        else
        {
            // Detenemos el sonido de correr cuando el jugador está en el aire
            if (playerSoundController != null) playerSoundController.StopRunning();
            
            if (_animator != null)
            {
                _animator.SetFloat("Jump", 1);
            }
            _fallVelocity -= _gravity * Time.deltaTime;
        }
        _moveDir.y = _fallVelocity;
    }

    // --- FUNCIONES DE SALUD Y MUERTE ---

    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
        {
            float fillAmount = (float)currentHealth / maxHealth;
            healthBarFill.fillAmount = fillAmount;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        // 🔊 LLAMADA AL SONIDO DE RECIBIR DAÑO
        if (playerSoundController != null)
        {
            playerSoundController.PlayRecibirDano();
        }

        currentHealth = Mathf.Max(0, currentHealth - damageAmount);
        Debug.Log("Vida restante: " + currentHealth);
        
        UpdateHealthUI();
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        
        Debug.Log("¡El jugador ha muerto! Llamando a Game Over en GameManager.");

        // Llama al GameManager para que muestre la pantalla y reproduzca el sonido.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            Time.timeScale = 0f;
        }
        
        // Desactivamos el personaje DESPUÉS de llamar al GameManager.
        if (_player.enabled)
        {
            _player.enabled = false;
        }
        
        gameObject.SetActive(false);
    }
    
    private void Respawn()
    {
        gameObject.SetActive(true);
        _player.enabled = false;
        transform.position = startPosition;

        InitializeHealth();
    }

    public void ForceRespawn()
    {
        Debug.Log("Respawn forzado por límite de colisiones.");
        
        isDead = true;
        
        if (_player.enabled)
        {
            _player.enabled = false;
        }
        
        currentHealth = 0;
        UpdateHealthUI();

        Invoke(nameof(Respawn), 0.5f);
    }
}