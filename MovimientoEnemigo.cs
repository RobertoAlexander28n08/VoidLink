using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float distancia = 3f;
    
    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Movimiento de vaivén (PingPong)
        float nuevaY = Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = posicionInicial + new Vector3(0, nuevaY, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Opcional: También puede detectar al jugador para restarle vida
        if (collision.CompareTag("Player"))
        {
            Debug.Log("¡Nave colisionó con enemigo!");
        }
    }
}