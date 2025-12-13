using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseButtons : MonoBehaviour
{
    public void IrAlMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void IrAlJuego()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
