using UnityEngine;
using UnityEngine.UI;

public class BotonFrost : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Button botonFrost;
    void Start()
    {
        botonFrost = GetComponent<Button>();
        botonFrost.onClick.AddListener(() =>
        {
            LanzadorArma lanzador = FindAnyObjectByType<LanzadorArma>();
            lanzador.subirNivelFrost();
            Time.timeScale = 1f;
            GameObject.FindGameObjectWithTag("Player").GetComponent<MovimientoJugador>().canMove = true;
            GameObject canvas = GameObject.FindGameObjectWithTag("MenuMejoras");
            Destroy(canvas);
        });
    }
}
