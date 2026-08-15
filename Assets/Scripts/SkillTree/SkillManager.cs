using UnityEngine;

public class SkillManager : MonoBehaviour
{
    private void OnEnable() {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointSpent;

    }
    private void OnDisable() {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointSpent;
        
    }
    private void HandleAbilityPointSpent(SkillSlot slot)
    {
        string skillName = slot.skillSo.skillName;

        switch (skillName)
        {
            case "max Health Boost":
                StateManager.Instance.UpdateMaxHealth(1);
                break;
            default:
                Debug.LogWarning("Unknown skill:" + skillName);
                break;
        }
    }
}
