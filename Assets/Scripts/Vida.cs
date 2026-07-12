using UnityEngine;
using TMPro; // Necesario para mostrar la vida en la UI moderna de Unity

public class Vida : MonoBehaviour
{
    public int vidaMaxima = 3;
    public bool esJugador = false;
    
    [Header("UI (Solo para Jugador)")]
    public TMP_Text textoVida; // Arrastra aquí el texto de UI de la vida

    [Header("Efectos al Morir (Solo para Enemigos)")]
    public GameObject efectoMuertePrefab; // Prefab de partículas que explotará al morir
    public AudioClip sonidoMuerte;         // Sonido que se reproducirá al morir

    private int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarUI();
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;
        ActualizarUI();
        
        // Parpadear la pantalla en rojo si el jugador recibe daño
        if (esJugador && GameManager.Instancia != null)
        {
            GameManager.Instancia.DestelloDano();
        }
        
        if(vidaActual <= 0) Morir();
    }

    public void Curar(int cantidad)
    {
        // Solo curar si la vida actual es menor a la máxima
        if (vidaActual < vidaMaxima)
        {
            vidaActual += cantidad;
            if (vidaActual > vidaMaxima)
            {
                vidaActual = vidaMaxima; // Limitar al tope máximo
            }
            ActualizarUI();
        }
    }

    void Morir()
    {
        if(esJugador)
        {
            // Activar la pantalla de Game Over a través del GameManager
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.GameOver();
            }
            else
            {
                // Fallback por seguridad si no existe GameManager
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
        }
        else
        {
            // Efectos de muerte para el enemigo
            if (efectoMuertePrefab != null)
            {
                Instantiate(efectoMuertePrefab, transform.position, transform.rotation);
            }

            if (sonidoMuerte != null)
            {
                // Reproduce el sonido en la posición del enemigo aunque este sea destruido
                AudioSource.PlayClipAtPoint(sonidoMuerte, transform.position);
            }

            // Notificar al GameManager que un enemigo fue derrotado
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.RestarEnemigo();
            }

            // Destruir el enemigo
            Destroy(gameObject);
        }
    }

    public int VidaActual()
    {
        return vidaActual;
    }

    void ActualizarUI()
    {
        if (esJugador && textoVida != null)
        {
            textoVida.text = "VIDA: " + vidaActual + " / " + vidaMaxima;
        }
        else if (!esJugador && textoVida != null)
        {
            textoVida.text = vidaActual + " HP";
        }
    }
}
