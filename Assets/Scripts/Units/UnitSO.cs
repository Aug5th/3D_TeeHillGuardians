using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit Data", menuName = "Game Data/Unit Data")]
public class UnitSO : ScriptableObject
{
    public string unitName;
    public int baseMaxHP;
    public int baseAttack;
    public int baseSpeed;
    public Unit Prefab;
    public List<SkillSO> availableSkills; 
}