using System.Collections.Generic;
using UnityEngine;

// Stores the runtime state of a skill during battle
[System.Serializable]
public class SkillInstance
{
    public SkillSO baseSkill;
    public int currentQuantity; // Remaining uses (PP)

    public SkillInstance(SkillSO skillData)
    {
        baseSkill = skillData;
        currentQuantity = skillData.maxQuantity;
    }
}

public class Unit : MonoBehaviour
{
    [HideInInspector] public string UnitName;
    [HideInInspector] public int MaxHP;
    [HideInInspector] public int Speed;
    
    public List<SkillInstance> CurrentSkills = new(); 
    private int currentHP; 
    public int CurrentHP => currentHP;

    private int attack;
    public int Attack => attack;

    private Animator animator;

    // Called by BattleManager at the start of the battle
    public void InitializeUnit(UnitSO unitData)
    {
        if (unitData == null)
        {
            Debug.LogError($"UnitSO is not assigned for {gameObject.name}!");
            return;
        }

        animator = GetComponent<Animator>();

        UnitName = unitData.unitName;
        MaxHP = unitData.baseMaxHP;
        currentHP = MaxHP; // Restore full HP
        attack = unitData.baseAttack;
        Speed = unitData.baseSpeed;
        
        CurrentSkills.Clear();
        // Loop through base skills and create runtime instances
        foreach(var skillData in unitData.availableSkills)
        {
            CurrentSkills.Add(new SkillInstance(skillData));
        }
    }

    public bool TakeDamage(int dmg)
    {
        currentHP -= dmg;
        if (currentHP <= 0)
        {
            currentHP = 0;
            PlayAnimation("Die");
            return true; // Returns true if the unit is dead
        }
        return false;
    }

    public void OnDeath()
    {
        Destroy(gameObject);
    }

    public float PlayAnimation(string triggerName)
    {
        if(animator)
        {
            animator.SetTrigger(triggerName);
            return animator.GetCurrentAnimatorClipInfo(0).Length;
        }
        return 0.5f;
    }
}