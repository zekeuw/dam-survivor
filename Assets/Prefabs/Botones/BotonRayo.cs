using UnityEngine;
using UnityEngine.UI;

public class BotonRayo : MonoBehaviour
{
        public Button botonRayo;
    void Start()
    {
        botonRayo = GetComponent<Button>();
        botonRayo.onClick.AddListener(() =>
        {
            LanzadorArma lanzador = FindAnyObjectByType<LanzadorArma>();
            lanzador.subirNivelRayo();
            Time.timeScale = 1f;
            GameObject.FindGameObjectWithTag("Player").GetComponent<MovimientoJugador>().canMove = true;
            
            GameObject canvas = GameObject.FindGameObjectWithTag("MenuMejoras");
            Destroy(canvas);
        });
    }
}
