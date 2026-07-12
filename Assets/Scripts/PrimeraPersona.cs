using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Atributos
    public float velociadad = 5f;
    public float velocidadDisparando = 2f; // <-- NUEVO: Velocidad al dispararle al enemigo especifico
    public float sensibilidad = 2f;
    public float gravedad = -9.81f;
    public float fuerzaSalto = 1.5f; // Nueva variable para controlar qué tan alto salta
    public Transform camara;

    private CharacterController cc;
    private float pitch = 0f;
    private Vector3 velocidadY;  
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Inicializar el CharacterController del mouse
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Movimiento del mouse
        float mouseX = Input.GetAxis("Mouse X") * sensibilidad;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;
        transform.Rotate(0, mouseX, 0); // girar el personaje en el eje X
        pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f); // Mirar hacia arriba y hacia abajo
        camara.localEulerAngles = new Vector3(pitch, 0f, 0f); // Aplicar la rotación de la cámara

        // Caminar (TECLAS: WASD o flechas)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 movimiento = (transform.right * h + transform.forward * v).normalized * velociadad; 

        // Gravedad y Salto
        if (cc.isGrounded) 
        {
            if (velocidadY.y < 0) 
            {
                velocidadY.y = -2f; // Mantener al personaje en el suelo firmemente
            }

            // Detectar salto con la barra espaciadora
            if (Input.GetButtonDown("Jump"))
            {
                // Fórmula física para calcular el impulso del salto
                velocidadY.y = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
            }
        }

        velocidadY.y += gravedad * Time.deltaTime; // Aplicar gravedad constantemente
        cc.Move((movimiento + velocidadY) * Time.deltaTime); // Mover al personaje
    }
    // ---------------------------------------------
    // NUEVO: Método para ralentizar al jugador temporalmente
    public void RalentizarMovimiento(float nuevaVelocidad, float duracion)
    {
        StopAllCoroutines();
        StartCoroutine(RutinaRalentizarMovimiento(nuevaVelocidad, duracion));
    }

    private System.Collections.IEnumerator RutinaRalentizarMovimiento(float nuevaVelocidad, float duracion)
    {
        float velocidadOriginal = 5f; // Velocidad normal
        velociadad = nuevaVelocidad;
        yield return new WaitForSeconds(duracion);
        velociadad = velocidadOriginal;
    }
}
