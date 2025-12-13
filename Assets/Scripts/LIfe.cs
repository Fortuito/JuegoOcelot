using UnityEngine;
using UnityEngine.SceneManagement;

public class Life : MonoBehaviour
{
    [Header("Vida")]
    public int maxLife = 3;
    public int currentLife;

    void Start()
    {
        currentLife = maxLife;
    }

    public void TakeDamage(int damage)
    {
        currentLife -= damage;
        currentLife = Mathf.Clamp(currentLife, 0, maxLife);

        if (currentLife <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        SceneManager.LoadScene("LoseScene");
    }
}
