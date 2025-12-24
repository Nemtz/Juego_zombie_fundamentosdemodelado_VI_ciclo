using UnityEngine;

// Este atributo garantiza que, si adjuntas este script a un GameObject,
// Unity automáticamente le añada el componente AudioSource, eliminando el error.
[RequireComponent(typeof(AudioSource))]
public class VictoryAudioPlayer : MonoBehaviour
{
    // Arrastra tu AudioClip de victoria a este campo en el Inspector
    public AudioClip victoryClip; 
    private AudioSource audioSource;

    void Awake()
    {
        // Ahora, gracias a [RequireComponent], esta línea NUNCA debería fallar.
        audioSource = GetComponent<AudioSource>();
        
        // El log de error de abajo ya no es necesario, pero lo mantendremos para consistencia.
        if (audioSource == null)
        {
            Debug.LogError("Error: AudioSource no encontrado en este objeto.");
        }
    }

    void Start()
    {
        // 1. Asegúrate de que el AudioClip esté asignado y el AudioSource exista.
        if (audioSource != null && victoryClip != null)
        {
            // 2. Asigna el clip al AudioSource
            audioSource.clip = victoryClip;
            
            // 3. ¡Reproduce el sonido inmediatamente al inicio de la escena!
            audioSource.Play();
            Debug.Log("Reproduciendo sonido de victoria.");
        }
        else if (victoryClip == null)
        {
            Debug.LogWarning("Advertencia: No hay AudioClip de victoria asignado en el Inspector.");
        }
    }
}