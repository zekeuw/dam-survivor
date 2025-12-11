using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;

public class MenuMejoras : MonoBehaviour
{
    private GameObject player;

    public List<Button> botonesMejoras;

    private List<Button> botonesInstanciados = new();

    void Start()
    {
        player = GameObject.FindWithTag("Player");
    
    }

    void OnEnable()
    {

        List<Button> pool = new List<Button>(botonesMejoras);

        // Posiciones de los botones en el Canvas
        Vector2[] posiciones = new Vector2[]
        {
            new Vector2(-214.4f, -50),
            new Vector2(0, -50),
            new Vector2(214.4f, -50)
        };

        for (int i = 0; i < 3; i++)
        {
            // Elegir botón aleatorio sin repetir
            int index = Random.Range(0, pool.Count);
            Button prefab = pool[index];
            pool.RemoveAt(index);

            // Instanciar en el menú
            Button b = Instantiate(prefab, transform);
            b.GetComponent<RectTransform>().localPosition = posiciones[i];

            botonesInstanciados.Add(b);
        }
        Time.timeScale = 0f;
        player.GetComponent<MovimientoJugador>().canMove = false;
    }
}
