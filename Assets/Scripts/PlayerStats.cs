using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxhp = 100;
    public int hp;
    public int nivel = 1;
    private int nivelReal = 1;  // si cambiamos el nivel desde el inpector esto registra que nivel teniamos antes
    public int exp = 0;
    public int nextLevel = 30;
    private int defensa = 1; 
    private float agilidad = 1f; // no se si esto lo vamos a poner
    private float velocidadMovimiento = 1f;
    private bool estaVivo = true;

    private MovimientoJugador movimiento; /// con esto pillaremos el script para decirle que no se mueva al perder

    public Canvas CanvasGameOver;

    // knockback
    private float knockbackForce = 2f;
    private Rigidbody rb;

    /////////////// efectos visuales del daño ///////////////
    private float intensidadRoja = 0.7f;   // cuánto rojo se mezcla
    private float duracionRoja = 0.3f;     // duración del efecto
    private Coroutine damageCoroutine;
    private Renderer rend;
    private MaterialPropertyBlock block;
    private Color colorOriginal;

    public Canvas canvasMejoras;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxhp;
        rb = gameObject.GetComponent<Rigidbody>();

        movimiento = gameObject.GetComponent<MovimientoJugador>();

        // --- Setup renderer y color original ---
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
        //comprobaremos si los niveles no cuadran y subiran o bajaran el nivel acorde
        if (nivel != nivelReal)
        {
            if (nivelReal < nivel)
            {
                // si el nivel real es menor que el nivel del inspector subimos el nivel
                for (int i = nivelReal; i < nivel; i++)
                {
                    SubirNivelConsola(true);
                }
                
            }
            else
            {
                for (int i = nivelReal; i > nivel; i--)
                {
                    SubirNivelConsola(false);
                }
                
            }
        }
    }


    //////////////////////////////////////////funciones propias //////////////////////////////////////
    public void pillarDaño(int dmg, Transform enemy)
    // el transform es para aplicar el knockback
    {
        if (!estaVivo) return;

        if (dmg > defensa)
        {
            hp -= dmg - defensa;
            if (hp <= 0)
            { 
                estaVivo = false;
                Debug.Log("za matao");
                movimiento.canMove = false;
                movimiento.control.Disable();
                rb.freezeRotation = false;
                gameObject.GetComponent<LanzadorArma>().Morir();
                CanvasGameOver.enabled = true;

            }
            else
            {
                StartCoroutine(AplicarKnockback(enemy, dmg));
                EfectoDaño();
                FollowCamera cam = FindAnyObjectByType<FollowCamera>();
                cam.StartCoroutine(cam.Shake(0.1f, 0.15f));
            }
        }
    }
    public void EfectoDaño()
    {

        if (damageCoroutine != null)
        {
            // Si pilla daño dos veces muy rápido, reinicia la primera corrutina
            StopCoroutine(damageCoroutine);
            RestaurarColor();
        }

        damageCoroutine = StartCoroutine(DañoTemporal());
    }

    private IEnumerator DañoTemporal()
    {
        // Mezcla color original con rojo
        if (rend != null)
        {
            Color colorRojo = Color.red;
            Color colorMezclado = Color.Lerp(colorOriginal, colorRojo, intensidadRoja);

            block.SetColor("_Color", colorMezclado);
            rend.SetPropertyBlock(block);

            // Emisión roja suave
            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", colorRojo * 0.3f);
        }

        yield return new WaitForSeconds(duracionRoja);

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

        // 1. Calcular la dirección del empuje
        Vector3 direccionEmpuje = (transform.position - origenAtaque.position).normalized;
        direccionEmpuje.y = 0;

        // 2. Aplicar fuerza
        float fuerzaTotal = knockbackForce;
        rb.AddForce(direccionEmpuje * fuerzaTotal, ForceMode.VelocityChange);

        // 3. Esperar un instante
        yield return new WaitForSeconds(0.15f);

        // 4. Frenar velocidad residual
        rb.linearVelocity = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    // esto se activa al tocar el area de recogida de exp (y las armas tambien pero esta quitado en los ajustes del proyecto)
    {
        if (other.CompareTag("Exp"))
        {
            Exp script = other.GetComponent<Exp>();
            if (script != null)
            {
                script.jugador = transform;
                script.isChasing = true;
                Destroy(other.gameObject, 20f);
                exp += 1;
                if (exp >= nextLevel)
                {

                    
                    SubirNivel(true); // llamamos a la funcion en true porque subimos niveles
                    
                }
            }
        } 
    }

    public void SubirNivel(bool subir) // este parametro determina si subimos o bajamos niveles
    {
        if (subir)
        {
            nivelReal += 1;
            nivel += 1;
            exp -= nextLevel;
            {
                exp = 0;
            }
            double bufferLevel = nextLevel * 1.1;
            nextLevel = (int)Math.Ceiling(bufferLevel);
            hp = maxhp;
            movimiento.canMove = false;
            
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            gameManager.BufferMenus += 1;

        } else
        {
            nivelReal -= 1;
            nivel -= 1;
            exp = 0; //como solo bajamos niveles desde el debug reiniciamos la exp y ya
            double bufferLevel = nextLevel * 0.9;
            nextLevel = (int)Math.Ceiling(bufferLevel);
            hp = maxhp;
        }
    }

    public void SubirNivelConsola(bool subir) // otra funcion que no actualiza nivel para que no haya problemas
    {
        if (subir)
        {
            nivelReal += 1;
            exp -= nextLevel;
            if (exp < 0)
            {
                exp = 0;
            }
            double bufferLevel = nextLevel * 1.2;
            nextLevel = (int)Math.Ceiling(bufferLevel);
            hp = maxhp;
            LanzadorArma lanzadorArma = gameObject.GetComponent<LanzadorArma>();
            lanzadorArma.subirNivel();

        } else
        {
            nivelReal -= 1;
            exp = 0; //como solo bajamos niveles desde el debug reiniciamos la exp y ya
            double bufferLevel = nextLevel * 0.9;
            nextLevel = (int)Math.Ceiling(bufferLevel);
            hp = maxhp;

        }
    }
}
