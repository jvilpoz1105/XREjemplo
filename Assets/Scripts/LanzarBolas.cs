using System.Collections;
using UnityEngine;
using static OVRInput;
using Oculus.Haptics;




public class LanzarBolas : MonoBehaviour
{
    [SerializeField] private GameObject balaPrefab;
    [SerializeField] private float umbralLanzamiento = 1.5f;
    [SerializeField] private float fuerza = 2f;
    [SerializeField] private float latencia = 0.5f;
    private float ultimoLanzamiento;

    public HapticClip clip1;
    private HapticClipPlayer player;
    public AudioSource audio;

    void Awake()
    {

        player = new HapticClipPlayer(clip1);
    }

    public void PlayHapticClip1()
    {
        player.Play(Oculus.Haptics.Controller.Right);
        audio.Play();
    }

    public void StopHaptics()
    {
        player.Stop();
    }

    void Update()
    {

        if (Time.time < (ultimoLanzamiento + latencia))
        {
            Debug.Log(ultimoLanzamiento + latencia);
            return;
        }
        else
        {
            Vector3 velocidadControlador = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch);

            Quaternion rotacionControlador = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);


            // magnitude devuelve la longitud del vector que es la ra�z cuadrada de (x*x+y*y+z*z).

            float velocidad = velocidadControlador.magnitude;

            //Primero, normalizamos el vector velocidad con normalized  convertirlo en un vector unitario, es decir, un vector que apunta en la misma direcci�n pero con una magnitud de 1  y despu�s usamos el m�todo Dot para realizar el producto escalar de los dos vectores.

            // Para vectores normalizados, Dot devuelve 1 si apuntan exactamente en la misma direcci�n, -1 si apuntan en direcciones completamente opuestas.


            bool esLanzando = Vector3.Dot(velocidadControlador.normalized, rotacionControlador * Vector3.forward) > 0;

            if (velocidad > umbralLanzamiento && esLanzando)
            {
                Vector3 posicionControlador = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);

                LanzarBala(posicionControlador, rotacionControlador, velocidadControlador);

                ultimoLanzamiento = Time.time;


            }
        }
    }
    private void LanzarBala(Vector3 posicionControlador, Quaternion rotacionControlador, Vector3 velocidadControlador)
    {
        GameObject bala = Instantiate(balaPrefab, posicionControlador, rotacionControlador);

        Rigidbody rb = bala.GetComponent<Rigidbody>();

        rb.AddForce(rotacionControlador * Vector3.forward * velocidadControlador.magnitude * fuerza, ForceMode.VelocityChange);

        PlayHapticClip1();

    }

}

