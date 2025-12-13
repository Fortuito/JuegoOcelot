using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena
using Unity.VisualScripting; // Necesario para detener el movimiento visual

public class PlayerCollision : MonoBehaviour
{
    [Header("Configuración")]
    public float tiempoEsperaMuerte = 2f; // Tiempo que tarda la animación antes de cambiar escena
    public string nombreEscenaPerder = "LoseScene";

    private Animator animatorHijo; // Referencia al Animator del hijo
    private bool estaMuerto = false; // Para evitar morir dos veces seguidas

    void Start()
    {
        // Buscamos el Animator en el objeto HIJO automáticamente al empezar
        animatorHijo = GetComponentInChildren<Animator>();

        if (animatorHijo == null)
        {
            Debug.LogError("¡No encontré el Animator en los hijos! Revisa el objeto chaska.");
        }
    }

    // Esta función detecta colisiones físicas (cuerpos sólidos)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
        {
            Morir();
        }
    }

    // Opcional: Si tus enemigos son "Triggers" (fantasmas), usa esto también:
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
        {
            Morir();
        }
    }

    void Morir()
    {
        estaMuerto = true;
        Debug.Log("¡El jugador ha muerto!");

        // 1. Detener el movimiento del Visual Scripting
        // Esto desactiva el componente ScriptMachine para que no puedas moverte mientras mueres
        if (TryGetComponent<ScriptMachine>(out ScriptMachine visualScript))
        {
            visualScript.enabled = false;
        }

        // 2. Detener la física (para que no siga resbalando)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Frenar en seco
            rb.bodyType = RigidbodyType2D.Kinematic; // Dejar de ser afectado por fuerzas
        }

        // 3. Activar la animación
        // Asegúrate que en tu Animator tengas un Trigger llamado "isDead"
        if (animatorHijo != null)
        {
            animatorHijo.SetTrigger("isDead"); 
        }

        // 4. Iniciar la cuenta atrás para cambiar de escena
        StartCoroutine(CambiarEscenaRutina());
    }

    // Rutina de espera
    IEnumerator CambiarEscenaRutina()
    {
        // Espera los segundos que configuraste
        yield return new WaitForSeconds(tiempoEsperaMuerte);

        // Carga la escena
        SceneManager.LoadScene(nombreEscenaPerder);
    }
}
