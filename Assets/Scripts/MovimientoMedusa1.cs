
using UnityEngine;

public class MovimientoMedusa : MonoBehaviour
{
    public float velocidad = 0.3f;
    public float altura = 0.4f;
    public float balanceo = 0.15f;
    public float velocidadGiro = 10f;

    private Vector3 posicionInicial;
    private float tiempo;

    void Start()
    {
        posicionInicial = transform.localPosition;
        tiempo = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        tiempo += Time.deltaTime * velocidad;

        float movimientoVertical = Mathf.Sin(tiempo) * altura;
        float movimientoHorizontal = Mathf.Sin(tiempo * 0.7f) * balanceo;

        transform.localPosition = posicionInicial +
            new Vector3(movimientoHorizontal, movimientoVertical, 0f);

        transform.Rotate(
            0f,
            velocidadGiro * Time.deltaTime,
            0f,
            Space.Self
        );
    }
}
