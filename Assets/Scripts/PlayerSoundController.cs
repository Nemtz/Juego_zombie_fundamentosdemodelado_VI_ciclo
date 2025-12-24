using UnityEngine;

public class PlayerSoundController : MonoBehaviour
{
    // Ahora usamos DOS AudioSource para separar el sonido de loop (correr) del one-shot (sfx)
    [Header("Componentes de Audio")]
    [Tooltip("Fuente para el sonido de Correr (Loop). Debe tener 'Loop' marcado en el Inspector.")]
    public AudioSource movementAudioSource;      
    [Tooltip("Fuente para sonidos puntuales (Salto, Daño, Muerte).")]
    public AudioSource sfxAudioSource;      

    [Header("Clips de Audio")]
    public AudioClip correrSound;
    public AudioClip saltoSound;
    public AudioClip recibirDanoSound;
    public AudioClip gameoverSound;

    void Awake()
    {
        // 1. Configuración del Audio de Movimiento (Loop)
        if (movementAudioSource != null)
        {
            // Asignamos el clip de correr al AudioSource.
            movementAudioSource.clip = correrSound;
            // Quitamos PlayOnAwake por si acaso, el script lo controlará.
            movementAudioSource.playOnAwake = false;
            // NOTA: 'Loop' DEBE ESTAR MARCADO en el Inspector para este AudioSource.
        }

        // 2. Configuración del Audio de SFX (One-Shot)
        if (sfxAudioSource != null)
        {
            sfxAudioSource.loop = false;
            sfxAudioSource.playOnAwake = false;
        }
    }

    // --- LÓGICA DE CORRER (LOOP) ---

    // Llama a esta función para iniciar el sonido de correr
    public void StartRunning()
    {
        if (movementAudioSource != null && !movementAudioSource.isPlaying)
        {
            movementAudioSource.Play();
        }
    }

    // Llama a esta función para detener el sonido de correr
    public void StopRunning()
    {
        if (movementAudioSource != null && movementAudioSource.isPlaying)
        {
            movementAudioSource.Stop();
        }
    }

    // --- FUNCIONES PÚBLICAS PARA REPRODUCIR SFX (PlayOneShot) ---

    // Todas las funciones de SFX ahora usan el sfxAudioSource
    public void PlaySalto()
    {
        if (sfxAudioSource != null && saltoSound != null)
        {
            sfxAudioSource.PlayOneShot(saltoSound);
        }
    }

    public void PlayRecibirDano()
    {
        if (sfxAudioSource != null && recibirDanoSound != null)
        {
            sfxAudioSource.PlayOneShot(recibirDanoSound);
        }
    }

    public void PlayMuerte()
    {
        // Detenemos el sonido de correr antes de la muerte
        StopRunning(); 

        if (sfxAudioSource != null && gameoverSound != null)
        {
            sfxAudioSource.PlayOneShot(gameoverSound);
        }
    }
}