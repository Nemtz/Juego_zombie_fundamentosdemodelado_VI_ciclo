using UnityEngine;
using UnityEngine.AI;

public class ZombieController : MonoBehaviour
{
    // Define los estados de comportamiento del zombie
    public enum ZombieState { Idle, Chasing, Attacking }
    public ZombieState currentState = ZombieState.Idle; 

    // --- Componentes ---
    [Header("Componentes")]
    public Transform Objetivo;
    public NavMeshAgent IA;
    public Animator Animador;
    public Collider colliderDeDano; 

    // --- Parámetros de Movimiento y Ataque ---
    [Header("Parámetros de Movimiento y Ataque")]
    public float VelocidadPersecucion = 5f;
    public float RangoDeVision = 25f; 
    public float RangoDeAtaque = 1.8f;
    public float MargenDeSalidaDeAtaque = 0.5f; 
    public float TiempoEntreAtaques = 2.0f;
    public float DuracionGolpe = 0.3f; 

    // --- 🔊 VARIABLES DE AUDIO ---
    [Header("Audio")]
    public AudioSource zombieAudioSource;
    public AudioClip zombieAttackSound; // <-- Sonido 'zombie'

    // --- Variables de Control ---
    private float tiempoSiguienteAtaque;

    // --- Parámetros del Animator ---
    private readonly int Anim_Movement = Animator.StringToHash("movement");
    private readonly int Anim_AttackTrigger = Animator.StringToHash("AttackTrigger");
    
    void Start()
    {
        IA = GetComponent<NavMeshAgent>();
        Animador = GetComponent<Animator>();
        
        // Obtener AudioSource si no está asignado
        if (zombieAudioSource == null)
        {
            zombieAudioSource = GetComponent<AudioSource>();
        }

        if (Objetivo == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
            {
                Objetivo = playerObject.transform;
            }
        }

        tiempoSiguienteAtaque = Time.time;
        IA.speed = VelocidadPersecucion; 

        if (colliderDeDano != null)
        {
            colliderDeDano.enabled = false;
        }
    }

    void Update()
    {
        if (Objetivo == null || IA == null || Animador == null) return;

        float distanciaAlObjetivo = Vector3.Distance(transform.position, Objetivo.position);

        // --- Lógica de Transición de Estados ---
        // ... (Se mantiene la misma lógica de estados)
        if (currentState == ZombieState.Attacking)
        {
            if (distanciaAlObjetivo > RangoDeAtaque + MargenDeSalidaDeAtaque)
            {
                currentState = ZombieState.Chasing;
            }
        }
        else 
        {
            if (distanciaAlObjetivo < RangoDeAtaque)
            {
                currentState = ZombieState.Attacking;
            }
            else if (distanciaAlObjetivo < RangoDeVision)
            {
                currentState = ZombieState.Chasing;
            }
            else
            {
                currentState = ZombieState.Idle; 
            }
        }
        
        // Ejecución de la lógica del estado actual
        switch (currentState)
        {
            case ZombieState.Idle:
                DetenerMovimiento();
                break;
            case ZombieState.Chasing:
                PerseguirJugador();
                break;
            case ZombieState.Attacking:
                AtacarJugador();
                break;
        }

        // Control de Animación de Movimiento
        Vector3 velocidadHorizontal = IA.velocity;
        velocidadHorizontal.y = 0;
        Animador.SetFloat(Anim_Movement, velocidadHorizontal.magnitude);
    }

    void DetenerMovimiento()
    {
        IA.isStopped = true; 
    }

    void PerseguirJugador()
    {
        IA.isStopped = false;
        IA.speed = VelocidadPersecucion;
        IA.SetDestination(Objetivo.position);
    }

    void AtacarJugador()
    {
        IA.isStopped = true;
        RotarHaciaObjetivo();

        if (Time.time >= tiempoSiguienteAtaque)
        {
            tiempoSiguienteAtaque = Time.time + TiempoEntreAtaques;

            // 🔊 SONIDO DE ATAQUE DEL ZOMBIE
            if (zombieAudioSource != null && zombieAttackSound != null)
            {
                zombieAudioSource.PlayOneShot(zombieAttackSound);
            }

            Animador.SetTrigger(Anim_AttackTrigger); 
            
            if (colliderDeDano != null)
            {
                colliderDeDano.enabled = true;
                Invoke(nameof(DesactivarDano), DuracionGolpe); 
            }
        }
    }

    // --- Funciones de Utilidad (RotarHaciaObjetivo, DesactivarDano) se mantienen igual ---

    void RotarHaciaObjetivo()
    {
        Vector3 direccion = (Objetivo.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direccion.x, 0, direccion.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }
    
    void DesactivarDano()
    {
        if (colliderDeDano != null)
        {
            colliderDeDano.enabled = false;
        }
    }
}