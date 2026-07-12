using UnityEngine;
using UnityEngine.AI;

public class EnemigoIA : MonoBehaviour
{
    public Transform jugador;
    public float distanciaAtaque = 10f;
    public float cadenciaAtaque = 1.5f;
    public int dano = 1;
    
    private NavMeshAgent agente;
    private float proximoAtaque = 0f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        
        // Si no se asignó el jugador en el inspector, buscarlo por el nombre o tag
        if (jugador == null)
        {
            GameObject objJugador = GameObject.Find("GameObjectJugador"); // Ajusta el nombre según tu jerarquía
            if (objJugador != null)
            {
                jugador = objJugador.transform;
            }
        }
    }

    void Update()
    {
        if (jugador == null) return;

        // 1. Calcular distancia hacia el jugador
        float distancia = Vector3.Distance(transform.position, jugador.position);

        // 2. Comportamiento según la distancia
        if (distancia <= distanciaAtaque)
        {
            // Detenerse y atacar
            agente.isStopped = true;
            
            // Mirar al jugador
            transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));

            Atacar();
        }
        else
        {
            // Perseguir al jugador
            agente.isStopped = false;
            agente.SetDestination(jugador.position);
        }
    }

    void Atacar()
    {
        if (Time.time > proximoAtaque)
        {
            proximoAtaque = Time.time + cadenciaAtaque;
            
            // Aquí haces daño al jugador
            Vida vidaJugador = jugador.GetComponent<Vida>();
            if (vidaJugador != null)
            {
                vidaJugador.RecibirDano(dano);
                Debug.Log("El enemigo atacó al jugador!");
            }
            // ---------------------------------------------
            // NUEVO: Verificamos si este enemigo es "CapsuleEnemigo (1)"
            if (gameObject.name == "CapsuleEnemigo (1)")
            {
                // Ralentizar movimiento
                NewMonoBehaviourScript scriptMovimiento = jugador.GetComponent<NewMonoBehaviourScript>();
                if (scriptMovimiento != null)
                {
                    scriptMovimiento.RalentizarMovimiento(2f, 2f); // Velocidad 2f durante 2 segundos
                }

                // Ralentizar disparo
                // NOTA: Como la cámara suele tener el script de disparo, lo buscamos en los hijos
                Disparar scriptDisparo = jugador.GetComponentInChildren<Disparar>();
                if (scriptDisparo != null)
                {
                    scriptDisparo.RalentizarDisparo(1.5f, 2f); // Cadencia 1.5f (más lento) durante 2 segundos
                }
            }
        }
    }
}
