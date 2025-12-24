using UnityEngine;

public class VictoryItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Usamos el tag "Player"
        if (other.CompareTag("Player"))
        {
            // Verificamos que el GameManager exista
            if (GameManager.Instance != null)
            {
                // Llamamos a la nueva función para terminar el juego con victoria
                GameManager.Instance.PlayerWins();
                
                // Destruimos o desactivamos el objeto para que no se pueda agarrar de nuevo
                Destroy(gameObject); 
            }
            else
            {
                Debug.LogError("No se encontró GameManager.Instance en la escena. No se pudo declarar la victoria.");
            }
        }
    }
}
