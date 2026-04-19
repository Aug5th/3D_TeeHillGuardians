using UnityEngine;
using System;

[CreateAssetMenu(fileName = "PlayerWallet", menuName = "Game Data/Player Wallet")]
public class PlayerWalletSO : ScriptableObject
{
    [SerializeField] private int currentGold;

    public int CurrentGold => currentGold;
    
    [SerializeField] private int winReward = 999;
    [SerializeField] private int loseReward = 99;

    public Action OnGoldChanged;

    public void AddGold(bool isWin)
    {
        int amount = isWin ? winReward : loseReward;
        currentGold += amount;
        currentGold = Mathf.Max(0, currentGold);
        OnGoldChanged?.Invoke();
    }
}