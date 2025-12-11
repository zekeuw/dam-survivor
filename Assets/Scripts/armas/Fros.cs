using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Fros : MonoBehaviour
{    
    private LanzadorArma lanzador;

    [Header("Datos del FROS")]
    private GameObject player;
    private List<GameObject> lista_enemigos; // una lista que almacena todos los enemigos que estan actualmente en el rayo

    void Start()
    {
        lanzador = FindAnyObjectByType<LanzadorArma>();

        lista_enemigos = new List<GameObject>();
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = player.transform.position;
        //movemos el objeto 0.5 hacia abajo

        float radioBase = 10f;             // radio base del cilindro
        float aumentoPorNivel = 0.25f;       // cuánto aumenta por nivel
        float nuevoRadio = radioBase + (lanzador.statsFrost.level * aumentoPorNivel);


        transform.localScale = new Vector3(
            nuevoRadio,
            transform.localScale.y,
            nuevoRadio
        );

        transform.position = (transform.position + new Vector3(0, -0.5f, 0));
        if (player)
        {
            transform.SetParent(player.transform);
        }
        StartCoroutine(DañoRayo());
        Destroy(gameObject, lanzador.statsFrost.tiempoVida);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            lista_enemigos.Add(other.gameObject);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            lista_enemigos.Remove(other.gameObject);
        }
    }
    public IEnumerator DañoRayo()
    {
        while (true)
        {
            for (int i = lista_enemigos.Count - 1; i >= 0; i--)
        {
            GameObject enemigo = lista_enemigos[i];

            // si el enemigo fue destruido se elimina de la lista para evitar errores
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

            control.AplicarCongelacion(lanzador.statsFrost.duracionEfecto, lanzador.statsFrost.intensidadEfecto, 0.5f);

            control.Recibirdano(lanzador.statsFrost.damage, transform);
            
        }
            yield return new WaitForSeconds(lanzador.statsFrost.intervalo);
        }
    }

}
