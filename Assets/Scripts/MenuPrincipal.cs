
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void IniciarRecorrido()
    {
        SceneManager.LoadScene("SalaAcuario");
    }

    public void SalirJuego()
    {
        Debug.Log("Saliendo del acuario...");
        Application.Quit();
    }
}
