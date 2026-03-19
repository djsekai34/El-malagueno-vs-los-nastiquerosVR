using UnityEngine;
using UnityEngine.AI;

public class ControladorEnemigoVR : MonoBehaviour
{
    [Header("Configuración de Movimiento Fluido")]
    public float radioMaximo = 60f;
    public float radioMinimo = 15f;
    public float velocidadPatrulla = 3.5f;
    public float velocidadPersecucion = 6f;

    [Header("Detección del Jugador VR")]
    public Transform visorJugador;
    public float distanciaVision = 20f;
    public LayerMask capasObstaculos;

    [Header("Combate y Disparo")]
    public GameObject prefabBala;
    public Transform puntoDeDisparo;
    public float cadenciaFuego = 1.2f;
    public float fuerzaBala = 30f;

    private NavMeshAgent agente;
    private bool jugadorVisible;
    private float proximoDisparo;

    // Referencia para evitar el rebote con el cuerpo del jugador
    private Collider cuerpoJugador;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.speed = velocidadPatrulla;

        // Buscamos al jugaodr a traves de el center eye ancho del jugador
        if (visorJugador == null)
        {
            GameObject camara = GameObject.Find("CenterEyeAnchor");
            if (camara != null) visorJugador = camara.transform;
            else visorJugador = Camera.main.transform;
        }

        // Buscamos el colisionador del jugador para que las balas no reboten en él
        if (visorJugador != null)
        {
            cuerpoJugador = visorJugador.GetComponentInParent<Collider>();
        }

        IrAPuntoNuevo();
    }

    void Update()
    {
        // Usamos un sensor cada update para ver si estamos viendo al jugador o no
        jugadorVisible = PuedeVerAlJugador();

        // Depende de si nos ha detectado o no hara una cosa u otra
        if (jugadorVisible)
        {
            ComportamientoAtaque();
        }
        else
        {
            ComportamientoPatrullaContinua();
        }
    }

    void ComportamientoPatrullaContinua()
    {
        // Nos aseguramos de que el enemigo se mueva y le ajustamos su velocidad
        agente.isStopped = false;
        agente.speed = velocidadPatrulla;

        // Si el enemigo ha calculado la ruta y esta a menos de 1 mentro, cambia la ruta
        if (!agente.pathPending && agente.remainingDistance < 1.0f)
        {
            IrAPuntoNuevo();
        }
    }

    // Va al nuevo punto del mapa
    void IrAPuntoNuevo()
    {
        Vector3 puntoDestino = ObtenerPuntoAleatorioNavMesh();
        agente.SetDestination(puntoDestino);
    }

    Vector3 ObtenerPuntoAleatorioNavMesh()
    {
        Vector3 puntoFinal = transform.position; // Por defecto, si falla, se queda donde está.
        bool puntoEncontrado = false;
        int intentos = 0;

        // Lo inentamos 15 veces para no bloquear al jugador
        while (!puntoEncontrado && intentos < 15)
        {
            // Creamos un punto aleatorio dentro de una esfera invisible
            Vector3 direccionAleatoria = Random.insideUnitSphere * radioMaximo;

            // Añadimos un filtro de distancia corta, si esta demasiado cerca del radio minimo lo descarta para hacer mas fluido su movimiento
            if (direccionAleatoria.magnitude < radioMinimo)
            {
                intentos++;
                continue;
            }

            // Sumamos la direccion a la poscion del enemigo
            direccionAleatoria += transform.position;
            NavMeshHit hit;

            // Busca en toda la superficie del NavMesh
            if (NavMesh.SamplePosition(direccionAleatoria, out hit, radioMaximo, NavMesh.AllAreas))
            {
                // El objetivo de la ruta es alcanzable para el enemigo?
                NavMeshPath ruta = new NavMeshPath();
                if (agente.CalculatePath(hit.position, ruta) && ruta.status == NavMeshPathStatus.PathComplete)
                {
                    // Si la rota es completa sin huecos por medio, se acepta el punto
                    puntoFinal = hit.position;
                    puntoEncontrado = true;
                }
            }
            intentos++;
        }
        // Devolvemos el punto encontrado o la poscion actual
        return puntoFinal;
    }

    bool PuedeVerAlJugador()
    {
        // Calcualamos la distancia dele enmigo con la del jugador
        float distancia = Vector3.Distance(transform.position, visorJugador.position);

        // Si esta lejos de su rango de vision no se molesta en mirar
        if (distancia < distanciaVision)
        {
            // Calculamos el vector que apunta el enemigo hacia el jugador
            Vector3 direccionAlJugador = (visorJugador.position - transform.position).normalized;

            // Lanzamos un raycast para para ver si hay algo en el medio para cuando busque al jugador
            if (!Physics.Raycast(transform.position + Vector3.up * 1.6f, direccionAlJugador, distancia, capasObstaculos))
            {
                // Si el rayo nos toca sin cochar con ninguna pared es que nos ha visto
                return true;
            }
        }
        return false;
    }

    void ComportamientoAtaque()
    {
        // Detenemos al enemigo para que dispare
        agente.isStopped = true;

        // El enemigo se gira hacia nosotrosm ignorando la altura Y para evitar que haga cosas raras
        Vector3 posicionMirar = new Vector3(visorJugador.position.x, transform.position.y, visorJugador.position.z);
        // Rota su eje para estar cara a car con nosotros
        transform.LookAt(posicionMirar);

        // Creamos un temporizador para saber si puede disparar
        if (Time.time >= proximoDisparo)
        {
            // Disparamos y programamos cuando sera el siguiente disparo
            Disparar();
            proximoDisparo = Time.time + cadenciaFuego;
        }
    }

    // Instaciamos la bala la cual disparara
    void Disparar()
    {
        GameObject bala = Instantiate(prefabBala, puntoDeDisparo.position, puntoDeDisparo.rotation);
        bala.transform.LookAt(visorJugador.position);

        //  Evitar rebote con el jugador 
        if (cuerpoJugador != null)
        {
            Collider colBala = bala.GetComponent<Collider>();
            if (colBala != null) Physics.IgnoreCollision(colBala, cuerpoJugador);


            Rigidbody rb = bala.GetComponent<Rigidbody>();
            if (rb != null) rb.AddForce(bala.transform.forward * fuerzaBala, ForceMode.Impulse);
        }
    }
}