using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerCollision : MonoBehaviour
{
    [Header("Configuración")]
    public float tiempoEsperaMuerte = 2f;
    public string nombreEscenaPerder = "LoseScene";
    public float tiempoInvencible = 1.5f; // Tiempo que somos inmunes tras un golpe

    private Animator animatorHijo;
    private bool estaMuerto = false;
    private bool esInvencible = false; // Para no recibir daño repetido al instante
    private Life sistemaVidas; // Referencia al script de la UI

    void Start()
    {
        animatorHijo = GetComponentInChildren<Animator>();
        
        // Buscamos automáticamente el script Life en la escena (está en el Canvas)
        sistemaVidas = FindAnyObjectByType<Life>();

        if (sistemaVidas == null) Debug.LogError("¡No encontré el script Life en la escena!");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
        {
            RecibirGolpe();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
        {
            RecibirGolpe();
        }
    }

    void RecibirGolpe()
    {
        if (esInvencible) return;

        if (sistemaVidas != null)
        {
            sistemaVidas.TakeDamage(1);
            
            if (sistemaVidas.currentLife <= 0)
            {
                Morir();
            }
            else
            {
                if (animatorHijo != null) animatorHijo.SetTrigger("isHurt"); 

                StartCoroutine(InvencibilidadRutina());
                Debug.Log("¡Auch! Perdiste una vida.");
            }
        }
    }

    IEnumerator InvencibilidadRutina()
    {
        esInvencible = true;
        // Aquí podrías hacer que el sprite parpadee para indicar inmunidad
        yield return new WaitForSeconds(tiempoInvencible);
        esInvencible = false;
    }

    void Morir()
    {
        estaMuerto = true;
        Debug.Log("¡Game Over! El jugador ha muerto.");

        // Apagar Visual Scripting
        if (TryGetComponent<ScriptMachine>(out ScriptMachine visualScript))
        {
            visualScript.enabled = false;
        }

        // Frenar física
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        // Animación de muerte
        if (animatorHijo != null)
        {
            animatorHijo.SetTrigger("isDead"); 
        }

        StartCoroutine(CambiarEscenaRutina());
    }

    IEnumerator CambiarEscenaRutina()
    {
        yield return new WaitForSeconds(tiempoEsperaMuerte);
        SceneManager.LoadScene(nombreEscenaPerder);
    }
}