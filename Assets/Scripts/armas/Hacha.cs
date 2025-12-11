using UnityEngine;

public class Hacha : MonoBehaviour
{
    private LanzadorArma lanzador;
    
    // Update is called once per frame
    void Start()
    {
        lanzador = FindAnyObjectByType<LanzadorArma>();
        Destroy(gameObject, lanzador.statsHacha.tiempoVida);
    }
    void FixedUpdate()
    {
        transform.Translate(Vector3.forward * lanzador.statsHacha.speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Enemy"))
        {
            EnemyControl enemy = other.GetComponent<EnemyControl>();
            if (enemy != null)
            {
                enemy.Recibirdano(lanzador.statsHacha.damage, transform);
            }
        }
    }
  
}
