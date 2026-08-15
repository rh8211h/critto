using TMPro;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem.Interactions;

public class SkillTreeManager : MonoBehaviour
{
  public SkillSlot[] skillSlots;
  public TMP_Text   pointsText;
  public int availablePoints;




   private void OnEnable() {
    SkillSlot.OnAbilityPointSpent += HandleAbilityPointSpent;
    SkillSlot.OnSkillMaxed += HandleSkillMaxed;
    ExpManager.OnLevelUp += UpdateAbilityPoints;
   }
   private void OnDisable() {
    SkillSlot.OnAbilityPointSpent -= HandleAbilityPointSpent;
    SkillSlot.OnSkillMaxed -= HandleSkillMaxed;
    ExpManager.OnLevelUp -= UpdateAbilityPoints;

   }
    private void Start()
    {
        Debug.Log(skillSlots.Length);

        foreach(SkillSlot slot in skillSlots) {
           

            slot.skillButton.onClick.AddListener(() => CheckAvailablePoints(slot));
            
            
        }
        UpdateAbilityPoints(0);
        
    }
    private void CheckAvailablePoints(SkillSlot slot)
    {
        if (availablePoints > 0)
        {
            slot.TryUpgradeSkill();
        }
    }



    private void HandleAbilityPointSpent (SkillSlot skillsSlot) {
        if(availablePoints >0 )
        {
            UpdateAbilityPoints(-1);
        }
    }
    private void HandleSkillMaxed(SkillSlot skillSlot)
    {
        foreach(SkillSlot slot in skillSlots) {
            if(!slot.isUnlocked && slot.CanUnlockedSkill())
            {slot.Unlock();}
        }
    }
    public void UpdateAbilityPoints(int amount)
    {
        availablePoints += amount;
        pointsText.text = "points:"+ availablePoints;
    }
}

