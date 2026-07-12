using UnityEngine;

public class Botiquin : MonoBehaviour
{
    public int cantidadCura = 50; // Cuánta vida recupera
    public AudioClip sonidoRecoger; // Sonido al agarrarlo

    private void OnTriggerEnter(Collider other)
    {
        // Verificar si quien entró al trigger tiene la etiqueta "Player" (el jugador)
        if (other.CompareTag("Player"))
        {
            Vida vidaJugador = other.GetComponent<Vida>();
            
            // Si tiene el script de Vida, lo curamos
            if (vidaJugador != null)
            {
                vidaJugador.Curar(cantidadCura);
                
                // Reproducir el sonido en la posición del botiquín (así suena aunque el objeto se destruya)
                if (sonidoRecoger != null)
                {
                    AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position);
                }
                
                // Destruir el botiquín de la escena
                Destroy(gameObject);
            }
        }
    }
}
