using UnityEngine;
using UnityEngine.UI;

public class Enemigo : MonoBehaviour
{
    public int vidaMaxima = 500;
    public float velocidad = 2f;
    public float distanciaMinima = 1.5f;
    public Transform objetivo;
    public Slider barra;
    int vida;
    public int dano = 100;
    public float enfriamiento = 1.5f;
    float siguienteAtaque;
    public Torre torre;
    Vector3 inicio;
    Renderer dibujo;
    Color colorBase;

    void Awake()
    {
        inicio = transform.position;
        dibujo = GetComponent<Renderer>();
        colorBase = dibujo.material.color;
    }

    void Restaurar() => dibujo.material.color = colorBase;

    void Update()
    {
        Vector3 destino = objetivo.position;
        destino.y = transform.position.y;

        if (Vector3.Distance(transform.position, destino) > distanciaMinima)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, destino, velocidad * Time.deltaTime);
        }
        else if (Time.time >= siguienteAtaque)
        {
            siguienteAtaque = Time.time + enfriamiento;
            objetivo.GetComponent<VidaJugador>().RecibirDano(dano);
        }
    }

    public void Preparar(int nuevaVida, int nuevoDano)
    {
        vidaMaxima = vida = nuevaVida;
        dano = nuevoDano;
        barra.maxValue = vida;
        barra.value = vida;
        transform.position = inicio;
        siguienteAtaque = Time.time + enfriamiento;
    }

    public void RecibirDano(int cantidad)
    {
        NumeroDano.Crear(transform.position, cantidad);
        dibujo.material.color = Color.red;
        CancelInvoke(nameof(Restaurar));
        Invoke(nameof(Restaurar), 0.1f);

        vida -= cantidad;
        barra.value = vida;
        if (vida <= 0) torre.EnemigoDerrotado();
    }
}