using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotMachineController : MonoBehaviour
{
    [SerializeField] private Reel[] reels;
    [SerializeField] private List<SymbolData> symbols;
    [SerializeField] private LeverController lever;
    [SerializeField] private UIManager ui;
    [SerializeField] private int startBalance = 100;
    [SerializeField] private int bet = 10;

    private RandomSymbolPicker picker;
    private int balance;
    private bool isSpinning;

    private void Start()
    {
        picker = new RandomSymbolPicker(symbols);
        foreach (Reel reel in reels) reel.Init(symbols.ToArray());
        balance = startBalance;
        RefreshUI(0);
    }

    public void StartSpin()
    {
        if (isSpinning) return;

        if (balance < bet)
        {
            lever.ResetLever();
            if (ui != null) ui.ShowNoBalancePopup();
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        balance -= bet;
        RefreshUI(0);
        

        for (int i = 0; i < reels.Length; i++)
            StartCoroutine(reels[i].Spin(1f + i * 0.5f, picker.Pick()));

        bool anySpinning = true;
        while (anySpinning)
        {
            anySpinning = false;
            foreach (Reel reel in reels)
                if (reel.IsSpinning) anySpinning = true;
            yield return null;
        }

        SymbolData[] middles = new SymbolData[reels.Length];
        for (int i = 0; i < reels.Length; i++)
            middles[i] = reels[i].MiddleSymbol;

        
        int win = PayoutCalculator.Calculate(middles, bet);
        balance += win;
        RefreshUI(win);

        if (ui != null)
        {
            if (win > 0) ui.ShowWinPopup(win);
            else ui.ShowLossPopup();
        }

        isSpinning = false;
        lever.ResetLever();
    }

    private void RefreshUI(int win)
    {
        if (ui == null) return;
        ui.ShowBalance(balance);
        ui.ShowBet(bet);
    }
}