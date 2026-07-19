using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.XR;

public class Enemy_Movement : MonoBehaviour
{
    public float speed;
    public float attackRange=2;
    public float attavkCooldown=2;  
    public float playerDetectRange=5;
    public Transform detectionPoint;
    public LayerMask playerLayer;
    private float attackCooldownTimer;
    private Rigidbody2D rb;
    private Transform player;
    private int faceDirection=-1;
    
    private Animator anim;
    private EnemyState enemyState;
    
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ChangeState(EnemyState.idle);
    }

    // Update is called once per frame
    void Update()
    {
        if(enemyState != EnemyState.knockback){
        CheckForPlayer();
        if(attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
        if(enemyState == EnemyState.chasing){
            Chase();
        }
        else if(enemyState == EnemyState.Attacking)
        {
            //do attack stuff
            rb.linearVelocity = Vector2.zero;
        }

        }
    }
    void Chase()
    {
        
        if(player.position.x > transform.position.x && faceDirection==-1 ||
            player.position.x < transform.position.x && faceDirection==1)
            {
                Flip();
            }
            
        Vector2 direction= (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
    void Flip()
    {
        faceDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1 , transform.localScale.y,transform.localScale.z  );
    }
    private void CheckForPlayer()
    {  
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position,playerDetectRange,playerLayer);
        if (hits.Length > 0)
        {
            player =hits[0].transform;
            //if the player is in attack And cooldown is ready
            if(Vector2.Distance(transform.position , player.position) <= attackRange && attackCooldownTimer <= 0)
        {
            attackCooldownTimer=attavkCooldown;
            ChangeState(EnemyState.Attacking);
        }
        else if(Vector2.Distance(transform.position , player.position)>attackRange && enemyState != EnemyState.Attacking)
        {
                ChangeState(EnemyState.chasing);
        }
    }
    else
    {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.idle);
    }
            
        
    }
   
     public void ChangeState(EnemyState newState)
    {
        //Exit the current animation
        if(enemyState == EnemyState.idle)
            anim.SetBool("isIdle", false);
        else if(enemyState == EnemyState.chasing)
            anim.SetBool("isChasing", false);
        else if(enemyState == EnemyState.Attacking)
            anim.SetBool("isAttacking", false);
        
        //update our current animation
        enemyState = newState ;
        
        //update the new animation
        if(enemyState == EnemyState.idle)
            anim.SetBool("isIdle", true);
        else if(enemyState == EnemyState.chasing)
            anim.SetBool("isChasing", true);
        else if(enemyState == EnemyState.Attacking)
            anim.SetBool("isAttacking", true);
        
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionPoint.position , playerDetectRange);
    }
}
public enum EnemyState
{
    idle,
    chasing,
    Attacking,

    knockback
}