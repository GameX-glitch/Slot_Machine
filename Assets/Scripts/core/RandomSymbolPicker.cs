using System.Collections.Generic;
using UnityEngine;

public class RandomSymbolPicker
{
    private readonly List<SymbolData> symbols;
    private readonly System.Random random;
    private readonly int totalWeight;

    public RandomSymbolPicker(List<SymbolData> symbols)
    {
        if (symbols == null || symbols.Count == 0)
            throw new System.ArgumentException("Symbols list is empty.");

        this.symbols = symbols;
        random = new System.Random(System.Environment.TickCount);

        foreach (SymbolData symbol in symbols)
            totalWeight += Mathf.Max(0, symbol.weight);

        if (totalWeight <= 0)
            throw new System.ArgumentException("Total weight must be above 0.");
    }

    public SymbolData Pick()
    {
        int roll = random.Next(totalWeight);

        foreach (SymbolData symbol in symbols)
        {
            if (roll < symbol.weight)
                return symbol;

            roll -= symbol.weight;
        }

        return symbols[0];
    }
}