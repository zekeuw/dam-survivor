using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyControl : MonoBehaviour
{
    public GameObject Player;
    private int currentHP;
    public EnemyStats Stats;

    private float knockbackForce = 2f;
    private NavMeshAgent agent;
    private Rigidbody rb;

    private bool froze = false;

    // variables para el renderer
    private Coroutine damageCoroutine;
    private Renderer rend;
    private MaterialPropertyBlock block;
    private Color colorOriginal;
    private Coroutine freeze;

    public GameObject damageTextPrefab;
    public GameObject WorldCanvas;


    void Start()
    {
        WorldCanvas = GameObject.FindGameObjectWithTag("World canvas");
        Player = GameObject.FindGameObjectWithTag("Player");
        currentHP = Stats.MaxHP;

        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        agent.speed = Stats.Speed;

        // Obtener renderer
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            block = new MaterialPropertyBlock();
            rend.GetPropertyBlock(block);
            colorOriginal = rend.material.color;
        }
    }

    void FixedUpdate()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh && Player != null)
        {
            agent.SetDestination(Player.transform.position);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerStats script = collision.gameObject.GetComponent<PlayerStats>();
            script.pillarDaño(Stats.Damage, transform);
        }
    }


    public void Recibirdano(int danio, Transform origenAtaque)
    {
        int danioFinal = Mathf.Max(0, danio - Stats.Defense);
        currentHP -= danioFinal;

        if (danioFinal > 0)
        {
            StartCoroutine(AplicarKnockback(origenAtaque, danioFinal));
            EfectoDaño();
        }

        MostrarDaño(danioFinal);

        if (currentHP <= 0)
            Morir();
    }


    private void MostrarDaño(int danio)
    {
        if (damageTextPrefab != null)
        {
            GameObject dmgText = Instantiate(damageTextPrefab, WorldCanvas.transform);
            dmgText.transform.position = transform.position + Vector3.up * 2f;

            DamageText dmgScript = dmgText.GetComponent<DamageText>();
            if (dmgScript != null)
                dmgScript.SetText(danio);
        }
    }


    public void EfectoDaño()
    {
        if (froze)
            return;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            RestaurarColor();
        }

        damageCoroutine = StartCoroutine(DañoTemporal());
    }

    private IEnumerator DañoTemporal()
    {
        if (rend != null)
        {
            Color colorRojo = Color.red;
            Color colorMezclado = Color.Lerp(colorOriginal, colorRojo, 0.7f);

            block.SetColor("_Color", colorMezclado);
            rend.SetPropertyBlock(block);

            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", colorRojo * 0.3f);
        }

        yield return new WaitForSeconds(0.3f);

        RestaurarColor();
        damageCoroutine = null;
    }

    private void RestaurarColor()
    {
        if (rend != null)
        {
            block.SetColor("_Color", colorOriginal);
            rend.SetPropertyBlock(block);
            rend.material.SetColor("_EmissionColor", Color.black);
        }
    }


    private IEnumerator AplicarKnockback(Transform origenAtaque, int danioAplicado)
    {
        agent.enabled = false;

        Vector3 direccionEmpuje = (transform.position - origenAtaque.position).normalized;
        direccionEmpuje.y = 0;

        rb.AddForce(direccionEmpuje * knockbackForce, ForceMode.VelocityChange);

        yield return new WaitForSeconds(0.15f);

        rb.linearVelocity = Vector3.zero;

        agent.enabled = true;
    }


    private void Morir()
    {
        soltarExp();
        Destroy(gameObject);
    }

    private void soltarExp()
    {
        for (int i = 0; i < Stats.Exp; i++)
        {
            Vector2 randomPunto = Random.insideUnitCircle * Random.Range(0, 5);
            Vector3 spawnPosition = transform.position + new Vector3(randomPunto.x, 0, randomPunto.y);

            Instantiate(Stats.ExPrefab, spawnPosition, Quaternion.identity);
        }
    }

    // ============================================================
    // =============== SISTEMA DE CONGELACIÓN MODIFICADO ============
    // ============================================================

    public void AplicarCongelacion(float duracion, float slowAmount, float intensidad)
    {
        // Si ya estaba congelado, reiniciar colores y velocidad
        if (freeze != null)
        {
            StopCoroutine(freeze);
            RestaurarColorYVelocidad();
        }

        freeze = StartCoroutine(FreezeEffect(duracion, slowAmount, intensidad));
    }

    private IEnumerator FreezeEffect(float duracion, float slowAmount, float intensidad)
    {
        froze = true;

        // Aplicar slow
        agent.speed = Stats.Speed / slowAmount;

        // cambio de color a azul
        if (rend != null)
        {
            Color colorAzul = Color.blue;
            Color colorMezclado = Color.Lerp(colorOriginal, colorAzul, intensidad);

            block.SetColor("_Color", colorMezclado);
            rend.SetPropertyBlock(block);

            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", colorAzul * 0.3f);
        }

        yield return new WaitForSeconds(duracion);

        RestaurarColorYVelocidad();
        froze = false;
    }

    private void RestaurarColorYVelocidad()
    {
        if (rend != null)
        {
            block.SetColor("_Color", colorOriginal);
            rend.SetPropertyBlock(block);
            rend.material.SetColor("_EmissionColor", Color.black);
        }

        agent.speed = Stats.Speed;
    }
}
