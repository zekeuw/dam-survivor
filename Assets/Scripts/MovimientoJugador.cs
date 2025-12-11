using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour
{
    /////////////////////////////////////////////////// Variables ////////////////////////////////////
    public bool canMove = true;
    private float velocidadMovimiento = 5f;
    private float velocidadRotacion = 10f;
    private Vector2 direccionPlana;
    public Controles control;
    public bool pausa = false;
    public Canvas canvasPausa;

    /////////////////////////////////// Funciones Unity //////////////////////////////////////////////

    private void Awake()
    {
        control = new Controles();
    }

    private void OnEnable()
    {
        control.Pausa.BotonEscape.performed += ctx => pausar();
        control.Enable();
    }

    private void OnDisable()
    {
        control.Disable();
    }

    void Update()
    {
        if (canMove == true)
        {
            direccionPlana = control.Player.Move.ReadValue<Vector2>();

            Vector3 direccionMovimiento = new Vector3(direccionPlana.x, 0f, direccionPlana.y);
            direccionMovimiento.Normalize();


            transform.position += direccionMovimiento * velocidadMovimiento * Time.deltaTime;
            if (direccionMovimiento != Vector3.zero)
            {

                Quaternion rotacionObjetivo = Quaternion.LookRotation(direccionMovimiento);

                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadRotacion * Time.deltaTime);
                
            }

        }
    }
    public void pausar()
    {
        if (!pausa)
        {
            canvasPausa.enabled = true;
            pausa = true;
            canMove = false;
            Time.timeScale = 0f;
        }
        else
        {
            canvasPausa.enabled = false;
            pausa = false;
            canMove = true;
            Time.timeScale = 1f;
        }
    }
}
