using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{

     Playerstats ps;

    Animator animator;
    public AudioSource audioSource;
    float distance;
    public GameObject Enemystuff;
    public float punchRange = 3f;
    public GameObject punchThrow;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        ps = GetComponent<Playerstats>();

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector2.Distance(transform.position, Enemystuff.transform.position);
        if (Input.GetKeyDown(KeyCode.J) && distance <= punchRange )
        {
            Punch();
            Debug.Log("punching");
            animator.SetTrigger("attack");

        }
    }
    private void FixedUpdate()
    {
      

    }
    void disableGameobject()
    {
        punchThrow.SetActive(false);
    }
    void Punch()
    {
        punchThrow.SetActive(true);
        audioSource.Play();
        ps.stats["Punch"]++;
        Debug.Log("Punch " + ps.stats["Punch"]);
        
        Invoke("disableGameobject", 0.2f);
    }
    
  
}
