using UnityEngine;
using UnityEngine.UI; 
public class MonsterController : MonoBehaviour
{
    public int maxhealth = 100;
    private int currentHealth;

   
    public Slider healthSlider;

 
    public void Initialize(int health, Slider uiSlider)
    {
        maxhealth = health;
        currentHealth = maxhealth;

        healthSlider = uiSlider;

        // Configuramos el Slider al inicio
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxhealth; // Define el tope de la barra
            healthSlider.value = currentHealth; // Llena la barra al máximo
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        // Actualizamos el valor visual de la barra
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }

    void Die()
    {
        GPSTracker.Instance.MonsterDefeated();
        Destroy(gameObject);
    }
}