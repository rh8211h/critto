using TMPro;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    public TMP_Text HealthText;
    public Animator HealthTextAnim;
    private void Start() {
        HealthText.text="HP: "+currentHealth+" / "+ maxHealth;
    }
        
    

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        HealthTextAnim.Play("TextUpdate");
        HealthText.text="HP:"+currentHealth+"/"+ maxHealth;


        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
