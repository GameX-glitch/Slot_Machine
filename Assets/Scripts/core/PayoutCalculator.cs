using UnityEngine;

public static class PayoutCalculator
{
    public static int Calculate(SymbolData[] results, int bet)
    {
        SymbolData target = null;

        foreach (SymbolData symbol in results)
        {
            if (symbol.isWild) continue;

            if (target == null) target = symbol;
            else if (symbol != target) return 0;
        }

        if (target == null) return bet * 100;   // all wilds

        return bet * target.payoutMultiplier;
    }
}