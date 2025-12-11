using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using Mono.Cecil;
using Unity.VisualScripting;
using UnityEngine;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class LanzadorArma : MonoBehaviour
{
    public List<GameObject> armaPrefab;

    // frost
    public weaponStats originalFrost;
    public weaponStats statsFrost;

    // hacha
    public weaponStats originalHacha;
    public weaponStats statsHacha;

    // rayo
    public weaponStats originalRayo;
    public weaponStats statsRayo;
    // slash
    public weaponStats originalSlash;
    public weaponStats statsSlash;

    //varita
    public weaponStats originalVarita;
    public weaponStats statsVarita;

    public float ratioDeDisparo; // Armas por segundo
    public Transform spawnPoint;
    public ArmasDebug control;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ////////////////////// abrimos todos los scriptable objects ////////////////////////
        statsFrost = Instantiate(originalFrost);
        statsHacha = Instantiate(originalHacha);
        statsRayo = Instantiate(originalRayo);
        statsSlash = Instantiate(originalSlash);
        statsVarita = Instantiate(originalVarita);
        startAllCoroutines();
       
        
    }

    void Awake()
    {
         control = new ArmasDebug();
    }

    void OnEnable()
    {
        control.debug.arma1.performed += ctx => subirNivelFrost();
        control.debug.arma2.performed += ctx => subirNivelHacha();
        control.debug.arma3.performed += ctx => subirNivelRayo();
        control.debug.arma4.performed += ctx => subirNivelVarita();
        control.debug.arma5.performed += ctx => subirNivelSlash();

        control.Enable();
    }

        void OnDisable()
        {
            control.Disable();
        }

    public void startAllCoroutines()
    {
        StartCoroutine(DelayedStart()); // agrega und delay al inicio de empezar
        foreach (GameObject arma in armaPrefab)
        {
            if (arma.GetComponent<Hacha>() != null)
            {
                if (statsHacha.level > 0)
                {
                    Hacha hacha = arma.GetComponent<Hacha>();
                    StartCoroutine(dispararArma(arma, statsHacha.cd));
                }
            }

            if (arma.GetComponent<Fros>() != null)
            {
                if (statsFrost.level > 0)
                {
                    Fros hacha = arma.GetComponent<Fros>();
                    StartCoroutine(dispararArma(arma, statsFrost.cd));
                }
            }

            if (arma.GetComponent<Rayo>() != null)
            {
                if (statsRayo.level > 0)
                {
                    Rayo hacha = arma.GetComponent<Rayo>();
                    StartCoroutine(dispararArma(arma, statsRayo.cd));
                }
            }

            if (arma.GetComponent<Slash>() != null)
            {
                if (statsSlash.level > 0)
                {
                    Slash hacha = arma.GetComponent<Slash>();
                    StartCoroutine(dispararArma(arma, statsSlash.cd));
                }
            }

            if (arma.GetComponent<Varita>() != null)
            {
                if (statsVarita.level > 0)
                {
                    Varita hacha = arma.GetComponent<Varita>();
                    StartCoroutine(dispararVarita(arma, statsVarita.cd));
                }
            }

            
            
        }
    }
    IEnumerator DelayedStart()
    {
        yield return null;  // Espera 1 frame (arregla el 90% de casos)
        yield return new WaitForSeconds(0.02f); // 20 ms extra por seguridad
    }

    public IEnumerator dispararArma(GameObject weapon, float cd)
    {
        while (true)
        {
            if (weapon.GetComponent<Hacha>() != null)
            {
                for (int i = 0; i < statsHacha.CantidadDisparos; i++)
                {
                    Instantiate(weapon, spawnPoint.position, transform.rotation * weapon.transform.rotation);
                    yield return new WaitForSeconds(0.2f); // pequeño delay entre cada hacha
                }
                yield return new WaitForSeconds(cd);

            } else
            {
                Instantiate(weapon, spawnPoint.position, transform.rotation * weapon.transform.rotation);
                yield return new WaitForSeconds(cd);
            }
        }
    }
    public IEnumerator dispararVarita(GameObject weapon, float cd)
    {
        while (true)
        {


            Collider[] hits = Physics.OverlapSphere(transform.position, 40f);

            if (hits.Length == 0)
            {
                yield return new WaitForSeconds(cd);
                continue;
            }
            
            // Elegir los enemigos más cercanos según CantidadDeEnemigos
            List<Transform> objetivos = hits
                .Where(h => h.CompareTag("Enemy"))
                .Select(h => h.transform)
                .OrderBy(t => Vector3.Distance(transform.position, t.position))
                .Take(statsVarita.CantidadDisparos)
                .ToList();

            // Instanciar un proyectil por cada enemigo
            foreach (Transform enemigo in objetivos)
            {
                GameObject p = Instantiate(
                    weapon, 
                    spawnPoint.position, 
                    transform.rotation * weapon.transform.rotation
                );

                Varita varitaInstance = p.GetComponent<Varita>();
                varitaInstance.enemigo = enemigo;

                yield return new WaitForSeconds(0.2f);
            }

            yield return new WaitForSeconds(cd);
        }
    }
    public void Morir()
    {
        StopAllCoroutines();
    }

    public void subirNivel() // esta funcion solo hara falta en los apartados 1,2 y 3, sube el nivel de todas las armas de la lista
    {

        foreach (GameObject arma in armaPrefab)
        {
            if (arma.GetComponent<Hacha>() != null)
            {
                subirNivelHacha();
            }

            if (arma.GetComponent<Fros>() != null)
            {
                subirNivelFrost();
            }

            if (arma.GetComponent<Rayo>() != null)
            {
                subirNivelRayo();
            }

            if (arma.GetComponent<Slash>() != null)
            {
                subirNivelSlash();
            }

            if (arma.GetComponent<Varita>() != null)
            {
                subirNivelVarita();
            }
        }
        StopAllCoroutines();
        startAllCoroutines();
    }
    public void subirNivelFrost()
    {
        statsFrost.level += 1;
        Debug.Log("subiendo nivel frost, nuevo nivel: " + statsFrost.level);
        if (statsFrost.level != 1)
        {
            float bufferDaño = statsFrost.damage * 1.1f;
            statsFrost.damage = (int)Math.Ceiling(bufferDaño);
            statsFrost.cd *= 0.99f;
            statsFrost.intervalo *= 0.99f;

            // enemigos congelados
            statsFrost.intensidadEfecto *= 1.2f;
            statsFrost.duracionEfecto *= 1.2f;
        }

        StopAllCoroutines();
        startAllCoroutines();
    }
    public void subirNivelVarita()
    {
        statsVarita.level += 1;
        Debug.Log("subiendo nivel varita, nuevo nivel: " + statsVarita.level);
        if (statsVarita.level != 1)
        {
            float bufferDaño = statsVarita.damage * 1.1f;
            statsVarita.damage = (int)Math.Ceiling(bufferDaño);
            statsVarita.CantidadDisparos += 1;
            statsVarita.cd *= 0.99f;
            statsVarita.speed *= 1.05f;
        }
        StopAllCoroutines();
        startAllCoroutines();
    }
    public void subirNivelHacha()
    {
        statsHacha.level += 1;
        Debug.Log("subiendo nivel hacha, nuevo nivel: " + statsHacha.level);
        if (statsHacha.level != 1)
        {
            float bufferDaño = statsHacha.damage * 1.1f;
            statsHacha.damage = (int)Math.Ceiling(bufferDaño);
            statsHacha.CantidadDisparos += 1;
            statsHacha.cd *= 0.99f;
            statsHacha.speed *= 1.05f;
        }
        StopAllCoroutines();
        startAllCoroutines();
    }

    public void subirNivelRayo()
    {
        statsRayo.level += 1;
        Debug.Log("subiendo nivel rayo, nuevo nivel: " + statsRayo.level);
        if (statsRayo.level != 1)
        {
            float bufferDaño = statsRayo.damage * 1.1f;
            statsRayo.damage = (int)Math.Ceiling(bufferDaño);
            statsRayo.cd *= 0.9f;
            statsRayo.intervalo *= 0.9f;
        }
        StopAllCoroutines();
        startAllCoroutines();

    }

    public void subirNivelSlash()
    {
        statsSlash.level += 1;
        Debug.Log("subiendo nivel slash, nuevo nivel: " + statsSlash.level);
        if (statsSlash.level != 1)
        {
            float bufferDaño = statsSlash.damage * 1.1f;
            statsSlash.damage = (int)Math.Ceiling(bufferDaño);
            statsSlash.cd *= 0.9f;
        }
        StopAllCoroutines();
        startAllCoroutines();

    }
}
