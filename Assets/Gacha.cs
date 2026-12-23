using UnityEngine;
using TMPro;

public class Gacha : MonoBehaviour
{
    public Torre torre;
    public Ataque ataque;
    public TMP_Text resultado;
    public Personaje[] personajes;
    public Habilidad habilidad;

    void Start() => ActualizarDano();

    public void Invocar()
    {
        if (!torre.Gastar(100)) { resultado.text = "Faltan diamantes"; return; }

        int garantia = PlayerPrefs.GetInt("garantia", 0) + 1;
        float t = Random.value;
        int rareza = garantia >= 50 || t < 0.03f ? 3 : t < 0.23f ? 2 : 1;
        if (rareza == 3) garantia = 0;

        var opciones = System.Array.FindAll(personajes, p => p.rareza == rareza);
        var elegido = opciones[Random.Range(0, opciones.Length)];
        int copias = PlayerPrefs.GetInt(elegido.name, 0) + 1;

        PlayerPrefs.SetInt(elegido.name, copias);
        PlayerPrefs.SetInt("garantia", garantia);
        PlayerPrefs.Save();

        resultado.text = $"{elegido.nombre} ({copias} ★)";
        ActualizarDano();
    }

    void ActualizarDano()
    {
        Personaje activo = null;
        int mejor = 0;

        foreach (var p in personajes)
        {
            int copias = PlayerPrefs.GetInt(p.name, 0);
            if (copias == 0) continue;

            int poder = p.poder + p.poder * (copias - 1) / 10;
            if (poder > mejor) { mejor = poder; activo = p; }
        }

        ataque.dano = 100 + mejor;
        if (activo == null) return;

        ataque.alcance = activo.alcance;
        ataque.enfriamiento = activo.enfriamiento;
        ataque.GetComponent<Renderer>().material.color = activo.color;
        habilidad.Equipar(activo);
    }
}