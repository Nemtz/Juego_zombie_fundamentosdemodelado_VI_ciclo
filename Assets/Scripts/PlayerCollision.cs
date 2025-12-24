using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private Player playerController;
    
    [Header("Configuración de Colisión")]
    [SerializeField]
    public int damageOnCollision = 1; 

    // --- Variables para el Contador y Cooldown ---
    [SerializeField]
    public int maxCollisionsBeforeRespawn = 5; 
    private int collisionCounter = 0;
    
    [Header("Tiempo de Espera (Cooldown)")]
    [SerializeField]
    public float damageCooldownTime = 3.0f; // <--- ¡NUEVO! 3 segundos de invulnerabilidad
    private float timeSinceLastHit = 0f;    // <--- ¡NUEVO! Marca el tiempo del último golpe
    // ----------------------------------------


    void Start()
    {
        playerController = GetComponent<Player>();
        
        if (playerController == null)
        {
            Debug.LogError("PlayerCollision requiere el script Player en el mismo GameObject.");
            enabled = false;
        }
        
        collisionCounter = 0;
        // Inicializa el tiempo para permitir el primer golpe inmediatamente
        timeSinceLastHit = Time.time; 
    }

    // Se llama mientras el CharacterController colisiona con otro objeto.
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 💥 El HandleCollision solo debe ser llamado si el tiempo de cooldown ha terminado
        if (hit.gameObject.CompareTag("Objeto") && Time.time >= timeSinceLastHit)
        {
            HandleCollision(hit.gameObject);
        }
    }

    private void HandleCollision(GameObject collidedObject)
    {
        // 1. Marcar el tiempo del golpe inmediatamente para iniciar el cooldown
        timeSinceLastHit = Time.time + damageCooldownTime; // Reinicia el contador de 3 segundos
        
        // 2. Infligir Daño
        playerController.TakeDamage(damageOnCollision);
        Debug.Log("Colisión detectada con 'Objeto'. Daño infligido: " + damageOnCollision + ". Cooldown iniciado.");
        
        // 3. Incrementar el Contador
        collisionCounter++;
        Debug.Log("Colisiones con Objeto: " + collisionCounter + " / " + maxCollisionsBeforeRespawn);

        // 4. Verificar si se alcanzó el límite
        if (collisionCounter >= maxCollisionsBeforeRespawn)
        {
            Debug.Log("¡Límite de colisiones alcanzado! Enviando al jugador al inicio.");
            
            playerController.ForceRespawn();
            
            // Reiniciar el contador después del respawn forzado
            collisionCounter = 0;
        }
    }
}