using UnityEngine;

[CreateAssetMenu(fileName = "NewSymbol", menuName = "Slots/Symbol")]

public class SymbolData : ScriptableObject
{
    public string symbolName;       
    public Sprite sprite;           
    public int payoutMultiplier;    
    public int weight = 10;         
    public bool isWild;            
}