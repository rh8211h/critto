using TMPro;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text HealthText;
    public Animator HealthTextAnim;
    private void Start() {
        HealthText.text="HP: "+StateManager.Instance.currentHealth+" / "+ StateManager.Instance.maxHealth;
    }
        
    

    public void ChangeHealth(int amount)
    {
        StateManager.Instance.currentHealth += amount;
        HealthTextAnim.Play("TextUpdate");
        HealthText.text="HP:"+StateManager.Instance.currentHealth+"/"+ StateManager.Instance.maxHealth;


        if (StateManager.Instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
