using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections; // Se mantiene por si se usa en otras funciones, aunque ya no en PlayerWins

// IMPORTANTE: Asegúrate de que las variables de la UI (botones, paneles) 
// estén correctamente arrastradas en el Inspector de Unity.

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    // --- CONSTANTES DE ESCENA ---
    private const string VICTORY_SCENE_NAME = "VictoryScreen"; 
    
    // ⬅️ CORRECCIÓN CRÍTICA (de la versión anterior): El nombre de la escena es "Menu".
    private const string MAIN_MENU_SCENE_NAME = "Menu"; // Nombre de la escena del Menú Principal

    // --- VARIABLES DE UI ---
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button go_ReiniciarButton; 
    public Button go_MenuButton; // Botón para ir al Menú Principal (o "Salir")
    
    [Header("Pause Menu")]
    public GameObject pausePanel;
    private bool isPaused = false;
    
    public Button p_ResumeButton; 
    public Button p_ReiniciarButton; 
    public Button p_MenuButton; // Botón para ir al Menú Principal (o "Salir")
    
    // --- 🔊 VARIABLES DE AUDIO ---
    [Header("Audio")]
    public AudioSource gameManagerAudioSource;
    public AudioClip victoriaSound; 
    public AudioClip gameoverSound; 

    // --- VARIABLES GENERALES ---
    private bool gameOverActivo = false;
    private bool gameWonActivo = false; 

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            if (gameManagerAudioSource == null)
            {
                // Intenta obtener el componente AudioSource si no está asignado
                gameManagerAudioSource = GetComponent<AudioSource>();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // Ocultar paneles al inicio
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); 
        
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // --- 1. ASIGNACIÓN DE LISTENERS PARA BOTONES DEL MENÚ DE PAUSA ---
        // REANUDAR (Resume)
        if (p_ResumeButton != null)
            p_ResumeButton.onClick.AddListener(TogglePause); 
        
        // REINICIAR PARTIDA (Restart)
        if (p_ReiniciarButton != null)
            p_ReiniciarButton.onClick.AddListener(RestartGame); 
            
        // SALIR (Menu) -> Llama a LoadMainMenu
        if (p_MenuButton != null)
            p_MenuButton.onClick.AddListener(LoadMainMenu); 
            
        // --- 2. ASIGNACIÓN DE LISTENERS PARA BOTONES DE GAME OVER ---
        // REINICIAR
        if (go_ReiniciarButton != null)
            go_ReiniciarButton.onClick.AddListener(RestartGame); 
            
        // MENÚ / SALIR -> Llama a LoadMainMenu
        if (go_MenuButton != null)
            go_MenuButton.onClick.AddListener(LoadMainMenu); 
            
        Time.timeScale = 1f; // Asegura que el juego inicia sin pausa
    }
    
    void Update()
    {
        // GESTIÓN DE LA PAUSA CON LA TECLA ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Solo permitir la pausa si el juego no ha terminado/ganado
            if (!gameOverActivo && !gameWonActivo)
            {
                TogglePause();
            }
        }
    }
    
    // --- GESTIÓN DE PAUSA Y GAME OVER ---

    public void GameOver() 
    {
        if (gameOverActivo || gameWonActivo) return; 
        
        if (isPaused) TogglePause();
        
        if (gameManagerAudioSource != null && gameoverSound != null)
        {
            gameManagerAudioSource.PlayOneShot(gameoverSound);
        }
        
        Time.timeScale = 0f; // Detiene el tiempo
        gameOverActivo = true;
        
        if (pausePanel != null) pausePanel.SetActive(false); 
        
        // MOSTRAR PANEL DE GAME OVER
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER";
        }
    }

    // RESTAURADA A CARGA DE ESCENA INMEDIATA
    public void PlayerWins()
    {
        if (gameOverActivo || gameWonActivo) return; 
        gameWonActivo = true;

        Debug.Log("¡Victoria! Cargando escena de victoria...");

        Time.timeScale = 1f; 
        
        // 1. Cargamos la escena inmediatamente.
        SceneManager.LoadScene(VICTORY_SCENE_NAME); 
        
        // 2. El audio debe reproducirse en el script de la escena "VictoryScreen"
    }

    // LA COROUTINE SE ELIMINA YA QUE NO SE NECESITA
    /*
    private IEnumerator HandleVictory()
    {
        // ... Lógica eliminada ...
    }
    */

    // Lógica para alternar la pausa
    public void TogglePause()
    {
        if (gameOverActivo || gameWonActivo) return; 
        
        isPaused = !isPaused; 

        if (isPaused)
        {
            Time.timeScale = 0f; // Detener el tiempo
            if (pausePanel != null)
            {
                pausePanel.SetActive(true); // Mostrar el menú de pausa
            }
        }
        else
        {
            Time.timeScale = 1f; // Reanudar el tiempo
            if (pausePanel != null)
            {
                pausePanel.SetActive(false); // Ocultar el menú de pausa
            }
        }
    }

    // --- FUNCIONES DE NAVEGACIÓN (ASIGNADAS A LOS BOTONES) ---

    // Reinicia el nivel actual
    public void RestartGame()
    {
        Debug.Log("Reiniciando partida...");
        Time.timeScale = 1f; 
        // Carga la escena actual por su índice
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Carga la escena del menú principal (SALIR)
    public void LoadMainMenu()
    {
        Debug.Log("Cargando Menú Principal...");
        Time.timeScale = 1f; 
        // Carga la escena definida en la constante MAIN_MENU_SCENE_NAME ("Menu")
        SceneManager.LoadScene(MAIN_MENU_SCENE_NAME);
    }
    
    // Cierra la aplicación (solo funciona en builds, no en el Editor o WebGL)
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}