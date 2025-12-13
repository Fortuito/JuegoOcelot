using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerCollision : MonoBehaviour
{
    [Header("Configuración Perder")]
    public float tiempoEsperaMuerte = 2f;
    public string nombreEscenaPerder = "LoseScene";
    public float tiempoInvencible = 1.5f;

    [Header("Configuración Ganar")] // --- NUEVO ---
    public string nombreEscenaGanar = "WinScene"; // El nombre de tu escena de victoria

    private Animator animatorHijo;
    private bool estaMuerto = false;
    private bool esInvencible = false;
    private Life sistemaVidas;
    private ItemCollector sistemaItems;

    void Start()
{
    animatorHijo = GetComponentInChildren<Animator>();
    sistemaVidas = FindAnyObjectByType<Life>();
    sistemaItems = FindAnyObjectByType<ItemCollector>();
    
    if (sistemaItems == null) Debug.LogError("¡No encontré el script ItemCollector!");
}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Lógica de Enemigos/Espinas
        if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
        {
            RecibirGolpe();
        }

        // --- NUEVO: DETECTAR VICTORIA ---
        if (collision.gameObject.CompareTag("Finish"))
        {
            GanarNivel();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    // Lógica existente de Enemigos/Espinas...
    if ((collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spine")) && !estaMuerto)
    {
        RecibirGolpe();
    }
    
    // Lógica existente de Victoria...
    if (collision.gameObject.CompareTag("Finish"))
    {
        GanarNivel();
    }

    // --- NUEVO: RECOGER FRAGMENTOS ---
    if (collision.gameObject.CompareTag("Fragment"))
    {
        // 1. Avisar al sistema de UI para que cambie el número
        if (sistemaItems != null)
        {
            sistemaItems.RecogerFragmento();
        }

        // 2. Hacer desaparecer el objeto del mundo
        Destroy(collision.gameObject);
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
            }
        }
    }

    // --- NUEVA FUNCIÓN ---
    void GanarNivel()
    {
        Debug.Log("¡Nivel Completado!");
        // Aquí podrías guardar el progreso si quisieras
        SceneManager.LoadScene(nombreEscenaGanar);
    }

    // ... (El resto del código: InvencibilidadRutina, Morir, CambiarEscenaRutina sigue igual)
    
    IEnumerator InvencibilidadRutina()
    {
        esInvencible = true;
        yield return new WaitForSeconds(tiempoInvencible);
        esInvencible = false;
    }

    void Morir()
    {
        estaMuerto = true;
        
        if (TryGetComponent<ScriptMachine>(out ScriptMachine visualScript))
        {
            visualScript.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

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