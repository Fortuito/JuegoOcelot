using UnityEngine;

public class GatoMenu : MonoBehaviour
{
    public float velocidad = 3f;
    public float puntoReinicio = 10f;
    public float puntoInicio = -10f;

    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        if (transform.position.x > puntoReinicio)
        {
            Vector3 nuevaPos = transform.position;
            nuevaPos.x = puntoInicio;
            transform.position = nuevaPos;
        }
    }
}