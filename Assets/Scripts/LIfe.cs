using UnityEngine;
using UnityEngine.UI; // ¡IMPORTANTE! Necesario para controlar componentes de UI como 'Image'

public class Life : MonoBehaviour
{
    [Header("Configuración")]
    public int maxLife = 3;
    public int currentLife;

    [Header("Referencias UI - Plumas")]
    public GameObject[] plumas; // Arrastra aquí Pluma_1, Pluma_2, Pluma_3

    [Header("Referencias UI - Cara Gato")]
    // La imagen que vamos a cambiar
    public Image imagenCaraGato; 
    
    // Lista de sprites para los estados.
    // El orden IMPORTA: Índice 0 = 0 vidas, Índice 3 = 3 vidas.
    // Element 0 -> Sprite Muerto (0 vidas)
    // Element 1 -> Sprite Triste (1 vida)
    // Element 2 -> Sprite Serio (2 vidas)
    // Element 3 -> Sprite Feliz (3 vidas)
    public Sprite[] spritesCara; 

    void Start()
    {
        currentLife = maxLife;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentLife -= damage;
        currentLife = Mathf.Clamp(currentLife, 0, maxLife);
        
        UpdateUI(); 
    }

    void UpdateUI()
    {
        // 1. Actualizar Plumas (Lo que ya teníamos)
        for (int i = 0; i < plumas.Length; i++)
        {
            if (i < currentLife)
            {
                plumas[i].SetActive(true);
            }
            else
            {
                plumas[i].SetActive(false);
            }
        }

        // 2. Actualizar Cara del Gato (NUEVO)
        // Usamos 'currentLife' como índice para elegir el sprite correcto.
        // Si tengo 3 vidas, usa el sprite en la posición 3. Si tengo 0, usa el de la posición 0.
        if (imagenCaraGato != null && spritesCara.Length > 0)
        {
            // Aseguramos que el índice sea válido por seguridad
            int indiceSeguro = Mathf.Clamp(currentLife, 0, spritesCara.Length - 1);
            imagenCaraGato.sprite = spritesCara[indiceSeguro];
        }
    }
}