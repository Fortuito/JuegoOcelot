using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    // Agregamos 'public' para que puedas seleccionar esta función desde el botón en Unity
    public void Jugar()
    {
        // Carga la siguiente escena según el orden en "Build Settings"
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Agregamos 'public' aquí también
    public void Salir()
    {
        // Usamos Debug.Log porque Console.WriteLine no se ve en la consola de Unity
        Debug.Log("Saliendo del juego...");

        // Esto cierra la aplicación (solo funciona en el juego compilado .exe/.apk, no en el editor)
        Application.Quit();
    }
}