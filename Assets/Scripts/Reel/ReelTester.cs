using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReelTester : MonoBehaviour
{
    [SerializeField] private List<SymbolData> symbols;
    [SerializeField] private Reel[] reels;

    private RandomSymbolPicker picker;

    private void Start()
    {
        picker = new RandomSymbolPicker(symbols);
        foreach (Reel reel in reels) reel.Init(symbols.ToArray());
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame) return;
        for (int i = 0; i < reels.Length; i++)
            if (!reels[i].IsSpinning)
                StartCoroutine(reels[i].Spin(1f + i * 0.5f, picker.Pick()));
    }
}