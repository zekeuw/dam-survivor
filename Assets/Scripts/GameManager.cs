using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject jugador;
    public Canvas canvasPausa;
    public Canvas canvasMejoras;
    public int BufferMenus = 0;
    
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        jugador = GameObject.FindWithTag("Player");
    }

    public void pausa()
    {
        MovimientoJugador movimiento = jugador.GetComponent<MovimientoJugador>();
        movimiento.pausar();
    }

    public void empezar()
    {
        SceneManager.LoadScene("mapa 2");
    }

    void FixedUpdate()
    {
        GameObject canvasActual = GameObject.FindGameObjectWithTag("MenuMejoras");
        Debug.Log(canvasActual);
        if (BufferMenus > 0 && canvasActual == null)
        {
            Debug.Log("Abriendo menu mejoras desde game manager");
            BufferMenus -= 1;
            Instantiate(canvasMejoras);
        }
    }
    public void salir()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MenúPrincipal");
    }
}
