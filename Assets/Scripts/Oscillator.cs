using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [Header("Configuración de Oscilación")]
    [Tooltip("Distancia total que se moverá desde el punto de inicio.")]
    public float movementDistance = 5f; 
    
    [Tooltip("Velocidad o frecuencia de la oscilación.")]
    public float movementSpeed = 1f;

    [Tooltip("Eje sobre el que se aplicará el movimiento (ej: Vector3.right).")]
    public Vector3 movementAxis = Vector3.right; 
    
    private Vector3 startPosition;

    void Start()
    {
        // Guardar la posición inicial para que el movimiento sea relativo a ella.
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. Calcular la posición basada en el tiempo:
        // Mathf.Sin(Time.time * speed) oscila entre -1 y 1.
        float offset = Mathf.Sin(Time.time * movementSpeed) * movementDistance;

        // 2. Aplicar el desplazamiento al eje deseado:
        // movementAxis es un Vector3 que define la dirección (ej: (1, 0, 0) para X).
        transform.position = startPosition + (movementAxis.normalized * offset);
    }
}