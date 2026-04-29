using UnityEngine;
using UnityEngine.UI;
public class Enemyhealth : MonoBehaviour ,Idamageable
{


    roundSystem Round;
    public boxerAssets data;
    public float CurrentHealth  ;

    public Slider EnemyHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       CurrentHealth =data.Health;
        Round = GetComponent<roundSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;    
        EnemyHealth.value = CurrentHealth;
        if (CurrentHealth <= 0)
        {
            
            Round.NextRound();
            if (Round.currentcount <= 2)
            {
                gameObject.SetActive(false);
                Invoke("disGo", 2f);
                CurrentHealth = data.Health;

                
            }
            else
            {
                gameObject.SetActive(false);    
            
                
            }
          
        
            
            
            

        }

    }
    void disGo()
    {
        gameObject.SetActive(true);
    }
   
}
