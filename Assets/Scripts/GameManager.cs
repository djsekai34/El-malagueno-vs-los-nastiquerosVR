using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Estado del Juego")]
    public int puntuacion = 0;

    void Awake()
    {
        // Configuramos el Singleton
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Sumamos los puntos
    public void SumarPuntos(int cantidad)
    {
        puntuacion += cantidad;

    }
}
