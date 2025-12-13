using UnityEngine;
using UnityEngine.UI; // Necesario para controlar la UI

public class ItemCollector : MonoBehaviour
{
    [Header("Referencias UI")]
    public Image imagenNumero; // Arrastra aquí el objeto "Numero"
    
    [Header("Sprites de Números")]

    public Sprite[] spritesNumeros; 

    private int fragmentosRecogidos = 0;

    void Start()
    {
        // Al iniciar, aseguramos que el contador empiece visualmente en 0
        ActualizarUI();
    }

    public void RecogerFragmento()
    {
        fragmentosRecogidos++; // Sumamos 1 al contador interno

        // Actualizamos la imagen
        ActualizarUI();
    }

    void ActualizarUI()
    {
        // Si no tenemos imágenes asignadas, no hacemos nada para evitar errores
        if (imagenNumero == null || spritesNumeros.Length == 0) return;

        // Calculamos qué sprite mostrar. 
        // Mathf.Clamp asegura que si recoges 50 items, el índice se quede clavado en 3 (tu sprite máximo).
        int indiceSprite = Mathf.Clamp(fragmentosRecogidos, 0, 3);
        
        // Cambiamos la imagen
        imagenNumero.sprite = spritesNumeros[indiceSprite];
    }
}