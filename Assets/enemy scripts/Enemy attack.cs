using UnityEngine;
using System.Collections;

public class Enemyattack : MonoBehaviour
{
    public Animator animator;
    public GameObject Enemypunch   ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        

    }
    public void FixedUpdate()
    {
        
    }
    public void punch()
    {
        
        Enemypunch.SetActive(true);
        Invoke("disablePunch", 0.2f);
        animator.SetTrigger("eattack");

    }
    void disablePunch()
    {
        Enemypunch.SetActive(false);    
    }
   
}
