using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    Playerstats ps;
    public Animator animator;
    //PlayerMovement Script
    //player speed
    public float speed = 5f;
   public  Vector2 MoveX;
    public InputAction move;
    public Rigidbody2D rb;
    bool isGround = true;//Check the ground 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
       
        ps = GetComponent<Playerstats>();
        move.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            Jump();
            isGround = false;
        }
        

    }
    private void FixedUpdate()
    {
        MoveX = move.ReadValue<Vector2>();
        animator.SetFloat("mv",Mathf.Abs(MoveX.x));
        rb.position = rb.position + MoveX * speed * Time.fixedDeltaTime;
        // makes the playermove
        //flip the player character on basis of the input values

        Vector3 Scale = transform.localScale;
        if (MoveX.x < 0)
        {
            Scale.x = -Mathf.Abs(Scale.x);
        }
        else if (MoveX.x > 0) { Scale.x = Mathf.Abs(Scale.x); }
        transform.localScale = Scale;


    }
    void Jump()
    {
        ps.stats["Jump"]++;
        Debug.Log("Jump " + ps.stats["Jump"]);
        rb.AddForce(Vector2.up * speed, ForceMode2D.Impulse);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        isGround = true ;
    }
}
