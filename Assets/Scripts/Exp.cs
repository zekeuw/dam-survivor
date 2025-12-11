using UnityEngine;

public class Exp : MonoBehaviour
{
    // este script hace cosas visuales con los orbes de exp.

    public float amplitude = 0.5f;  // que tanto sube y baja
    public float speed = 2f;        // velocidad del movimiento de la animacion de subir y bajar 
    private float startY;
    public bool isChasing = false; // Cuando el jugador recoje la experiencia esto pasa a true
    private float chaseSpeed = 15f;
    public Transform jugador;
    void Start()
    {
        startY = transform.position.y;
    }

    void FixedUpdate()
    {
        if (!isChasing) // solo hace la animacion si no esta siguiendo al jugador
        {
            float newY = startY + Mathf.Sin(Time.time * speed) * amplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        } else
        {
            ChasePlayer(jugador);
        }
    }

    public void ChasePlayer(Transform playerTransform)
    {
        if (playerTransform == null) return;
        transform.position = Vector3.MoveTowards(
            transform.position,
            playerTransform.position,
            chaseSpeed * Time.deltaTime
        );
    }
}
