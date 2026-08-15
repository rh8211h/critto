using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Animator anim;
    public Transform attackPoint;
    public StatsUI statsUI;
    public LayerMask enemyLayer;
  
    public float coolDown=2;
    private float timer;
    private void Update()
    {
        if(timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
    public void Attack()
    {
        if(timer <= 0 )
        {
            anim.SetBool("isAttacking",true);
            
            timer = coolDown;
        }
    }

    public void DealDamage()
    
    {
        StateManager.Instance.damage += 1;
        statsUI.UpdateDamege();
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position , StateManager.Instance.weaponRange ,enemyLayer);
            if(enemies.Length >0 ){
                enemies[0].GetComponent<Enemy_Heath>().ChangeHealth(-StateManager.Instance.damage);
                enemies[0].GetComponent<Enemy_Knocknack>().Knockback(transform , StateManager.Instance.knockbackForce ,StateManager.Instance.knockbackTime, StateManager.Instance.stunTime);
                
            }

    }
    public void FinishAttacking()
    {
        anim.SetBool("isAttacking",false);
    }
    private void OnDrawGizmosSelected() {
        Gizmos.color=Color.red;
        Gizmos.DrawWireSphere(attackPoint.position,StateManager.Instance.weaponRange);
    }

}
