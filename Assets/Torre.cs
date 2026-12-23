using UnityEngine;
using TMPro;

public class Torre : MonoBehaviour
{
    public Enemigo enemigo;
    public VidaJugador jugador;
    public TMP_Text texto;
    int piso, diamantes;

    void Start()
    {
        piso = PlayerPrefs.GetInt("piso", 1);
        diamantes = PlayerPrefs.GetInt("diamantes", 0);
        PrepararPiso();
    }

    public void EnemigoDerrotado()
    {
        diamantes += piso % 5 == 0 ? 300 : 60;
        piso++;
        PlayerPrefs.SetInt("piso", piso);
        PlayerPrefs.SetInt("diamantes", diamantes);
        PlayerPrefs.Save();
        jugador.Curar();
        PrepararPiso();
    }

    void PrepararPiso()
    {
        bool jefe = piso % 5 == 0;
        int vida = 500 + (piso - 1) * 150;
        int dano = 100 + (piso - 1) * 20;

        enemigo.transform.localScale = Vector3.one * (jefe ? 2f : 1f);
        enemigo.distanciaMinima = jefe ? 2f : 1.5f;
        enemigo.Preparar(jefe ? vida * 3 : vida, jefe ? dano * 3 / 2 : dano);

        texto.text = $"Piso {piso}{(jefe ? " ¡JEFE!" : "")} | Diamantes {diamantes}";
    }

    public bool Gastar(int coste)
    {
        if (diamantes < coste) return false;
        diamantes -= coste;
        PlayerPrefs.SetInt("diamantes", diamantes);
        texto.text = $"Piso {piso} | Diamantes {diamantes}";
        return true;
    }
}