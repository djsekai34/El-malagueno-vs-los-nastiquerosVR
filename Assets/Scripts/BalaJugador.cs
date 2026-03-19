using UnityEngine;

public class BalaJugador : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Si ha tocado al enemigo con tag nastiquero
        if (other.CompareTag("Nastiquero"))
        {
            // Avismos al game manager para que sume los puntos
            if (GameManager.instancia != null)
            {
                GameManager.instancia.SumarPuntos(50);
            }

            // Destruimos enemigo y bala
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        // Si la bala toca algo del mapa lo hacemos desparecer (ahorro de memoria)
        if (other.CompareTag("Untagged") || other.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            Destroy(gameObject);
        }
    }
}
