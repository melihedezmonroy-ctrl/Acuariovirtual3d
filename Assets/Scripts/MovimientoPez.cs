
using UnityEngine;

public class MovimientoPez : MonoBehaviour
{
    public float velocidad = 0.5f;
    public float distancia = 1.5f;

    private Vector3 posicionInicial;
    private float desplazamiento = 0f;
    private int direccion = 1;
    private Quaternion rotacionInicial;

    void Start()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    void Update()
    {
        float paso = velocidad * Time.deltaTime;

        desplazamiento += paso * direccion;

        if (desplazamiento >= distancia)
        {
            desplazamiento = distancia;
            direccion = -1;
        }
        else if (desplazamiento <= -distancia)
        {
            desplazamiento = -distancia;
            direccion = 1;
        }

        transform.localPosition = posicionInicial +
            new Vector3(desplazamiento, 0f, 0f);

        if (direccion == 1)
        {
            transform.localRotation = rotacionInicial;
        }
        else
        {
            transform.localRotation = rotacionInicial *
                Quaternion.Euler(0f, 180f, 0f);
        }
    }
}
