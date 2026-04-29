using System;
using System.Collections;
using UnityEngine;

public class Enemymov : MonoBehaviour
{

    public Animator animator;
    Enemyattack ak  ;
    public GameObject Player;
    public float Speed = 5f;
    bool canAttack = true;
   
    public Rigidbody2D rb;
    float distance;
    private float Patrolrange = 10f;
    private float Chaserange = 5f;
    private float Attackrange = 3f;
    enum Enemystate { Patrol,Chase,Attack }
    Enemystate CurrentState = Enemystate.Patrol;

    // Start is zcalled once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator   = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        ak = GetComponent<Enemyattack>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (CurrentState)
        {
            case Enemystate.Patrol: Patrol(); break;
            case Enemystate.Chase: Chase(); break;
            case Enemystate.Attack: Attack(); break;
        }
       
       
    }
    private void FixedUpdate()
    {
        distance = Vector2.Distance(rb.position, Player.transform.position);
        if (distance <= Attackrange)
        {
            CurrentState = Enemystate.Attack;

        }
        else if (distance <= Chaserange) { CurrentState = Enemystate.Chase; }
        else { CurrentState = Enemystate.Patrol; }

    }
    void Patrol()
    {
        animator.SetBool("iswallking", false); 
    }
    void Chase()
    {
        Vector2 move = Vector2.MoveTowards(rb.position, Player.transform.position, Speed * Time.fixedDeltaTime);
        float dir = Player.transform.position.x - rb.position.x;
        Vector3 Scale = transform.localScale;
        if (dir < 0)
        {
            Scale.x= Mathf.Abs(Scale.x);
        }
        else
        {
            Scale.x = -Mathf.Abs(Scale.x);
           

        }
        transform.localScale = Scale;

        rb.MovePosition(move);
        animator.SetBool("iswallking",true);

    }
    void Attack() {
        if(canAttack)
        {
            ak.punch();
            StartCoroutine(check());
        }

    }
       
    IEnumerator check()
    {
        canAttack = false   ;
        yield return new WaitForSeconds(1f);
        canAttack = true    ;
    }
    private void OnEnable()
    {
        canAttack=true ;
    }

}
