
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class SkillSlot : MonoBehaviour
{
    public List<SkillSlot> prerequisiteSkillSlots;
    public SkillSo skillSo;
    public int currentLevel;
    public bool isUnlocked;
    public Button skillButton;
    public Image skillIcon;
    public TMP_Text skillLevelText;
    public static event Action<SkillSlot> OnAbilityPointSpent;
    public static event Action<SkillSlot> OnSkillMaxed;


    private void OnValidate()
    {
        if ( skillSo != null && skillLevelText != null)
        {
            
            UpdateUI();
        }
    }
    public void TryUpgradeSkill () {
         Debug.Log("Button Clicked");
        if(isUnlocked && currentLevel < skillSo.maxLevel)
        {
            currentLevel++; 
            OnAbilityPointSpent?.Invoke(this);
            if(currentLevel >= skillSo.maxLevel)
            {
                OnSkillMaxed?.Invoke(this);
            }
            UpdateUI();
        }
    }


    public bool CanUnlockedSkill()
    {
        foreach(SkillSlot slot in prerequisiteSkillSlots) {
            if (!slot.isUnlocked || slot.currentLevel < slot.skillSo.maxLevel)
            {
                return false;
            }
        }
        return true;
    }
    public void Unlock()
    {
        isUnlocked = true;
        UpdateUI();
    }


    private void UpdateUI()
    {
        
        skillIcon.sprite= skillSo.skillIcon;
        if (isUnlocked)
        {
            skillButton.interactable=true;
            skillLevelText.text=currentLevel.ToString()+ "/"+skillSo.maxLevel.ToString();
            skillIcon.color=Color.white;
        }
        else
        {
            skillButton.interactable=false;
            skillLevelText.text="Locked";
            skillIcon.color=Color.grey;
        }
        
    }
}
