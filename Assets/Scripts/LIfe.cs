using UnityEngine;
using UnityEngine.UI;

public class Life : MonoBehaviour
{
    [Header("Configuración")]
    public int maxLife = 3;
    public int currentLife;

    [Header("Referencias UI - Plumas")]
    public GameObject[] plumas;

    [Header("Referencias UI - Cara Gato")]

    public Image imagenCaraGato; 
    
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

        if (imagenCaraGato != null && spritesCara.Length > 0)
        {
            // Aseguramos que el índice sea válido por seguridad
            int indiceSeguro = Mathf.Clamp(currentLife, 0, spritesCara.Length - 1);
            imagenCaraGato.sprite = spritesCara[indiceSeguro];
        }
    }
}