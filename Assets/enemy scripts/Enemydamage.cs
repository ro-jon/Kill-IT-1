using UnityEngine;

public class Enemydamage : MonoBehaviour 
{
 public float damage  ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Idamageable damagable = collision.GetComponent<Idamageable>();
        if (damagable != null)
        {
            damagable.TakeDamage(damage);
            Debug.Log("damage hit"+damage); 
        }
    }
    }
