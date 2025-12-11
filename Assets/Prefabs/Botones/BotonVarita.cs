using UnityEngine;
using UnityEngine.UI;

public class BotonVarita : MonoBehaviour
{
    public Button botonVarita;
    void Start()
    {
        botonVarita = GetComponent<Button>();
        botonVarita.onClick.AddListener(() =>
        {
            LanzadorArma lanzador = FindAnyObjectByType<LanzadorArma>();
            lanzador.subirNivelVarita();
            Time.timeScale = 1f;
            GameObject.FindGameObjectWithTag("Player").GetComponent<MovimientoJugador>().canMove = true;
            
            GameObject canvas = GameObject.FindGameObjectWithTag("MenuMejoras");
            Destroy(canvas);
        });
    }
}
