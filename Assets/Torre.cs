using UnityEngine;
using TMPro;

public class Torre : MonoBehaviour
{
    public Enemigo enemigo;
    public VidaJugador jugador;
    public TMP_Text texto;
    int piso, diamantes, victorias;
    bool farmeo;

    int Vip => Mathf.Min(victorias / 20, 10);
    int PisoActual => farmeo ? Mathf.Max(1, piso - 1) : piso;
    bool EsJefe => PisoActual % 5 == 0;

    void Start()
    {
        piso = PlayerPrefs.GetInt("piso", 1);
        diamantes = PlayerPrefs.GetInt("diamantes", 0);
        victorias = PlayerPrefs.GetInt("victorias", 0);
        RecompensaDiaria();
        PrepararPiso();
    }

    public void EnemigoDerrotado()
    {
        int premio = farmeo ? 30 : EsJefe ? 300 : 60;
        diamantes += premio + premio * Vip / 10;
        victorias++;
        if (!farmeo) piso++;
        Guardar();
        jugador.Curar();
        PrepararPiso();
    }

    public void AlternarFarmeo()
    {
        farmeo = !farmeo;
        jugador.Curar();
        PrepararPiso();
    }

    public bool Gastar(int coste)
    {
        if (diamantes < coste) return false;
        diamantes -= coste;
        Guardar();
        ActualizarTexto();
        return true;
    }

    void PrepararPiso()
    {
        int vida = 500 + (PisoActual - 1) * 150;
        int dano = 100 + (PisoActual - 1) * 20;

        enemigo.transform.localScale = Vector3.one * (EsJefe ? 2f : 1f);
        enemigo.distanciaMinima = EsJefe ? 2f : 1.5f;
        enemigo.Preparar(EsJefe ? vida * 3 : vida, EsJefe ? dano * 3 / 2 : dano);
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        string modo = farmeo ? " (farmeo)" : EsJefe ? " ¡JEFE!" : "";
        texto.text = $"Piso {PisoActual}{modo} | Diamantes {diamantes} | VIP {Vip}";
    }

    void Guardar()
    {
        PlayerPrefs.SetInt("piso", piso);
        PlayerPrefs.SetInt("diamantes", diamantes);
        PlayerPrefs.SetInt("victorias", victorias);
        PlayerPrefs.Save();
    }
    void RecompensaDiaria()
    {
        string hoy = System.DateTime.Now.ToString("yyyy-MM-dd");
        if (PlayerPrefs.GetString("ultimaDiaria", "") == hoy) return;

        PlayerPrefs.SetString("ultimaDiaria", hoy);
        diamantes += 500;
        Guardar();
    }
}