
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using NUnit.Framework.Internal;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuracion Spawn")]
    private float spawnRadius = 30f;


    [Header("Game object")]
    [SerializeField] private Transform player;


    [Header("Scriptable objects")]

    [SerializeField] private List<Wavedatos> oleadas;
    

    //////////////////// funciones propias /////////////////////////
    private IEnumerator spawn(Wavedatos oleada)
    {
        for (int i = 0; i <= oleada.CantidadDeEnemigos; i++)
        {

        Vector3 spawnPosition;

        do
        {
            Vector2 randomPunto = UnityEngine.Random.insideUnitCircle.normalized * spawnRadius;
            spawnPosition = player.position + new Vector3(randomPunto.x, 0, randomPunto.y);
        }
        while (IsInNoSpawnZone(spawnPosition)); //si cae en zona prohibida, busca otro

        Vector3 posiciónFinal = AjustarAlturaTerreno(spawnPosition);
        Instantiate(oleada.EnemyPrefab, posiciónFinal, Quaternion.identity);
        yield return new WaitForSeconds(oleada.SpawnRate);
        }
    }

    private Vector3 AjustarAlturaTerreno(Vector3 posicion)
    // lanza un raycast hacia arriba y abajo para que el enemigo spawnee en el suelo
    {
        // Empezamos un poco arriba
        Vector3 posArriba = posicion + Vector3.up * 20f;

        // Raycast hacia abajo para encontrar el suelo
        if (Physics.Raycast(posArriba, Vector3.down, out RaycastHit hit, 50f))
        {
            // Devolvemos la posición correcta sobre el terreno
            return new Vector3(posicion.x, hit.point.y, posicion.z);
        }

        // Si no detecta nada, se devuelve tal cual
        return posicion;
    }


    private bool IsInNoSpawnZone(Vector3 position)
    // comprueba si la posicion dada esta en una zona prohibida
    {
        Collider[] hits = Physics.OverlapSphere(position, 0.5f); // radio pequeño

        foreach (var h in hits)
        {
            if (h.CompareTag("nospawn"))
            {
                return true;
            }
        }

        return false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GenerarOleadas());
    }

    private IEnumerator GenerarOleadas()
    {
        foreach (Wavedatos oleadaActual in oleadas)
        {
            StartCoroutine(spawn(oleadaActual));
            yield return new WaitForSeconds(oleadaActual.OleadaTime);
        }
    }
}
