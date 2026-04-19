using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_UnitInfo : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI txtName;
    [SerializeField] TextMeshProUGUI txtName_Shadow;

    [SerializeField] TextMeshProUGUI txtHPBar;
    [SerializeField] TextMeshProUGUI txtHPBar_Shadow;

    [SerializeField] TextMeshProUGUI txtLevel;
    [SerializeField] TextMeshProUGUI txtLevel_Shadow;

    [SerializeField] Slider hpBar;

    public void SetupUI(Unit unit)
    {
        txtName.text = txtName_Shadow.text = unit.UnitName;
        hpBar.maxValue = unit.MaxHP;
        UpdateHP(unit.CurrentHP, unit.MaxHP);
    }

    public void UpdateHP(int currentHP, int maxHP)
    {
        StopAllCoroutines();
        StartCoroutine(AnimateHP(currentHP, maxHP));
    }

    IEnumerator AnimateHP(int targetHP, int maxHP)
    {
        float startValue = hpBar.value;
        float duration = 0.5f;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            hpBar.value = Mathf.Lerp(startValue, targetHP, elapsed / duration);
            txtHPBar.text = txtHPBar_Shadow.text = $"{(int)hpBar.value}/{maxHP}";
            yield return null;
        }
        hpBar.value = targetHP;
        txtHPBar.text = txtHPBar_Shadow.text = $"{targetHP}/{maxHP}";
    }
}
