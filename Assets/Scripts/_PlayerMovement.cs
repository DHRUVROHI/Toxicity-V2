


using UnityEngine;

public class _PlayerMovement : MonoBehaviour
{

    public float speed = 1f;
    public float jump_speed  = 1f;
 
    public Transform ground_check;
    public float ground_radius = 1.0f;
    public LayerMask ground_layer;
    bool isgrounded;

    public float jumpbuffer = 0.15f;
    float jumpbuffercountdown;

    public float coyotetime = 0.15f;
    public float coyotetimecountdown;

    public float variablejumpmultiplier = 0.5f;

    public float wallslidespeed = 0.5f;
    public float wallcheckdistance = 0.2f;
    public bool istouchingwallleft;
    public bool istouchingwallright;
    public bool istouchingwall;

    public bool is_right;
 

    public Animator cat_animator;

    private Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        P_Movement();
      
        player_jump_buffer();
      
    }
    private void FixedUpdate()
    {
        isgrounded = Physics2D.OverlapCircle(ground_check.position , ground_radius , ground_layer);
        Player_coyote_time();
        variabe_jump_height();
        P_jump();
        wallcheck();
        wallslide();
        if (!isgrounded)
        {
            cat_animator.SetBool("is_jumping", true);
        }
        else
        {
            cat_animator.SetBool("is_jumping", false);
        }
    }

    public void P_Movement()
    {
        float move_X = Input.GetAxis("Horizontal");
        if (move_X != 0)
        {
            cat_animator.SetBool("is_walking", true);
        }
        else
        {
            cat_animator.SetBool("is_walking", false);
        }


        if (move_X > 0 && is_right)
        {
            flip();
        }
        else if(move_X < 0 && !is_right)
        {
            flip();
        }

            Vector3 velocity = rb.velocity; 
        velocity.x = move_X * speed;
        rb.velocity = velocity;
    }

    public void P_jump()
    {
      
        if( jumpbuffercountdown > 0 && coyotetimecountdown > 0 )
        {

            rb.velocity = new Vector2(rb.velocity.x, jump_speed);
            jumpbuffercountdown = 0;
            coyotetimecountdown = 0;
        }
    }
    public void variabe_jump_height()
    {
        if(Input.GetButtonUp("Jump") && rb.velocity.y > 0 )
        {
            rb.velocity = new Vector2( rb.velocity.x, rb.velocity.y * variablejumpmultiplier); 
        }
       
    }

    public void player_jump_buffer()
    {
        if(Input.GetButtonDown("Jump"))
        {
            
            jumpbuffercountdown = jumpbuffer;
        }
        else
        {
            jumpbuffercountdown -= Time.deltaTime;
        }
    }

    public void Player_coyote_time()
    {
      if(isgrounded)
        {
            coyotetimecountdown = coyotetime;   
        }

        else
        {
            coyotetimecountdown -= Time.fixedDeltaTime;
        }
    }

    public void wallcheck()
    {
        Vector2 origin = (Vector2)transform.position + Vector2.up * 0.5f; ;
        RaycastHit2D hitleft = Physics2D.Raycast(origin, Vector2.left, wallcheckdistance, ground_layer);
        RaycastHit2D hitight = Physics2D.Raycast(origin , Vector2.right , wallcheckdistance , ground_layer);

        istouchingwallleft = hitleft.collider != null;
        istouchingwallright = hitight.collider != null;

        istouchingwall = istouchingwallleft || istouchingwallright;

    }

    public void wallslide()
    {
        if( istouchingwall && !isgrounded && rb.velocity.y < 0 )    
        {
            rb.velocity = new Vector2(rb.velocity.x  ,  -wallslidespeed);
        }
    }

    public void flip()
    {
        transform.Rotate(0, 180, 0);
        is_right = !is_right;
    }
}
