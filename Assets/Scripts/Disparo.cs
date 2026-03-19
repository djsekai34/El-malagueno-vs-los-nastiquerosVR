using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class Disparo : MonoBehaviour
{
    public GameObject Bullet;
    public float shootForce;
    public Transform shootPoint;

    [Header("Configuración de Sonido")]
    public AudioClip clipDisparo;
    private AudioSource myAudioSource;

    [Header("Seguridad VR")]
    public Collider colisionadorJugador; 

    void Awake()
    {
        myAudioSource = GetComponent<AudioSource>();
        myAudioSource.playOnAwake = false;
        myAudioSource.spatialBlend = 1.0f;
    }

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
        {
            if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                EjecutarDisparo();
            }
        }
        CheckControllerStats();
    }

    void EjecutarDisparo()
    {
        // Instanciamos y disparamos la bala
        GameObject tempBullet = Instantiate(Bullet, shootPoint.position, shootPoint.rotation);

        // Mejora de seguridad si hemos asigando el collider del jugador la bala ignora su collider por si tenemos la pistola en el pecho pueda salir bien
        if (colisionadorJugador != null)
        {
            Collider colisionadorBala = tempBullet.GetComponent<Collider>();
            if (colisionadorBala != null)
            {
                Physics.IgnoreCollision(colisionadorBala, colisionadorJugador);
            }
        }

        tempBullet.GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);

        // Activamos la vibracion
        StartCoroutine(VibrateForSeconds(0.2f, 1f, 0.5f, OVRInput.Controller.RTouch));

        // Reproducimos el audio
        if (clipDisparo != null && myAudioSource != null)
        {
            myAudioSource.PlayOneShot(clipDisparo);
        }
    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }

    void CheckControllerStats()
    {
        Vector3 velocidadControlador = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch);
    }
}