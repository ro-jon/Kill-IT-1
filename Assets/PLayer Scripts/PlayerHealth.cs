using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour ,Idamageable
{
    public boxerAssets data;
    public GameOverScript gs;
    public Slider playerhealth;
    public float CurrentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealth = data.Health;
       // Debug.Log("health" +  CurrentHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        playerhealth.value = CurrentHealth;
        if(CurrentHealth <= 0)
        {
            
            gs.showLose();
            gameObject.SetActive(false);

        }
    }
}
