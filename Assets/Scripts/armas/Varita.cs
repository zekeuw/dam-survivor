using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class Varita : MonoBehaviour
{
    private LanzadorArma lanzador;

    [Header("Stats")]
    public weaponStats stats;

    [Header("Datos de la varita")]

    public Transform enemigo;

    // Update is called once per frame
    void Start()
    {
        lanzador = FindAnyObjectByType<LanzadorArma>();    
        Destroy(gameObject, lanzador.statsVarita.tiempoVida);
    }
    void FixedUpdate()
    {
        if (enemigo != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                enemigo.position, 
                lanzador.statsVarita.speed * Time.deltaTime
            );
            

            Vector3 direccion = enemigo.position - transform.position;
            if (direccion != Vector3.zero) 
            {
                Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

                transform.rotation = rotacionObjetivo;
            }
        } else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Enemy"))
        {
            EnemyControl enemy = other.GetComponent<EnemyControl>();
            if (enemy != null)
            {
                enemy.Recibirdano(lanzador.statsVarita.damage, transform);
                Destroy(gameObject);
            }
        }
    }
  
}
