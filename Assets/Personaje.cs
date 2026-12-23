using UnityEngine;

[CreateAssetMenu(menuName = "Juego/Personaje")]
public class Personaje : ScriptableObject
{
    public string nombre;
    [Range(1, 3)] public int rareza = 1;
    public int poder = 20;
    public Color color = Color.white;
    public float alcance = 2.5f;
    public float enfriamiento = 0.5f;
    public string habilidad = "Golpe";
    public float multiplicador = 3f;
    public float radio = 4f;
    public float recarga = 5f;
}