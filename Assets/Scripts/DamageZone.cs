using UnityEngine;

public class DamageZone : MonoBehaviour
{
    // Asigna el daño que esta zona inflige
    public int damageAmount = 1; 

    // Referencia al Player (para infligir el daño)
    private Player playerHealth; 

    void Start()
    {
        // Búsqueda del script Player en el objeto con tag "Player"
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerHealth = playerObj.GetComponent<Player>();
        }
        
        if (playerHealth == null)
        {
            Debug.LogError("DamageZone no pudo encontrar el script Player en el objeto con tag 'Player'.");
        }
    }

    // Se llama cuando un objeto entra en el Trigger
    private void OnTriggerEnter(Collider other)
    {
        // Verifica si el objeto que entró es el Player (debe tener el tag "Player")
        if (other.CompareTag("Player") && playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
            Debug.Log("ZOMBIE: Daño aplicado al Player por colisión de mano.");

            // Desactivamos el collider inmediatamente después de golpear
            // para evitar daño múltiple en el mismo frame
            GetComponent<Collider>().enabled = false; 
        }
    }
}