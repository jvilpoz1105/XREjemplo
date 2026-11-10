using UnityEngine;
using static OVRInput;

public class MoveCuve : MonoBehaviour
{

    private Renderer cubeRenderer;

    [SerializeField] private float speed = 1.04f;
    [SerializeField] private Controller controller;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
    }
    void Update()
    {
        Vector2 axis = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, controller);
        transform.Translate(new Vector3(axis.x, 0, axis.y) * speed * Time.deltaTime);
        if (OVRInput.Get(OVRInput.Button.One)) transform.Translate(Vector3.up * speed * Time.deltaTime);
        if (OVRInput.Get(OVRInput.Button.Two)) transform.Translate(Vector3.down * speed *
        Time.deltaTime);
        /**

        if (OVRInput.Get(OVRInput.Touch.One, controller))
        {
            cubeRenderer.material.color = Color.green; // Verde = ¡Contacto directo!
        }
        else if (OVRInput.Get(OVRInput.NearTouch.Any, controller))
        {
            cubeRenderer.material.color = Color.yellow; // Amarillo = ¡Mano cerca en el aire!
        }
        else
        {
            cubeRenderer.material.color = Color.white; // Blanco = Reposo / Sin detectar nada
        } **/

        float triggerPress = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        cubeRenderer.material.color = Color.Lerp(Color.red, Color.green, triggerPress);
        Debug.Log(triggerPress);
    }
}
