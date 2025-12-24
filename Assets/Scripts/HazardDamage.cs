using UnityEngine;

public class HazardDamage : MonoBehaviour
{
    // Daño que este objeto infligirá al jugador
    public int damageAmount = 1; 

    // Se dispara cuando el objeto (Hazard) toca otro Collider con 'Is Trigger'
    // o un CharacterController (como el de tu jugador).
    private void OnTriggerEnter(Collider other)
    {
        // Verificar si el objeto con el que colisionamos tiene la etiqueta "Player"
        if (other.CompareTag("Player"))
        {
            // 1. Intentar obtener el componente Player del objeto colisionado
            Player player = other.GetComponent<Player>();
            
            if (player != null)
            {
                // 2. Llamar a la función TakeDamage (que ya tiene la lógica de cooldown)
                player.TakeDamage(damageAmount);
            }
        }
    }
}