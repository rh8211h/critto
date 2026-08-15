using UnityEngine;
using TMPro;

public class StateManager : MonoBehaviour
{
    public static StateManager Instance;
    public TMP_Text healthText;
    [Header("Combat State")]
    public int damage;
    public float weaponRange;
    public float knockbackForce;
    public float knockbackTime;
    public float stunTime;
     [Header("Movement State")]
     public int speed;
     [Header("Health State")]
     public int maxHealth;
     public int currentHealth;

     private void Awake() {
        if(Instance==null)
        Instance =this;
        else 
        Destroy(gameObject);
        
      
        
     }
     public void UpdateMaxHealth(int amount)
   {
      maxHealth += amount;
      healthText.text = "HP: "+ currentHealth + "/"+ maxHealth;
   }

}
