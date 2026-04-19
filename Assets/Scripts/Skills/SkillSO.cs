using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Game Data/Skill")]
public class SkillSO : ScriptableObject
{
    public string skillName;
    public Sprite icon;
    public SkillType skillType;
    
    [TextArea(2, 3)]
    public string description;
    
    public float power;
    public int priority; // 0 , +1 , +2 , +3 . Greater is high priority . Example : Quick Attack = + 1
    
    [Header("Skill Limits")]
    public int maxQuantity; // Maximum usage times (Max PP)

    [Header("Visual Effects")]
    public GameObject vfxPrefab; // Prefab for visual effects
    public float vfxDuration = 1f; // How long to wait for VFX before applying damage
}

public enum SkillType
{
    Normal = 0,
    Quick = 1,
    Strong = 2,
    Ultimate = 3
}