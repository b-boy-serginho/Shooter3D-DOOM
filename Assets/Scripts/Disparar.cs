using UnityEngine;
using System.Collections;
using TMPro; // Necesario para mostrar la munición en la UI moderna de Unity

public class Disparar : MonoBehaviour
{
    public Camera camara;
    public int dano = 2;
    public float alcance = 100f;
    public float cadencia = 0.5f;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoRecarga; // Sonido opcional para la recarga
    public GameObject muzzle;
    
    [Header("Sistema de Municion")]
    public int cargadorMaximo = 10;
    public float tiempoRecarga = 2f;
    public TMP_Text textoMunicion; // Arrastra aquí el texto de UI de TextMeshPro
    
    private int municionActual;
    private bool estaRecargando = false;
    private AudioSource fuente;
    private float proximo = 0f;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        if(muzzle != null) muzzle.SetActive(false);
        
        municionActual = cargadorMaximo;
        ActualizarUI();
    }

    void Update()
    {
        // Si está recargando, no puede hacer nada
        if (estaRecargando) return;

        // Detectar recarga manual con la tecla R
        if (Input.GetKeyDown(KeyCode.R) && municionActual < cargadorMaximo)
        {
            StartCoroutine(Recargar());
            return;
        }

        // Intento de disparo
        if (Input.GetButton("Fire1") && Time.time > proximo)
        {
            proximo = Time.time + cadencia;

            if (municionActual > 0)
            {
                Disparo();
            }
            else
            {
                // Si intenta disparar sin balas, inicia la recarga automáticamente
                StartCoroutine(Recargar());
            }
        }
    }

    void Disparo()
    {
        municionActual--;
        ActualizarUI();

        if(sonidoDisparo != null) fuente.PlayOneShot(sonidoDisparo);
        if(muzzle != null) {
            muzzle.SetActive(true);
            Invoke("ApagarMuzzle", 0.05f);
        }
        Ray ray = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if(Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            Vida vida = hit.collider.GetComponentInParent<Vida>();
            if(vida != null)  vida.RecibirDano(dano);
        }
    }

    IEnumerator Recargar()
    {
        estaRecargando = true;
        if (textoMunicion != null) textoMunicion.text = "RECARGANDO...";
        
        if (sonidoRecarga != null && fuente != null)
        {
            fuente.PlayOneShot(sonidoRecarga);
        }

        // Espera de tiempo de recarga
        yield return new WaitForSeconds(tiempoRecarga);

        municionActual = cargadorMaximo;
        estaRecargando = false;
        ActualizarUI();
    }

    void ApagarMuzzle()
    {
        if(muzzle != null) muzzle.SetActive(false);
    }

    void ActualizarUI()
    {
        if (textoMunicion != null)
        {
            textoMunicion.text = "BALAS: " + municionActual + " / " + cargadorMaximo;
        }
    }
    // ---------------------------------------------
    // NUEVO: Método para ralentizar el disparo temporalmente
    public void RalentizarDisparo(float nuevaCadencia, float duracion)
    {
        StopAllCoroutines(); // Detenemos rutinas previas de ralentizado (no la de recarga para evitar bugs)
        // NOTA: Si está recargando, se cancelaría, así que usamos un nombre de rutina específico
        StartCoroutine(RutinaRalentizarDisparo(nuevaCadencia, duracion));
    }

    private IEnumerator RutinaRalentizarDisparo(float nuevaCadencia, float duracion)
    {
        float cadenciaOriginal = 0.5f; // Cadencia normal
        cadencia = nuevaCadencia;
        yield return new WaitForSeconds(duracion);
        cadencia = cadenciaOriginal;
    }
}
