
using UnityEngine;

public class MovimientoCola : MonoBehaviour
{
    public float velocidad = 6f;
    public float angulo = 25f;

    private Quaternion rotacionInicial;

    void Start()
    {
        rotacionInicial = transform.localRotation;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad)
                           * angulo;

        transform.localRotation = rotacionInicial *
                    Quaternion.Euler(0, movimiento, 0);
    }
}

