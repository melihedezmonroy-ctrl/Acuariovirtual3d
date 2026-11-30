
using UnityEngine;

public class BrilloNuezMar : MonoBehaviour
{
    public float velocidad = 3f;
    public float intensidad = 2f;

    private Renderer renderizador;
    private Material material;
    private Color colorInicial;

    void Start()
    {
        renderizador = GetComponent<Renderer>();

        material = renderizador.material;

        material.EnableKeyword("_EMISSION");

        colorInicial = material.GetColor("_EmissionColor");
    }

    void Update()
    {
        float brillo = 1f +
            (Mathf.Sin(Time.time * velocidad) + 1f)
            * 0.5f * intensidad;

        material.SetColor(
            "_EmissionColor",
            colorInicial * brillo
        );
    }
}
