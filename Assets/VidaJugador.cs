using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 1000;
    public Slider barra;
    int vida;

    void Start()
    {
        vida = vidaMaxima;
        barra.maxValue = vidaMaxima;
        barra.value = vida;
    }

    public void RecibirDano(int dano)
    {
        vida -= dano;
        barra.value = vida;

        if (vida <= 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Curar()
    {
        vida = vidaMaxima;
        barra.value = vida;
    }
}