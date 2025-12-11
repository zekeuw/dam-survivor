using UnityEngine;

[CreateAssetMenu(fileName = "weaponStats", menuName = "Stats/Weapon", order = 1)]
public class weaponStats : ScriptableObject
{
    public int level;
    public int damage;
    public float tiempoVida;
    public float cd;
    public float intervalo;
    public float speed;
    public float duracionEfecto;
    public float intensidadEfecto;
    public int CantidadDisparos;
}
