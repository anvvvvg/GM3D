using UnityEngine;
using UnityEngine.InputSystem;

public class Ataque : MonoBehaviour
{
    public int dano = 100;
    public float alcance = 2.5f;
    public float enfriamiento = 0.5f;
    float siguiente;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            Atacar();
    }

    public void Atacar()
    {
        if (Time.time < siguiente) return;
        siguiente = Time.time + enfriamiento;
        GetComponentInChildren<Animator>().SetTrigger("atacar");

        foreach (var c in Physics.OverlapSphere(transform.position, alcance))
            if (c.TryGetComponent(out Enemigo e))
                e.RecibirDano(dano);
    }
}
