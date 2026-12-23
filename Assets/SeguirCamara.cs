using UnityEngine;

public class SeguirCamara : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 distancia = new Vector3(0, 7, -7);

    void LateUpdate()
    {
        transform.position = objetivo.position + distancia;
        transform.LookAt(objetivo);
    }
}