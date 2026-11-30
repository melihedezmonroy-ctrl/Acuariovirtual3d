
using UnityEngine;

public class MovimientoAletas : MonoBehaviour
{
    public float velocidad = 3f;
    public float angulo = 25f;
    public bool movimientoContrario = false;

    private Quaternion rotacionInicial;

    void Start()
    {
        rotacionInicial = transform.localRotation;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad) * angulo;

        if (movimientoContrario)
        {
            movimiento = -movimiento;
        }

        transform.localRotation = rotacionInicial *
            Quaternion.Euler(movimiento, 0f, 0f);
    }
}
