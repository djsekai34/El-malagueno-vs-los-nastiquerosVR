using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instancia;

    [Header("Configuración de Audio")]
    public AudioClip musicaCombate; // La que suena al empezar
    public AudioClip musicaVictoria; // La que suena cuando no quedan enemigos

    private AudioSource fuenteAudio;
    private bool musicaVictoriaSonando = false;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            fuenteAudio = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Al empezar el nivel, ponemos la música de combate
        ReproducirPista(musicaCombate);
    }

    void Update()
    {
        // Solo comprobamos si no hemos puesto ya la música de victoria
        if (!musicaVictoriaSonando)
        {
            // Buscamos si queda algún objeto con el tag Nastiquero
            GameObject enemigo = GameObject.FindWithTag("Nastiquero");

            if (enemigo == null)
            {
                ReproducirPista(musicaVictoria);
                musicaVictoriaSonando = true;
                Debug.Log("¡Zona limpia! Cambiando a música de victoria.");
            }
        }
    }

    void ReproducirPista(AudioClip clip)
    {
        if (clip != null && fuenteAudio.clip != clip)
        {
            fuenteAudio.clip = clip;
            fuenteAudio.loop = true;
            fuenteAudio.Play();
        }
    }

    // Método por si quieres reiniciar el estado desde otro script al spawnear más enemigos
    public void ReiniciarMusicaCombate()
    {
        musicaVictoriaSonando = false;
        ReproducirPista(musicaCombate);
    }
}