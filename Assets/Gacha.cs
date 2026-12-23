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

    public static int Copias(Personaje p) => PlayerPrefs.GetInt(p.name, 0);

    public static int Poder(Personaje p) => p.poder + p.poder * (Copias(p) - 1) / 10;

    public void Elegir(Personaje p)
    {
        PlayerPrefs.SetString("elegido", p.name);
        PlayerPrefs.Save();
        ActualizarDano();
    }

    void ActualizarDano()
    {
        string elegido = PlayerPrefs.GetString("elegido", "");
        Personaje activo = null;

        foreach (var p in personajes)
        {
            if (Copias(p) == 0) continue;
            if (p.name == elegido) { activo = p; break; }
            if (activo == null || Poder(p) > Poder(activo)) activo = p;
        }

        habilidad.Equipar(activo);
        if (activo == null) return;

        ataque.dano = 100 + Poder(activo);
        ataque.alcance = activo.alcance;
        ataque.enfriamiento = activo.enfriamiento;
        ataque.GetComponent<Renderer>().material.color = activo.color;
    }
}