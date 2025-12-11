using UnityEngine;
using UnityEngine.UI;

public class BotonSlash : MonoBehaviour
{
    public Button botonSlash;
    void Start()
    {
        botonSlash = GetComponent<Button>();
        botonSlash.onClick.AddListener(() =>
        {
            LanzadorArma lanzador = FindAnyObjectByType<LanzadorArma>();
            lanzador.subirNivelSlash();
            Time.timeScale = 1f;
            GameObject.FindGameObjectWithTag("Player").GetComponent<MovimientoJugador>().canMove = true;
            
            GameObject canvas = GameObject.FindGameObjectWithTag("MenuMejoras");
            Destroy(canvas);
        });
    }
}
