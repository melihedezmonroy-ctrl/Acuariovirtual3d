
using UnityEngine;

public class MovimientoTortuga : MonoBehaviour
{
    public float velocidad = 0.3f;
    public float distancia = 1f;
    public float balanceo = 0.1f;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private float desplazamiento = 0f;
    private int direccion = 1;

    void Start()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    void Update()
    {
        // Movimiento horizontal
        desplazamiento += velocidad * direccion * Time.deltaTime;

        // Cambiar de direccion al llegar al limite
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

        // Movimiento suave hacia arriba y abajo
        float altura = Mathf.Sin(Time.time * 2f) * balanceo;

        transform.localPosition = posicionInicial +
            new Vector3(desplazamiento, altura, 0f);

        // Girar la tortuga al cambiar de direccion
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
