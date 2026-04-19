using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Skill : MonoBehaviour
{
    [SerializeField] Image skillImage;

    // [SerializeField] TextMeshProUGUI txtInfo;

    // [SerializeField] TextMeshProUGUI txtSkillName;
    // [SerializeField] TextMeshProUGUI txtSkillName_Shadow;

    [SerializeField] TextMeshProUGUI txtPP;
    [SerializeField] TextMeshProUGUI txtPP_Shadow;

    private int skillIndex;
    private Button btn;
    private SkillInstance linkedSkillInstance;

    void Awake()
    {
        skillImage = GetComponent<Image>();
        btn = GetComponent<Button>();

        if (btn != null)
        {
            btn.onClick.AddListener(OnSkillClicked);
        }
    }

    private void OnSkillClicked()
    {
        // Khi click vào UI, gọi hàm chọn skill bên BattleManager
        BattleManager.Instance.SelectSkillFromUI(skillIndex);
    }

    public void SetupSkillUI(SkillInstance skillInstance, int index)
    {
        this.skillIndex = index;
        this.linkedSkillInstance = skillInstance; 
        
        // SetupSkillName(skillInstance.baseSkill.description);
        UpdatePPUI();
        // SetupInfoText(skillInstance.baseSkill.skillType);
        SetupSkillImage(skillInstance.baseSkill.icon);
    }

    public void UpdatePPUI()
    {
        if (linkedSkillInstance != null)
        {
            txtPP.text = txtPP_Shadow.text = $"{linkedSkillInstance.currentQuantity} / {linkedSkillInstance.baseSkill.maxQuantity}";
            
            if (btn != null) btn.interactable = linkedSkillInstance.currentQuantity > 0;
        }
    }

    // private void SetupInfoText(SkillType type)
    // {
    //     switch(type)
    //     {
    //         case SkillType.Normal:
    //             txtInfo.text = "Đòn Thường";
    //             break;
    //         case SkillType.Quick:
    //             txtInfo.text = "Đòn Nhanh";
    //             break;
    //         case SkillType.Strong:
    //             txtInfo.text = "Đòn Mạnh";
    //             break;
    //         case SkillType.Ultimate:
    //             txtInfo.text = "Đòn Đặc Biệt";
    //             break;
    //     }
    // }

    // private void SetupSkillName(string skillName)
    // {
    //     txtSkillName.text = txtSkillName_Shadow.text = skillName;
    // }

    private void SetupPPText(int skillMaxQuantity)
    {
        txtPP.text = txtPP_Shadow.text = $"{skillMaxQuantity} / {skillMaxQuantity}";
    }

    private void SetupSkillImage(Sprite icon)
    {
       skillImage.sprite = icon; 
    }
}
