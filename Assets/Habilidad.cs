using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Habilidad : MonoBehaviour
{
    public Ataque ataque;
    public Button boton;
    public TMP_Text texto;
    Personaje actual;
    float lista;

    public void Equipar(Personaje p) => actual = p;

    void Update()
    {
        float resta = lista - Time.time;
        boton.interactable = actual != null && resta <= 0;
        texto.text = actual == null ? "Sin héroe"
            : resta > 0 ? Mathf.CeilToInt(resta).ToString()
            : actual.habilidad;
    }

    public void Usar()
    {
        if (actual == null || Time.time < lista) return;
        lista = Time.time + actual.recarga;

        int dano = Mathf.RoundToInt(ataque.dano * actual.multiplicador);
        foreach (var c in Physics.OverlapSphere(ataque.transform.position, actual.radio))
            if (c.TryGetComponent(out Enemigo e))
                e.RecibirDano(dano);
    }
}