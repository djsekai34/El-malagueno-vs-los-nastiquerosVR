using UnityEngine;
using TMPro; // Necesario para TextMeshProUGUI

public class HUD : MonoBehaviour
{
    // La clase correcta es TextMeshProUGUI (con la 'h' y 'Mesh' completo)
    public TextMeshProUGUI textoPuntos;

    void Update()
    {
        // Verificamos que tanto la instancia del Manager como el componente de texto existan
        if (GameManager.instancia != null && textoPuntos != null)
        {
            textoPuntos.text = "Puntuacion: " + GameManager.instancia.puntuacion.ToString("000");
        }
    }
}