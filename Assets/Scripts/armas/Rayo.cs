using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Rayo : MonoBehaviour
{
    private LanzadorArma lanzador;
    [Header("Stats")]
    public weaponStats stats;
    
    [Header("Datos del Rayo")]
    private GameObject player;
    private List<GameObject> lista_enemigos; // una lista que almacena todos los enemigos que estan actualmente en el rayo



    void Start()
    {
        lanzador = FindAnyObjectByType<LanzadorArma>();
        lista_enemigos = new List<GameObject>();
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = player.transform.position + player.transform.forward * (4f + 0.1f * lanzador.statsRayo.level);

        float radioBase = 0.1f;             // radio base del cilindro
        float aumentoPorNivel = 0.1f;       // cuánto aumenta por nivel
        float alturaBase = 4f;            // altura base del cilindro
        float nuevaAltura = alturaBase + (lanzador.statsRayo.level * aumentoPorNivel);
        float nuevoRadio = radioBase + (lanzador.statsRayo.level * aumentoPorNivel);
        

        transform.localScale = new Vector3(
            nuevoRadio,
            nuevaAltura,
            nuevoRadio
        );

        if (player)
        {
            transform.SetParent(player.transform);
        }
        StartCoroutine(DañoRayo());
        Destroy(gameObject, lanzador.statsRayo.tiempoVida);
    }

    // private void OnTriggerStay(Collider other) {
    //     if (other.CompareTag("Enemy"))
    //     {
    //         EnemyControl enemy = other.GetComponent<EnemyControl>();
    //         if (enemy != null)
    //         {
    //             enemy.Recibirdano(damage);
    //         }
    //     }
    // }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            lista_enemigos.Add(other.GameObject());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
               lista_enemigos.Remove(other.GameObject());
        }
    }

    public IEnumerator DañoRayo()
    {
        while (true)
        {
            for (int i = lista_enemigos.Count - 1; i >= 0; i--)
        {
            GameObject enemigo = lista_enemigos[i];

            // si el enemigo fue destruido se elimina para evitar errores
            if (enemigo == null)
            {
                lista_enemigos.RemoveAt(i);
                continue;
            }

            EnemyControl control = enemigo.GetComponent<EnemyControl>();
            if (control == null)
            {
                lista_enemigos.RemoveAt(i);
                continue;
            }

            control.Recibirdano(lanzador.statsRayo.damage, player.transform); // le pasamos el transform del player para que quede mas realista el rayo
        }
            yield return new WaitForSeconds(lanzador.statsRayo.intervalo);
        }
    }
}
