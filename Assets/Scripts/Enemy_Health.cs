using UnityEngine;

public class Enemy_Heath : MonoBehaviour
{
    public int maxHealth;
    public int currentHealth;
    private void Start() {
        currentHealth = maxHealth;
    }


    public void ChangeHealth(int amount)
    {
         currentHealth += amount;
        
           
        
        if(currentHealth > maxHealth) {
             currentHealth = maxHealth ;
        } else if(currentHealth <=0 ) {
            Destroy(gameObject);
        } 
    }
}
