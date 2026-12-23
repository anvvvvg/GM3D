using UnityEngine;
using TMPro;

public class NumeroDano : MonoBehaviour
{
    public static void Crear(Vector3 posicion, int cantidad)
    {
        var obj = new GameObject("Dano");
        obj.transform.position = posicion + Vector3.up * 1.5f
            + Random.insideUnitSphere * 0.4f;
        obj.transform.rotation = Camera.main.transform.rotation;

        var t = obj.AddComponent<TextMeshPro>();
        t.text = cantidad.ToString();
        t.fontSize = 8;
        t.color = Color.yellow;
        t.alignment = TextAlignmentOptions.Center;

        obj.AddComponent<NumeroDano>();
        Destroy(obj, 0.7f);
    }

    void Update() => transform.position += Vector3.up * 2f * Time.deltaTime;
}