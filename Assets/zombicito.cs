using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavMeshChaseController : MonoBehaviour
{
    // --- Configuración Pública (Ajustable en Inspector) ---
    public Transform playerTarget;
    public float moveSpeed = 10f; 
    public float attackRange = 1.5f; // Distancia de detención y ataque
    public float damage = 10f;             
    public float attackRate = 1.5f;         
    
    // --- Variables Privadas ---
    private NavMeshAgent agent;
    private float nextAttackTime = 0f;
    private Animator anim; 
    
    private const string SPEED_ANIM_PARAM = "Speed"; 
    private const string ATTACK_ANIM_PARAM = "AttackTrigger"; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>(); 
        
        agent.speed = moveSpeed; 
        agent.angularSpeed = 99999999999f; 
        
        // 💥 CORRECCIÓN 1: Dejamos que el agente se detenga automáticamente a la distancia de ataque.
        agent.stoppingDistance = attackRange;

        // ... (resto del código para encontrar al Player) ...
        if (playerTarget == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
            {
                playerTarget = playerObject.transform;
            }
        }

        if (playerTarget == null)
        {
            Debug.LogError("Player no encontrado. Asegúrate de que el Tag sea 'Player'.");
            enabled = false;
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        // Establecer el destino en cada frame para la persecución constante
        ChasePlayer();

        // 💥 CORRECCIÓN 2: Verificar si ha llegado al destino Y está lo suficientemente cerca para atacar.
        // La condición es: (distancia al destino < stoppingDistance + margen) Y (su velocidad es casi cero)
        if (agent.remainingDistance <= agent.stoppingDistance + 0.1f && !agent.pathPending)
        {
            // El agente ha llegado y está detenido o frenando.
            AttackPlayer();
        }
        
        // 💥 Esta línea se ejecuta siempre y maneja la animación de CORRER/IDLE (Speed=0)
        UpdateAnimationSpeed();
    }

   void ChasePlayer()
{
    // 💥 NUEVO CÓDIGO DE VERIFICACIÓN
    // Si estás en el modo de persecución, resetea el Trigger de Ataque
    // para cancelar cualquier posible intento de ataque pendiente.
    if (anim != null)
    {
        // Esto previene que el Trigger se dispare cuando el zombie ya está lejos.
        anim.ResetTrigger(ATTACK_ANIM_PARAM); 
    }
    // FIN DEL NUEVO CÓDIGO

    if (agent.enabled && agent.isOnNavMesh)
    {
        // No necesitamos isStopped = false aquí, se maneja con SetDestination
        agent.SetDestination(playerTarget.position);
    }
}

    /// <summary>
    /// Actualiza el parámetro 'Speed' en el Animator para la animación de correr/idle.
    /// </summary>
    void UpdateAnimationSpeed()
    {
        if (anim == null) return;
        
        // Obtenemos la velocidad horizontal del agente.
        float currentSpeed = agent.velocity.magnitude;
        
        // Pasa el valor al Animator.
        // El Animator usará la animación de CORRER si Speed > 0.1, y se quedará en su pose base
        // (sin la animación de correr) si Speed ~ 0, evitando el hundimiento si tu pose de ataque
        // o tu pose base es correcta.
        anim.SetFloat(SPEED_ANIM_PARAM, currentSpeed);
    }


    void AttackPlayer()
    {
        // 1. Asegurarse de la rotación hacia el objetivo
        Vector3 lookDir = playerTarget.position - transform.position;
        lookDir.y = 0; 
        Quaternion targetRotation = Quaternion.LookRotation(lookDir);
        // Usamos Slerp para una rotación más suave.
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, agent.angularSpeed * Time.deltaTime);
        
        // 💥 YA NO ES NECESARIO: Detener el agente manualmente aquí (agent.isStopped = true) 
        // porque ya se detuvo solo con agent.stoppingDistance.

        // 3. Comprobar si es hora de atacar
        if (Time.time >= nextAttackTime)
        {
            // 💥 ACTIVA LA ANIMACIÓN DE ATAQUE (TRIGGER)
            if (anim != null) 
            {
                anim.SetTrigger(ATTACK_ANIM_PARAM); 
            }
            
            // --- CÓDIGO DE DAÑO ---
            Debug.Log(gameObject.name + " ¡Ataca al jugador!");

            nextAttackTime = Time.time + attackRate;
        }
    }
}   