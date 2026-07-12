using UnityEngine;
using TMPro;
using System.Collections;

public class MetaJuego : MonoBehaviour
{
    [Header("UI de Advertencia")]
    public TMP_Text textoMensaje; // Texto para advertir que faltan enemigos (ej: "¡Meta bloqueada!")

    private void Start()
    {
        if (textoMensaje != null)
        {
            textoMensaje.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verificar si el objeto que toca la meta es el Jugador (comprobando su script Vida)
        Vida vida = other.GetComponent<Vida>();
        if (vida != null && vida.esJugador)
        {
            if (GameManager.Instancia != null)
            {
                // CONDICIÓN DOBLE: ¿Todos los enemigos están muertos?
                if (GameManager.Instancia.TodosLosEnemigosMuertos())
                {
                    GameManager.Instancia.GanarJuego();
                }
                else
                {
                    // Si aún quedan enemigos, bloquear la meta y avisar al jugador
                    if (textoMensaje != null)
                    {
                        StopAllCoroutines();
                        StartCoroutine(MostrarAdvertencia());
                    }
                    Debug.Log("¡Meta bloqueada! Aún quedan enemigos con vida.");
                }
            }
        }
    }

    IEnumerator MostrarAdvertencia()
    {
        textoMensaje.gameObject.SetActive(true);
        textoMensaje.text = "¡META BLOQUEADA!\nElimina a todos los enemigos primero.";
        yield return new WaitForSeconds(3f);
        textoMensaje.gameObject.SetActive(false);
    }
}
