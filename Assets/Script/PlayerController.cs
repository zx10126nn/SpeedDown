using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    Animator animator;

    public float speed;

    private float xVelocity;

    public float checkRadius;
    public LayerMask platform;
    public GameObject groundCheck;
    public bool isOnGround;

    public bool playerDead;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        isOnGround = Physics2D.OverlapCircle(groundCheck.transform.position, checkRadius, platform);

        animator.SetBool("isOnGround",isOnGround);

        Movement();
    }

    void Movement()
    {
        xVelocity = Input.GetAxisRaw("Horizontal");
        rigidbody2d.velocity = new Vector2(xVelocity * speed, rigidbody2d.velocity.y);


        animator.SetFloat("Speed", Mathf.Abs(rigidbody2d.velocity.x));

        if (xVelocity != 0)
        {
            transform.localScale = new Vector3(xVelocity, 1, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Spike"))
        {
            animator.SetTrigger("Dead");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Åö×²");
        Debug.Log(collision.gameObject.tag);
        if (collision.transform.CompareTag("Fan"))
        {
            Debug.Log("if´¥·¢");
            rigidbody2d.velocity = new Vector2(rigidbody2d.velocity.x, 10f);        // bug£¬Ã»Æð·É
        }
    }

    public void PlayerDead()
    {
        playerDead = true;
        GameManager.GameOver(playerDead);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(groundCheck.transform.position, checkRadius);
    }
}
