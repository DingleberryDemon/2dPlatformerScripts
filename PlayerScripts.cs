//using Mono.Cecil.Cil;
//using NUnit.Framework.Constraints;
using System.Collections;
//using Unity.Hierarchy;
using UnityEngine;
//using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayerScripts : MonoBehaviour
{
    //Declare Variables
    private Rigidbody2D myRigidbody;
    public Animator myAnimator;
    public float movementSpeed;
    public bool facingRight;
    public Vector3 theScale;
    [SerializeField] 
    private Transform[] groundPoints;
    [SerializeField]
    private float groundRadius;
    [SerializeField]
    private LayerMask whatIsGround;
    private bool isGrounded;
    private bool jump;
    private bool dash; 
    [SerializeField]
    private float jumpForce;
    //private float dashForce;
    private bool imAlive;
    public GameObject reset;
    private Slider healthBar;
    public float health = 10f;
    private float healthBurn = 5f;
    public float speedDuration = 10f;
    //private float sprintspeed = 10f; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        imAlive = true; 
        reset.SetActive(false);
        healthBar = GameObject.Find("health slider").GetComponent<Slider>();
        healthBar.minValue = 0f;
        healthBar.maxValue = health;
        healthBar.value = healthBar.maxValue;
        speedDuration = 10f; 
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }
    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
       // Debug.Log(horizontal);
       if(imAlive) 
        {
            HandleMovement(horizontal);
            Flip(horizontal);
            
        }
       else
       {
            return; 
       }


            isGrounded = IsGrounded(); 
    }

    //Function definitions
    private void HandleMovement(float horizontal)
    {
        myRigidbody.linearVelocity = new Vector2(horizontal*movementSpeed, myRigidbody.linearVelocity.y);
        myAnimator.SetFloat("Speed",Mathf.Abs(horizontal));
        //myRigidbody.linearVelocity = new Vector2(horizontal * movementSpeed, myRigidbody.linearVelocity.x);
        //myAnimator.SetFloat("Speed", Mathf.Abs(horizontal));
        if (isGrounded && jump)
        {
            isGrounded = false;
            jump = false;
            myRigidbody.AddForce(new Vector2(0, jumpForce));
        }
        if (dash)
        {
            dash = false;
            if (facingRight)
            {
                myRigidbody.linearVelocity = new Vector2(-100, 0);
            }
            else
            {
                myRigidbody.linearVelocity = new Vector2(100, 0); 
            }

        }
    }
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
            myAnimator.SetBool("jumping", true);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
           
            StartCoroutine(Dash());
        }
    }
    private void Flip(float horizontal)
    {
        if(horizontal<0 && !facingRight || horizontal>0 && facingRight)
        {
            facingRight = !facingRight; 
            theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;  
        }
    }

    private bool IsGrounded()
    {
        if (myRigidbody.linearVelocity.y <= 0)
        {
            //if player is not moving vertically, test each of Player's groundPoints for collision with Ground
            foreach (Transform point in groundPoints)
            {
                Collider2D[] colliders = Physics2D.OverlapCircleAll(point.position, groundRadius, whatIsGround);
                for (int i = 0; 1 < colliders.Length; i++)
                {
                    if (colliders[i].gameObject != gameObject)
                    {
                        return true;

                    }
                }
            }
        }
        return false;
    }

    IEnumerator Dash()
    {
        dash = true;
        myAnimator.SetBool("dash", true);
        speedDuration = 10f;
        yield return new WaitForSeconds(.3f);
        myAnimator.SetBool("dash", false);
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Ground")
        {
            myAnimator.SetBool("jumping", false);
        }
        if (target.gameObject.tag == "deadly")
        {
            ImDead(); 
        }
        if (target.gameObject.tag == "damage")
        {
            UpdateHealth(); 
        }
    }
    void UpdateHealth()
    {
        if (health > 0)
        {
            health -= healthBurn;
            healthBar.value = health;
        }
        if (health <= 0)
        {
            ImDead();
        }

    }
    void ImDead()
    {
        myAnimator.SetBool("dead", true);
        imAlive = false;
        reset.SetActive(true);
        healthBar.value = 0; 
    }
}
