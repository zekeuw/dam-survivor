using UnityEngine;

public class Slash : MonoBehaviour
{
    private LanzadorArma lanzador;

    [Header("Datos del Slash")]
    private GameObject player;


    // Update is called once per frame
    void Start()
    {
        lanzador = FindAnyObjectByType<LanzadorArma>();
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = player.transform.position + player.transform.forward;
        float radioBase = 10f;             // radio base del cilindro
        float aumentoPorNivel = 0.25f;       // cuánto aumenta por nivel
        float nuevoRadio = radioBase + (lanzador.statsFrost.level * aumentoPorNivel);


        transform.localScale = new Vector3(
            nuevoRadio,
            transform.localScale.y,
            nuevoRadio
        );
        if (player)
        {
            transform.SetParent(player.transform);
        }
        Destroy(gameObject, lanzador.statsSlash.tiempoVida);
    }

    void Update()
    {
        if (player != null)
        {
            transform.position = player.transform.position + player.transform.forward;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyControl enemy = other.GetComponent<EnemyControl>();
            if (enemy != null)
            {
                enemy.Recibirdano(lanzador.statsSlash.damage, player.transform);
            }
        }
    }
}
