using UnityEngine;
using TMPro;
using UnityEngine.UI; // Necesario para controlar componentes de imagen UI tradicionales
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("UI del Juego")]
    public TMP_Text textoEnemigos;    // Muestra "ENEMIGOS: X"
    public TMP_Text textoVictoria;    // Muestra "¡VICTORIA!" (Desactivado al inicio)
    public GameObject panelGameOver;  // Panel que contiene el texto de Game Over y el botón (Desactivado al inicio)
    public GameObject panelVictoria;  // NUEVO: Panel de Victoria con el botón de Volver a jugar
    public Image imagenFlashDano;     // Imagen roja en pantalla completa para el destello

    private int totalEnemigos;

    void Awake()
    {
        // Configurar Singleton
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // IMPORTANTE: Asegurar que el tiempo vuelva a correr al reiniciar el nivel
        Time.timeScale = 1f;

        // Contar cuántos enemigos hay en la escena al iniciar
        ContarEnemigosIniciales();

        // Ocultar la UI de victoria, Game Over y Flash al empezar
        if (textoVictoria != null)
        {
            textoVictoria.gameObject.SetActive(false);
        }
        
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }

        if (imagenFlashDano != null)
        {
            imagenFlashDano.gameObject.SetActive(false);
        }
    }

    void ContarEnemigosIniciales()
    {
        totalEnemigos = 0;
        Vida[] todosLosObjetosConVida = FindObjectsOfType<Vida>();
        
        foreach (Vida v in todosLosObjetosConVida)
        {
            if (!v.esJugador)
            {
                totalEnemigos++;
            }
        }

        ActualizarUIEnemigos();
    }

    public void RestarEnemigo()
    {
        totalEnemigos--;
        if (totalEnemigos < 0) totalEnemigos = 0;

        ActualizarUIEnemigos();

        // Disparar la victoria automáticamente al llegar a 0 enemigos
        if (TodosLosEnemigosMuertos())
        {
            GanarJuego();
        }
    }

    public bool TodosLosEnemigosMuertos()
    {
        return totalEnemigos <= 0;
    }

    void ActualizarUIEnemigos()
    {
        if (textoEnemigos != null)
        {
            textoEnemigos.text = "ENEMIGOS: " + totalEnemigos;
        }
    }

    public void GanarJuego()
    {
        if (textoVictoria != null)
        {
            textoVictoria.gameObject.SetActive(true);
            textoVictoria.text = "¡VICTORIA!\nTodos los enemigos eliminados";
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

        Debug.Log("¡Ganaste! Todos los enemigos eliminados.");
        
        // Pausar el juego para celebrar
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void GameOver()
    {
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
        }
        
        // Pausar el juego al morir
        Time.timeScale = 0f;
        
        // Liberar y mostrar el cursor para poder hacer clic en "Reintentar"
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reintentar()
    {
        // Recargar la escena actual
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void DestelloDano()
    {
        if (imagenFlashDano != null)
        {
            StopAllCoroutines();
            StartCoroutine(EfectoDestello());
        }
    }

    private IEnumerator EfectoDestello()
    {
        imagenFlashDano.gameObject.SetActive(true);
        
        float duracion = 0.15f; // Duración rápida del parpadeo
        float transcurrido = 0f;
        
        // Empezar con color rojo con 40% de opacidad
        Color colorInicial = new Color(1f, 0f, 0f, 0.4f);
        imagenFlashDano.color = colorInicial;

        while (transcurrido < duracion)
        {
            transcurrido += Time.deltaTime;
            float alpha = Mathf.Lerp(0.4f, 0f, transcurrido / duracion);
            imagenFlashDano.color = new Color(1f, 0f, 0f, alpha);
            yield return null;
        }

        imagenFlashDano.gameObject.SetActive(false);
    }
}
