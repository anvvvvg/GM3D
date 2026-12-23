using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuPersonajes : MonoBehaviour
{
    public Gacha gacha;
    public GameObject panel;
    public Button plantilla;

    public void Abrir()
    {
        panel.SetActive(true);
        Time.timeScale = 0;

        foreach (Transform hijo in panel.transform)
            if (hijo != plantilla.transform && hijo.name != "Cerrar")
                Destroy(hijo.gameObject);

        foreach (var p in gacha.personajes)
        {
            var b = Instantiate(plantilla, panel.transform);
            b.gameObject.SetActive(true);
            int copias = Gacha.Copias(p);
            b.interactable = copias > 0;
            b.GetComponentInChildren<TMP_Text>().text = copias > 0
                ? $"{p.nombre} | {copias} ★ | Poder {Gacha.Poder(p)}"
                : $"{p.nombre} (bloqueado)";
            b.onClick.AddListener(() => { gacha.Elegir(p); Cerrar(); });
        }
    }

    public void Cerrar()
    {
        panel.SetActive(false);
        Time.timeScale = 1;
    }
}