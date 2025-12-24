using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUIController : MonoBehaviour
{
    [Header("Paneles UI")]
    [Tooltip("Arrastra aquí el panel principal de Victoria (donde están los botones JUGAR, CRÉDITOS, SALIR).")]
    public GameObject mainVictoryPanel;

    [Tooltip("Arrastra aquí el panel de Créditos (el que se activa al presionar CRÉDITOS).")]
    public GameObject creditsPanel;

    void Start()
    {
        // Aseguramos el estado inicial de los paneles al cargar la escena
        if (mainVictoryPanel != null)
            mainVictoryPanel.SetActive(true);

        if (creditsPanel != null)
            creditsPanel.SetActive(false);
            
        Time.timeScale = 1f; // Asegurar que el tiempo esté corriendo para poder salir
    }

    // --- ACCIONES PRINCIPALES ---

    // 1. Botón "VOLVER A JUGAR"
    public void VolverAJugar()
    {
        // Carga la escena principal del juego (asumiendo que es la siguiente en el Build Index)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); 
    }

    // 2. Botón "CRÉDITOS" (Activa el panel de Créditos)
    public void MostrarCreditos()
    {
        if (mainVictoryPanel != null)
            mainVictoryPanel.SetActive(false); // Oculta el panel principal

        if (creditsPanel != null)
            creditsPanel.SetActive(true); // Muestra el panel de créditos
    }

    // 3. Botón "SALIR" (o SALIR de créditos)
    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f; 
        // Asegúrate de que "Menu" es el nombre exacto de tu escena
        SceneManager.LoadScene("Menu"); 
    }

    // 4. Botón para salir de la aplicación (Opcional, si quieres que el botón SALIR haga esto)
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo de la aplicación...");
        Application.Quit();
    }
}
