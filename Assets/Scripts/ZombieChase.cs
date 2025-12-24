using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animation))] 
public class ZombieChase : MonoBehaviour
{
    // --- Configuración Pública (Ajustable en Inspector) ---
    public Transform Objetivo;         
    public float Velocidad = 3.0f;     
    public float RangoAtaque = 1.8f;   
    public float TasaAtaque = 1.5f;    // Cooldown: tiempo entre ataques
    public int DanoPorAtaque = 1;      // Daño infligido

    // Referencias a Componentes
    public NavMeshAgent IA; 
    public Animation Anim; 

    // Nombres de los clips de animación (Configurar en Inspector)
    public string NombreAnimacionCaminar = "caminar_zombie"; // Coincide con tu clip
    public string NombreAnimacionAtacar = "atacar_zombie";   // Coincide con tu clip

    private float tiempoProximoAtaque = 0f;

    void Awake()
    {
        // 💥 CORRECCIÓN DE REFERENCIA NULA (Inicialización)
        IA = GetComponent<NavMeshAgent>();
        Anim = GetComponent<Animation>();
        
        if (IA == null || Anim == null)
        {
            Debug.LogError("Error: Faltan componentes NavMeshAgent o Animation en el Zombie.");
            enabled = false;
            return;
        }

        // Configuración de NavMeshAgent
        IA.stoppingDistance = RangoAtaque; 
        
        // Búsqueda del objetivo si no está asignado
        if (Objetivo == null)
        {
            GameObject jugadorObj = GameObject.FindWithTag("Player");
            if (jugadorObj != null)
            {
                Objetivo = jugadorObj.transform;
            }
            else
            {
                Debug.LogError("No se encontró el objetivo con la etiqueta 'Player'.");
                enabled = false;
            }
        }
    }

    void Update()
    {
        if (Objetivo == null) return;
        
        IA.speed = Velocidad;
        IA.SetDestination(Objetivo.position); 
        
        float distanciaAlObjetivo = Vector3.Distance(transform.position, Objetivo.position);

        if (distanciaAlObjetivo <= RangoAtaque)
        {
            // Detener el movimiento y rotar
            IA.isStopped = true;
            RotarHaciaObjetivo();
            
            // Lógica de Ataque
            AtacarJugador();
        }
        else
        {
            // Continuar la persecución
            IA.isStopped = false;
            Anim.CrossFade(NombreAnimacionCaminar);
        }
    }

    void RotarHaciaObjetivo()
    {
        Vector3 dir = Objetivo.position - transform.position;
        dir.y = 0; 
        
        if (dir != Vector3.zero) 
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, 10f * Time.deltaTime);
        }
    }

    void AtacarJugador()
    {
        // 1. Siempre reproducir la animación al intentar atacar
        Anim.CrossFade(NombreAnimacionAtacar); 

        // 2. Controlar el daño con el Cooldown
        if (Time.time >= tiempoProximoAtaque)
        {
            Player playerHealth = Objetivo.GetComponent<Player>();

            if (playerHealth != null)
            {
                // La función TakeDamage debe ser pública en el script Player.cs
                playerHealth.TakeDamage(DanoPorAtaque); 
                Debug.Log("Daño infligido: " + DanoPorAtaque);
            }
            
            tiempoProximoAtaque = Time.time + TasaAtaque;
        }
    }
}