using UnityEngine;

public class EnemyZigZagMovement : MonoBehaviour
{
    public Transform target;              // El jugador
    public float moveSpeed = 3f;          // Velocidad hacia el jugador
    public float zigZagIntensity = 2f;    // Qué tan ancho es el zig zag
    public float zigZagSpeed = 5f;        // Qué tan rápido oscila

    private float randomOffset;

    void Start()
    {
        // Para que cada enemigo se mueva distinto
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (target == null) return;

        // Dirección hacia el jugador
        Vector3 direction = (target.position - transform.position).normalized;

        // Movimiento lateral en zig-zag usando seno
        Vector3 sideMovement = transform.right * Mathf.Sin((Time.time + randomOffset) * zigZagSpeed) * zigZagIntensity;

        // Movimiento final
        Vector3 finalDirection = (direction + sideMovement);
        finalDirection.y = 0; // evita empujar hacia arriba o abajo


        // Mover suavemente
        transform.position += finalDirection * moveSpeed * Time.deltaTime;

        // Girar para mirar al jugador (opcional, pero se ve mejor)
        transform.LookAt(target);
    }
}
