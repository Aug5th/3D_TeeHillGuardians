using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_GoldBar : MonoBehaviour
{
    [SerializeField] private PlayerWalletSO wallet;
    [SerializeField] private TextMeshProUGUI goldText;

    private void OnEnable()
    {
        wallet.OnGoldChanged += UpdateGoldDisplay;
        UpdateGoldDisplay();
    }

    private void OnDisable()
    {
        wallet.OnGoldChanged -= UpdateGoldDisplay;
    }

    private void UpdateGoldDisplay()
    {
        if (goldText != null)
        {
            goldText.text = wallet.CurrentGold.ToString("N0");
        }
    }
}
