
using UnityEngine;

public class AnimacionCampana : MonoBehaviour
{
    public float velocidad = 2f;
    public float intensidad = 0.08f;

    private Vector3 escalaInicial;

    void Start()
    {
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        float pulso = Mathf.Sin(Time.time * velocidad) * intensidad;

        transform.localScale = new Vector3(
            escalaInicial.x * (1f + pulso),
            escalaInicial.y * (1f - pulso),
            escalaInicial.z * (1f + pulso)
        );
    }
}
