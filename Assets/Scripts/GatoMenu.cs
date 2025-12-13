using UnityEngine;

public class GatoMenu : MonoBehaviour
{
    public float velocidad = 3f;
    public float puntoReinicio = 10f; // Donde desaparece (derecha)
    public float puntoInicio = -10f;  // Donde reaparece (izquierda)

    void Update()
    {
        // Mover al gato hacia la derecha constantemente
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        // Si el gato se sale de la pantalla por la derecha...
        if (transform.position.x > puntoReinicio)
        {
            // ...lo teletransportamos a la izquierda para que vuelva a cruzar
            Vector3 nuevaPos = transform.position;
            nuevaPos.x = puntoInicio;
            transform.position = nuevaPos;
        }
    }
}