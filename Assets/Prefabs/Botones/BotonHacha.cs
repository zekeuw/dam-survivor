using UnityEngine;
using UnityEngine.UI;

public class BotonHacha : MonoBehaviour
{
    public Button botonHacha;
    void Start()
    {
        botonHacha = GetComponent<Button>();
        botonHacha.onClick.AddListener(() =>
        {
            LanzadorArma lanzador = FindAnyObjectByType<LanzadorArma>();
            lanzador.subirNivelHacha();
            Time.timeScale = 1f;
            GameObject.FindGameObjectWithTag("Player").GetComponent<MovimientoJugador>().canMove = true;
            
            GameObject canvas = GameObject.FindGameObjectWithTag("MenuMejoras");
            Destroy(canvas);
        });
    }

}
