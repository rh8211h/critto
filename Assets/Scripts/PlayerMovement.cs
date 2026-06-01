using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5;
    public int facingDirection = 1;
    public Rigidbody2D rb;
    public Animator anim;
   

    //Fixed Update is called 50x frame
    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        if(horizontal > 0 && transform.localScale.x <0 || horizontal < 0 && transform.localScale.x > 0)
        {
            Flip();
        }

        rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;


        anim.SetFloat("horizontal",Mathf.Abs(horizontal));
        anim.SetFloat("vertical",Mathf.Abs(vertical));


        

    }
    void Flip(){
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1,transform.localScale.y,transform.localScale.z);
    }
}
