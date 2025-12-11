using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIStats : MonoBehaviour
{
    public PlayerStats jugador;

    [Header("Barras")]
    public Slider barraVida;
    public Slider barraExp;

    [Header("Texto")]
    public TMP_Text textoNivel;

    void Start()
    {
        // Inicializamos valores máximos
        barraVida.maxValue = jugador.maxhp;
        barraVida.value = jugador.hp;

        barraExp.maxValue = jugador.nextLevel;
        barraExp.value = jugador.exp;

        ActualizarUI();
    }

    void Update()
    {
        ActualizarUI();
    }

    void ActualizarUI()
    {
        barraVida.value = jugador.hp;

        barraExp.maxValue = jugador.nextLevel;
        barraExp.value = jugador.exp;

        textoNivel.text = "Nivel: " + jugador.nivel;
    }
}
