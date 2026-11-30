
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 4f;
    public float sensibilidadMouse = 2f;
    public float gravedad = -9.81f;

    public Transform camara;

    private CharacterController controlador;
    private float rotacionVertical = 0f;
    private float velocidadVertical = 0f;

    void Start()
    {
        controlador = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Regresar al menu principal con la tecla M
        if (Input.GetKeyDown(KeyCode.M))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("MenuPrincipal");
            return;
        }

        // Movimiento con W, A, S y D
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movimiento =
            transform.right * horizontal +
            transform.forward * vertical;

        movimiento = Vector3.ClampMagnitude(movimiento, 1f);

        // Gravedad
        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 desplazamiento =
            movimiento * velocidad +
            Vector3.up * velocidadVertical;

        controlador.Move(desplazamiento * Time.deltaTime);

        // Mirar a los lados con el mouse
        float mouseX = Input.GetAxis("Mouse X")
            * sensibilidadMouse;

        transform.Rotate(Vector3.up * mouseX);

        // Mirar arriba y abajo con el mouse
        float mouseY = Input.GetAxis("Mouse Y")
            * sensibilidadMouse;

        rotacionVertical -= mouseY;

        rotacionVertical =
            Mathf.Clamp(rotacionVertical, -80f, 80f);

        if (camara != null)
        {
            camara.localRotation =
                Quaternion.Euler(rotacionVertical, 0f, 0f);
        }

        // Presionar ESC para liberar el mouse
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Hacer clic para volver a controlar la camara
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
