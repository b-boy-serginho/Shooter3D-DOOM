using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform camaraTransform;

    void Start()
    {
        // Buscar la cámara principal en la escena
        if (Camera.main != null)
        {
            camaraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (camaraTransform != null)
        {
            // Rotar el objeto para que mire siempre en dirección a la cámara (efecto cartelera / billboard)
            transform.LookAt(transform.position + camaraTransform.rotation * Vector3.forward,
                             camaraTransform.rotation * Vector3.up);
        }
    }
}
